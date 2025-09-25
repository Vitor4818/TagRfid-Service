namespace TagRfidModel.DTOs
{
    public class UpdateTagDto
    {
        public int? MotoId { get; set; }
        public string? FaixaFrequencia { get; set; }
        public string? Banda { get; set; }
        public string? Aplicacao { get; set; }
    }
}
