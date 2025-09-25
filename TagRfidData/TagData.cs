using Microsoft.EntityFrameworkCore;
using TagRfidModel.Entities;

namespace TagRfidData
{
    public class TagData : DbContext
    {
        public TagData(DbContextOptions<TagData> options)
            : base(options) { }

        public DbSet<Tag> Tags { get; set; }
        public DbSet<MotoModel> Motos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuração da tabela MotoModel
            modelBuilder.Entity<MotoModel>(entity =>
            {
                entity.HasKey(m => m.id);
                entity.Property(m => m.placa).IsRequired();
                entity.Property(m => m.tipoMoto).IsRequired();
                entity.Property(m => m.numChassi).IsRequired();

                // Relacionamento 1:1 (Moto -> Tag)
                entity.HasOne(m => m.tag)
                      .WithOne(t => t.Moto)
                      .HasForeignKey<Tag>(t => t.MotoId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Configuração da tabela TagModel
            modelBuilder.Entity<Tag>(entity =>
            {
                entity.HasKey(t => t.Id);
                entity.Property(t => t.FaixaFrequencia).IsRequired();
                entity.Property(t => t.Banda).IsRequired();
                entity.Property(t => t.Aplicacao).IsRequired();
            });
        }
    }
}
