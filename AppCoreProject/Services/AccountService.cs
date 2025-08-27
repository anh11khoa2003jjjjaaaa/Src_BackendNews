using AppCoreProject.DTOs;
using AppCoreProject.Interfaces;
using AppCoreProject.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BCrypt.Net;

namespace AppCoreProject.Services
{
    public class AccountService
    {
        private readonly IAccountRepository _accountRepository;
        private readonly IUserRepository _userRepository;

        public AccountService(IAccountRepository accountRepository, IUserRepository userRepository)
        {
            _accountRepository = accountRepository;
            _userRepository = userRepository;
        }

        public async Task<Account> GetAccountByUsernameAsync(string username)
        {
            return await _accountRepository.GetAccountByUsernameAsync(username);
        }

        public async Task<IEnumerable<Account>> GetAllAccountsAsync()
        {
            return await _accountRepository.GetAllAccountsAsync();
        }

        public async Task<Account> GetAccountByIdAsync(int id)
        {
            return await _accountRepository.GetAccountByIdAsync(id);
        }

        public async Task AddAccountAsync(Account account)
        {
            await _accountRepository.AddAccountAsync(account);
        }

        public async Task UpdateAccountAsync(Account account)
        {
            await _accountRepository.UpdateAccountAsync(account);
        }

        public async Task DeleteAccountAsync(int id)
        {
            await _accountRepository.DeleteAccountAsync(id);
        }

        public async Task<Account> RegisterAsync(RegisterDto registerDto)
        {
            var existingAccount = await _accountRepository.GetAccountByUsernameAsync(registerDto.Username);
            if (existingAccount != null)
            {
                throw new Exception("Username already exists.");
            }

            var existingUser = await _userRepository.GetByEmailAsync(registerDto.Email);
            if (existingUser != null)
            {
                throw new Exception("Email already exists.");
            }

            var user = new User
            {
                Name = registerDto.Name,
                Birthday = registerDto.Birthday,
                Email = registerDto.Email,
                Phone = registerDto.Phone,
                CreateAt = DateTime.UtcNow
            };

            await _userRepository.CreateUserAsync(user);

            var account = new Account
            {
                Username = registerDto.Username,
                Password = BCrypt.Net.BCrypt.HashPassword(registerDto.Password),
                RoleId = 2,
                UserId = user.Id,
            };

            await _accountRepository.AddAccountAsync(account);
            return account;
        }

        public async Task ResetPasswordAsync(int accountId)
        {
            var account = await _accountRepository.GetAccountByIdAsync(accountId);
            if (account == null)
            {
                throw new Exception("Account not found.");
            }

            account.Password = BCrypt.Net.BCrypt.HashPassword(account.Username);
            await _accountRepository.UpdateAccountAsync(account);
        }

        public async Task ActivateAccountAsync(int accountId, bool isActive)
        {
            var account = await _accountRepository.GetAccountByIdAsync(accountId);
            if (account == null)
            {
                throw new Exception("Account not found.");
            }

            account.IsActive = isActive;
            await _accountRepository.UpdateAccountAsync(account);
        }

        public async Task ChangePasswordAsync(int accountId, string currentPassword, string newPassword)
        {
            // Lấy thông tin tài khoản
            var account = await _accountRepository.GetAccountByIdAsync(accountId);
            if (account == null)
            {
                throw new KeyNotFoundException("Account not found.");
            }

            // Xác thực mật khẩu hiện tại
            if (!BCrypt.Net.BCrypt.Verify(currentPassword, account.Password))
            {
                throw new UnauthorizedAccessException("Incorrect current password.");
            }

            // Thay đổi mật khẩu
            account.Password=BCrypt.Net.BCrypt.HashPassword(newPassword);

            // Lưu thay đổi vào cơ sở dữ liệu
            await _accountRepository.UpdateAccountAsync(account);
        }
    }
}
