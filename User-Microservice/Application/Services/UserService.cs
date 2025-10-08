using Application.DTOs;
using Application.Exceptions;
using Application.Helper;
using AutoMapper;
using Domain.Entity;
using Domain.Repository;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace Application.Services
{
    public class UserService
    {
        IUserRepository _userRepository;
        IMapper _mapper;
        BaseLogger<UserService> _logger;
        private readonly IConfiguration _configuration;

        public UserService(IUserRepository userRepository, IMapper mapper, IConfiguration configuration, BaseLogger<UserService> logger)
        {
            _userRepository = userRepository;
            _mapper = mapper;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task AddUser(UserDTO userDTO)
        {
            _logger.LogInformation($"Adicionando nova user.");

            ValidateUser(userDTO);
            userDTO.Senha = GenerateGuidFromSenha(userDTO.Senha);
            var userToAdd = _mapper.Map<User>(userDTO);
            await _userRepository.Add(userToAdd);

            _logger.LogInformation($"Nova user adicionada.");
        }

        public async Task ReactivateUserById(int id)
        {
            _logger.LogInformation($"Reativando user com Id:{id}");
            User user = await _userRepository.GetById(id);

            if (user == null)
                throw new NotFoundException("Não existe user com Id: " + id);

            user.IsActive = true;
            _logger.LogInformation($"User com Id:{id} reativado");
            await _userRepository.Update(user);
        }

        public async Task<LoggedDTO> Login(LoginDTO loginDTO)
        {
            _logger.LogInformation($"Efetuando login para {loginDTO.Email}.");
            loginDTO.Senha = GenerateGuidFromSenha(loginDTO.Senha);
            User user = await _userRepository.GetUserByEmailESenha(loginDTO.Email, loginDTO.Senha);
            if (user == null)
                throw new NotFoundException("Email ou senha inválidos");
            if (!user.IsActive)
                throw new BadDataException("Conta inativa.");

            LoggedDTO loggedDTO = new LoggedDTO() { Email = loginDTO.Email, Token = GenerateJwtToken(user) };

            _logger.LogInformation($"Login efetuado para {loginDTO.Email}.");
            return loggedDTO;
        }

        private void ValidateUser(UserDTO user)
        {
            string errorMessage = "";
            errorMessage = ValidationHelper.ValidaEmpties<UserDTO>(user, errorMessage);

            if (!IsEmailValid(user.Email))
                errorMessage += "Email inválido. ";

            if (!IsSenhaValid(user.Senha))
                errorMessage += "Senha deve conter no mínimo de 8 caracteres com números, letras e caracteres especiais. ";

            if(!string.IsNullOrEmpty(errorMessage))
                throw new BadDataException(errorMessage.Trim());
        }

        

        private bool IsEmailValid(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            var pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern, RegexOptions.IgnoreCase);
        }

        private bool IsSenhaValid(string senha)
        {
            if (string.IsNullOrWhiteSpace(senha))
                return false;

            // Pelo menos 8 caracteres, 1 letra, 1 número e 1 caractere especial
            var pattern = @"^(?=.*[A-Za-z])(?=.*\d)(?=.*[@$!%*#?&^+=_\-])[A-Za-z\d@$!%*#?&^+=_\-]{8,}$";
            return Regex.IsMatch(senha, pattern);
        }



        private string GenerateGuidFromSenha(string senha)
        {
            using var sha256 = SHA256.Create();
            var hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(senha));

            var guidBytes = new byte[16];
            Array.Copy(hash, guidBytes, 16);

            var guid = new Guid(guidBytes);
            return guid.ToString();
        }

        private string GenerateJwtToken(User user)
        {
            var key = Encoding.UTF8.GetBytes(_configuration["Jwt:SecretKey"]);
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Email),
                new Claim(ClaimTypes.Role, user.Role.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken
            (
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(int.Parse(_configuration["Jwt:ExpiresInMinutes"])),
                issuer: _configuration["Jwt:Issuer"],
                signingCredentials: new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
