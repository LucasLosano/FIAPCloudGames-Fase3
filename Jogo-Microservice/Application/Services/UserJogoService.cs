using Application.DTOs;
using Application.Exceptions;
using Application.Helper;
using AutoMapper;
using Domain.Entity;
using Domain.Repository;
using Nest;
namespace Application.Services
{
    public class UserJogoService
    {
        IUserJogoRepository _userJogosRepository;
        IMapper _mapper;
        BaseLogger<UserJogoService> _logger;
        public UserJogoService(IUserJogoRepository userJogosRepository, IMapper mapper, BaseLogger<UserJogoService> logger)
        {
            _userJogosRepository = userJogosRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task AddUserJogo(string email,  Jogo jogo)
        {            
            await _userJogosRepository.Add(new UserJogo () { Id = Guid.NewGuid().ToString(),  Email = email, JogoId = jogo .Id});
            _logger.LogInformation("Jogo adquirido com sucesso.");
        }

        public async Task<List<JogoDTO>> GetAllJogosByEmail(string email)
        {
            _logger.LogInformation($"Buscando todos os jogos de {email}.");
            List<UserJogo> jogos = (await _userJogosRepository.GetByEmail(email)).ToList();
            _logger.LogInformation($"{jogos.Count} jogos retonaram.");
            return _mapper.Map<List<JogoDTO>>(jogos.Select(jogo => jogo.Jogo));
        }
    }
}
