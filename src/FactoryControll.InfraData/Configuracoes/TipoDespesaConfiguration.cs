using FactoryControll.Domain.Entities.Administracao;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FactoryControll.InfraData.Configuracoes;

internal sealed class TipoDespesaConfiguration : IEntityTypeConfiguration<TipoDespesa>
{
    public void Configure(EntityTypeBuilder<TipoDespesa> builder)
    {
        builder.ToTable("TiposDespesa");
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Descricao).IsRequired().HasMaxLength(TipoDespesa.DescricaoTamanhoMaximo);
    }
}
