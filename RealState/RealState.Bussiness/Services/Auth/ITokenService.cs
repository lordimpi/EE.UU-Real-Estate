using RealState.Common.Entities;

namespace RealState.Bussiness.Services.Auth;

public interface ITokenService
{
    Task<(string accessToken, RefreshToken refreshToken)> GenerateTokens(OwnerEntity user);
}