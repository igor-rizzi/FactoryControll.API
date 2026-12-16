using FactoryControll.Domain.Entities.Administracao;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FactoryControll.InfraData.Configuracoes;

internal sealed class FuncaoConfiguration : IEntityTypeConfiguration<Funcao>
{
    public void Configure(EntityTypeBuilder<Funcao> builder)
    {
        builder.ToTable("Funcoes");
        builder.HasKey(f => f.Id);
        builder.Property(f => f.Nome).IsRequired().HasMaxLength(Funcao.NomeTamanhoMaximo);
        builder.Property(f => f.Descricao).IsRequired().HasMaxLength(Funcao.DescricaoTamanhoMaximo);
        builder.HasIndex(f => f.Nome).IsUnique();
    }
}
