namespace infra.Models
{
    public class Rota
    {
        public string? FiliaisNaRota { get; set; }

        // Material (um registro simples por formulário; para múltiplos itens você poderia usar uma lista)
        public string? MaterialModelo { get; set; }
        public int? MaterialQuantidade { get; set; }
        public string? MaterialPatrimonio { get; set; }
        public string? MaterialFilialPrevista { get; set; }

        public string? Responsavel { get; set; }
        public string? Ajudante { get; set; }
        public string? PlacaCarro { get; set; }
        public string? ModeloCarro { get; set; }
        public string? Km { get; set; }
        public string? PrevisaoChegada { get; set; }

        public string? IdRota { get; set; }
    }
}
