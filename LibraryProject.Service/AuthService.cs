using LibraryProject.Core.IRepository;
using LibraryProject.Core.IServices;
using LibraryProject.Core.Models;
using LibraryProject.Core.Resources;

namespace LibraryProject.Service
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IJwtService _jwtService;
        private readonly IMemberRepository _memberRepository; // ✅ חדש

        public AuthService(IUserRepository userRepository, IJwtService jwtService, IMemberRepository memberRepository)
        {
            _userRepository = userRepository;
            _jwtService = jwtService;
            _memberRepository = memberRepository; // ✅ חדש
        }

        public async Task<string> LoginAsync(LoginRequest request)
        {
            // ✅ חיפוש לפי Email
            var user = await _userRepository.GetByEmailAsync(request.Email);

            if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                throw new Exception("אימייל או סיסמה שגויים");

            return _jwtService.GenerateToken(user.Email, user.Role, user.Id, user.MemberId);
        }

        public async Task RegisterAsync(RegisterRequest request)
        {
            // ✅ בדיקת Email
            if (await _userRepository.EmailExistsAsync(request.Email))
                throw new Exception("האימייל כבר רשום במערכת");

            var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password, workFactor: 12);

            int? memberId = null;
            if (request.Role != "Admin" && request.FullName != null)
            {
                var member = new Member
                {
                    FullName = request.FullName,
                    Email = request.Email, // ✅ אותו Email
                    PhoneNumber = request.PhoneNumber ?? "",
                    CreatedAt = DateTime.Now
                };
                await _memberRepository.AddAsync(member);
                memberId = member.Id;
            }

            var user = new User
            {
                Email = request.Email, // ✅ במקום Username
                PasswordHash = passwordHash,
                Role = request.Role ?? "User",
                MemberId = memberId,
                CreatedAt = DateTime.Now
            };

            await _userRepository.AddAsync(user);
        }
    }
}