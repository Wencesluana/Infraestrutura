using System;

namespace infra.Models
{
    public class MaterialRastreio
    {
        public string? Material { get; set; }
        public int? Quantidade { get; set; }
        public string? FilialQueVeio { get; set; }
        public string? Defeito { get; set; }
        public string? ChamadoReferente { get; set; }
        public string? Tratativa { get; set; }
        public bool? JaFoiSubstituido { get; set; }
        public decimal? CustoGerado { get; set; }
        public DateTime DataChegada { get; set; }
        public DateTime DataSaidaFilial { get; set; }
        public string? Destino { get; set; }
        public string? RastreioMateriais { get; set; }
    }
}
