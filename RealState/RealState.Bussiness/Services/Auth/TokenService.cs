using Jose;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using RealState.Common.Configurations;
using RealState.Common.Entities;
using RealState.Common.Helpers;
using RealState.Common.IOptionPattern;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace RealState.Bussiness.Services.Auth;

public class TokenService : ITokenService
{
    private readonly UserManager<OwnerEntity> _userManager;
    private readonly JwtConfiguration _jwtSettings;
    private readonly CryptoConfiguration _cryptoConfiguration;

    public TokenService(
        IGenericOptionsService<JwtConfiguration> genericOptionsService,
        UserManager<OwnerEntity> userManager, IGenericOptionsService<CryptoConfiguration> crypto
        )
    {
        _userManager = userManager;
        _jwtSettings = genericOptionsService.GetSnapshotOptions();
        _cryptoConfiguration = crypto.GetSnapshotOptions();
    }

    public async Task<(string accessToken, RefreshToken refreshToken)> GenerateTokens(OwnerEntity user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Email, user.Email!)
        };

        var roles = await _userManager.GetRolesAsync(user);
        foreach (var role in roles)
            claims.Add(new Claim(ClaimTypes.Role, role));

        if (!string.IsNullOrEmpty(user.Name))
            claims.Add(new Claim("fullName", $"{user.Name} {user.LastName}"));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var jwt = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiresMinutes),
            signingCredentials: creds
        );

        var jwtString = new JwtSecurityTokenHandler().WriteToken(jwt);

        using var rsa = RsaKeyProvider.GetPublicKey(_cryptoConfiguration.PublicKey);

        var jweToken = JWT.Encode(
            jwtString,
            rsa,
            JweAlgorithm.RSA_OAEP,
            JweEncryption.A256GCM
        );

        var refreshToken = new RefreshToken
        {
            Token = Guid.NewGuid().ToString(),
            ExpiresAt = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenDays),
            UserId = user.Id
        };

        return (jweToken, refreshToken);
    }
}