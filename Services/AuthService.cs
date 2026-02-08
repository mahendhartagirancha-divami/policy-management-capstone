using CapstoneProject.Dtos;
using CapstoneProject.Entities;
using CapstoneProject.Repositories;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace CapstoneProject.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository userRepository;
        private readonly IConfiguration configuration;
        private readonly ILogger<AuthService> logger;

        public AuthService(IUserRepository _userRepository, IConfiguration configuration, ILogger<AuthService> _logger)
        {
            this.userRepository = _userRepository;
            this.configuration = configuration;
            this.logger = _logger;
        }

        public async Task<AuthResponseDto> Register(RegisterDto registerDto)
        {
            this.logger.LogInformation("Registration attempt for email: {Email}", registerDto.Email);
            
            // Check if email already exists
            var existingUser = await this.userRepository.GetUserByEmail(registerDto.Email);
            if (existingUser != null)
            {
                this.logger.LogWarning("Registration failed: Email already exists - {Email}", registerDto.Email);
                throw new InvalidOperationException($"Email '{registerDto.Email}' is already registered.");
            }

            // Create new user
            var user = new UserEntity
            {
                Name = registerDto.Name,
                Email = registerDto.Email,
                Password = HashPassword(registerDto.Password),
                Role = "User",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            var createdUser = await this.userRepository.CreateUser(user);

            this.logger.LogInformation("User registered successfully: {UserId} - {Email}", createdUser.Id, createdUser.Email);

            // Generate JWT token
            var token = GenerateJwtToken(createdUser);

            return new AuthResponseDto
            {
                Token = token,
                User = new UserDto
                {
                    Id = createdUser.Id,
                    Name = createdUser.Name,
                    Email = createdUser.Email,
                    Role = createdUser.Role,
                    CreatedAt = createdUser.CreatedAt,
                    UpdatedAt = createdUser.UpdatedAt
                }
            };
        }

        public async Task<AuthResponseDto> Login(LoginDto loginDto)
        {
            this.logger.LogInformation("Login attempt for email: {Email}", loginDto.Email);
            
            // Find user by email
            var user = await this.userRepository.GetUserByEmail(loginDto.Email);
            if (user == null)
            {
                this.logger.LogWarning("Login failed: User not found - {Email}", loginDto.Email);
                throw new UnauthorizedAccessException("Invalid email or password.");
            }

            // Verify password
            if (!VerifyPassword(loginDto.Password, user.Password))
            {
                this.logger.LogWarning("Login failed: Invalid password - {Email}", loginDto.Email);
                throw new UnauthorizedAccessException("Invalid email or password.");
            }

            this.logger.LogInformation("User logged in successfully: {UserId} - {Email}", user.Id, user.Email);

            // Generate JWT token
            var token = GenerateJwtToken(user);

            return new AuthResponseDto
            {
                Token = token,
                User = new UserDto
                {
                    Id = user.Id,
                    Name = user.Name,
                    Email = user.Email,
                    Role = user.Role,
                    CreatedAt = user.CreatedAt,
                    UpdatedAt = user.UpdatedAt
                }
            };
        }

        private string GenerateJwtToken(UserEntity user)
        {
            var jwtSettings = this.configuration.GetSection("JwtSettings");
            var secretKey = jwtSettings["SecretKey"] ?? throw new InvalidOperationException("JWT SecretKey not configured");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(24),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        private bool VerifyPassword(string password, string hashedPassword)
        {
            return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
        }
    }
}
