using AppCoreProject.DTOs;
using AppCoreProject.Interfaces;
using AppCoreProject.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using AppCoreProject.Entities;
using Microsoft.EntityFrameworkCore;

namespace WebNewsApi.Controllers
{
    [Route("accounts")]
    [ApiController]
    public class AccountsController : ControllerBase
    {
        private readonly AccountService _accountService;
        private readonly IAuthService _authService;
        private readonly RoleService _roleService;
        private readonly EmailService _emailService;
        private readonly AppDbContext _dbContext;

        public AccountsController(AccountService accountService, IAuthService authService, RoleService roleService, EmailService emailService, AppDbContext dbContext)
        {
            _accountService = accountService;
            _authService = authService;
            _roleService = roleService;
            _emailService = emailService;
            _dbContext = dbContext;
        }

        [HttpGet("getAll")]
        public async Task<ActionResult<IEnumerable<Account>>> GetAll(int pageNumber = 1, int pageSize = 5)
        {
            var skip = (pageNumber - 1) * pageSize;

            var accounts = await _accountService.GetAllAccountsAsync();

            var pagedAccounts = accounts.Skip(skip).Take(pageSize).ToList();

            return Ok(new
            {
                data = pagedAccounts,
                totalCount = accounts.Count(),
                pageNumber = pageNumber,
                pageSize = pageSize
            });
        }

        [HttpGet("getById/{id}")]
        public async Task<ActionResult<Account>> GetById(int id)
        {
            var account = await _accountService.GetAccountByIdAsync(id);
            if (account == null)
            {
                return NotFound();
            }
            return Ok(account);
        }

        [HttpPost("create")]
        public async Task<ActionResult> Create(Account account)
        {
            await _accountService.AddAccountAsync(account);
            return CreatedAtAction(nameof(GetById), new { id = account.Id }, account);
        }

        [HttpPut("update/{id}")]
        public async Task<ActionResult> Update(int id, Account account)
        {
            if (id != account.Id)
            {
                return BadRequest();
            }

            await _accountService.UpdateAccountAsync(account);
            return NoContent();
        }

        [HttpDelete("delete/{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            await _accountService.DeleteAccountAsync(id);
            return NoContent();
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            var account = await _accountService.GetAccountByUsernameAsync(loginDto.Username);

            if (account == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, account.Password))
            {
                return Unauthorized("Invalid username or password");
            }

            if (account.IsActive != true)
            {
                return Unauthorized("Tài khoản của bạn đã bị vô hiệu hóa.");
            }

            var token = _authService.GenerateJwtToken(account);
            return Ok(new { Token = token });
        }

        [HttpPost("register")]
        public async Task<ActionResult<Account>> Register(RegisterDto registerDto)
        {
            try
            {
                var account = await _accountService.RegisterAsync(registerDto);
                return CreatedAtAction(nameof(GetById), new { id = account.Id }, account);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("resetPassword/{id}")]
        public async Task<IActionResult> ResetPassword(int id)
        {
            var account = await _accountService.GetAccountByIdAsync(id);
            if (account == null)
            {
                return NotFound("Tài khoản không tồn tại.");
            }

            account.Password = BCrypt.Net.BCrypt.HashPassword(account.Username);
            await _accountService.UpdateAccountAsync(account);
            return Ok("Mật khẩu đã được khôi phục.");
        }



        [HttpPut("activate/{id}")]
        public async Task<IActionResult> ActivateAccount(int id, [FromBody] bool isActive)
        {
            if (isActive != true && isActive != false)
            {
                return BadRequest("Trạng thái isActive không hợp lệ.");
            }

            var account = await _accountService.GetAccountByIdAsync(id);
            if (account == null)
            {
                return NotFound("Tài khoản không tồn tại.");
            }

            account.IsActive = isActive;
            await _accountService.UpdateAccountAsync(account);
            return Ok("Trạng thái tài khoản đã được cập nhật.");
        }

        [HttpPut("assignRole/{id}")]
        public async Task<IActionResult> AssignRole(int id, [FromBody] int roleId)
        {
            var account = await _accountService.GetAccountByIdAsync(id);
            if (account == null)
            {
                return NotFound("Tài khoản không tồn tại.");
            }

            var role = await _roleService.GetRoleByIdAsync(roleId);
            if (role == null)
            {
                return BadRequest("Vai trò không hợp lệ.");
            }

            account.RoleId = roleId;
            await _accountService.UpdateAccountAsync(account);
            return Ok("Vai trò đã được cập nhật.");
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequestDto request)
        {
            var user = await _dbContext.Users
                .Include(u => u.Accounts)
                .FirstOrDefaultAsync(u => u.Accounts.Any(a => a.Username == request.Username));

            if (user == null)
            {
                return BadRequest("Tài khoản không tồn tại.");
            }

            var account = user.Accounts.FirstOrDefault(a => a.Username == request.Username);
            if (account == null || user.Email != request.Email)
            {
                return BadRequest("Email không đúng.");
            }

            var otpCode = GenerateOtp();
            var otpToken = new Otptoken
            {
                AccountId = account.Id,
                Otpcode = otpCode,
                CreatedAt = DateTime.UtcNow,
                ExpiryAt = DateTime.UtcNow.AddMinutes(3),
                IsUsed = false
            };

            _dbContext.Otptokens.Add(otpToken);
            await _dbContext.SaveChangesAsync();

            var body = $"Mã OTP của bạn là: {otpCode}";
            await _emailService.SendEmailAsync(user.Email, "Mã OTP Quên Mật Khẩu", body);

            return Ok("Mã OTP đã được gửi tới email của bạn.");
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequestDto request)
        {
            var otpToken = await _dbContext.Otptokens
                .FirstOrDefaultAsync(ot => ot.Otpcode == request.OtpCode && ot.IsUsed.HasValue && !ot.IsUsed.Value && ot.ExpiryAt > DateTime.UtcNow);

            if (otpToken == null)
            {
                return BadRequest("Mã OTP không hợp lệ hoặc đã hết hạn.");
            }

            var account = await _dbContext.Accounts.FindAsync(otpToken.AccountId);
            if (account == null)
            {
                return BadRequest("Tài khoản không tồn tại.");
            }

            account.Password = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
            otpToken.IsUsed = true;
            await _dbContext.SaveChangesAsync();

            return Ok("Mật khẩu đã được thay đổi.");
        }

        private string GenerateOtp()
        {
            Random random = new Random();
            return random.Next(100000, 999999).ToString();
        }
        //Bổ sung hàm đổi mật khẩu
        [HttpPut("changePassword/{id}")]
        public async Task<IActionResult> ChangePassword(int id, [FromBody] ChangePassDto changePassDto)
        {
            if (changePassDto == null)
            {
                return BadRequest("Invalid request body.");
            }

            // Kiểm tra xác nhận mật khẩu
            if (changePassDto.PassWordNew != changePassDto.ConfirmPassWord)
            {
                return BadRequest("Confirmation password does not match.");
            }

            try
            {
                // Thực hiện đổi mật khẩu
                await _accountService.ChangePasswordAsync(id, changePassDto.CurrenPassword, changePassDto.PassWordNew);
                return Ok("Password has been successfully changed.");
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message); // Tài khoản không tồn tại
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(ex.Message); // Mật khẩu hiện tại không đúng
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}"); // Lỗi không xác định
            }
        }
    }
}
