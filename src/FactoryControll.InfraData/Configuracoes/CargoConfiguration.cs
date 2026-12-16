using FactoryControll.Domain.Entities.Administracao;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FactoryControll.InfraData.Configuracoes;

internal sealed class CargoConfiguration : IEntityTypeConfiguration<Cargo>
{
    public void Configure(EntityTypeBuilder<Cargo> builder)
    {
        builder.ToTable("Cargos");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Nome).IsRequired().HasMaxLength(Cargo.NomeTamanhoMaximo);
        builder.Property(c => c.Descricao).IsRequired().HasMaxLength(Cargo.DescricaoTamanhoMaximo);
        builder.HasIndex(c => c.Nome).IsUnique();
    }
}
