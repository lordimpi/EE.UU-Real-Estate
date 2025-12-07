namespace RealState.Common.DTOs.Auths;

public class TokenRefreshResponseDTO
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
}