
namespace TagRfidModel.Entities
{
    public class Tag
    {
        public required int Id { get; set; }
        public required int MotoId { get; set; }
        public required string FaixaFrequencia { get; set; }
        public required string Banda { get; set; }
        public required string Aplicacao { get; set; }
        public MotoModel? Moto { get; set; }
    }
}
