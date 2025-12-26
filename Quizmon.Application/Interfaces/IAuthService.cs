using Quizmon.Application.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Text;

namespace Quizmon.Application.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponse> LoginAsync(LoginRequest request);
        Task<AuthResponse> RegisterAsync(RegisterRequest request);
        Task<AuthResponse> RefreshTokenAsync(RefreshTokenRequest request);
    }
}
