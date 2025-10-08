using Domain.Entity.Enum;

namespace Domain.Entity
{
    public class Jogo : EntityBase
    {
        public string Id { get; set; }
        public string Nome { get; set; }
        public string Empresa { get; set; }
        public double Preco { get; set; }

        public EClassificacao Classificacao { get; set; }
        public EGenero Genero { get; set; }
    }
}
