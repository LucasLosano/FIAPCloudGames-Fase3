using Application.DTOs;
using AutoMapper;
using Domain.Entity;

namespace Application.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Jogo, JogoDTO>();
            CreateMap<JogoDTO, Jogo>();
            CreateMap<JogoDTO, JogoIndex>();
            CreateMap<JogoIndex, JogoDTO>();
            CreateMap<UserJogo, UserJogoIndex>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => Guid.NewGuid().ToString()))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
            .ForMember(dest => dest.Nome, opt => opt.MapFrom(src => src.Jogo.Nome))
            .ForMember(dest => dest.Empresa, opt => opt.MapFrom(src => src.Jogo.Empresa))
            .ForMember(dest => dest.Preco, opt => opt.MapFrom(src => src.Jogo.Preco))
            .ForMember(dest => dest.Classificacao, opt => opt.MapFrom(src => src.Jogo.Classificacao))
            .ForMember(dest => dest.Genero, opt => opt.MapFrom(src => src.Jogo.Genero));
        }
    }
}
