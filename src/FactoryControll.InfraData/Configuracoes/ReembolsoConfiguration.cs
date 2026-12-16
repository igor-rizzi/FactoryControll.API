using FactoryControll.Domain.Entities.Reembolsos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FactoryControll.InfraData.Configuracoes;

internal sealed class ReembolsoConfiguration : IEntityTypeConfiguration<Reembolso>
{
    public void Configure(EntityTypeBuilder<Reembolso> builder)
    {
        builder.ToTable("Reembolsos");
        builder.HasKey(r => r.Id);

        builder.Property(r => r.Titulo).IsRequired().HasMaxLength(Reembolso.TituloTamanhoMaximo);
        builder.Property(r => r.Descricao).IsRequired().HasMaxLength(Reembolso.DescricaoTamanhoMaximo);
        builder.Property(r => r.Valor).IsRequired().HasPrecision(18, 2);
        builder.Property(r => r.DataDespesa).IsRequired();
        builder.Property(r => r.Status).IsRequired().HasConversion<int>();
        builder.Property(r => r.DataCriacao).IsRequired();

        builder.Property(r => r.ComprovanteNomeArquivo).IsRequired().HasMaxLength(Reembolso.ComprovanteNomeArquivoTamanhoMaximo);
        builder.Property(r => r.ComprovanteContentType).IsRequired().HasMaxLength(Reembolso.ComprovanteContentTypeTamanhoMaximo);
        builder.Property(r => r.ComprovanteConteudo).IsRequired();

        builder.HasIndex(r => r.ColaboradorId);

        builder.HasOne(r => r.Colaborador).WithMany().HasForeignKey(r => r.ColaboradorId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(r => r.TipoDespesa).WithMany().HasForeignKey(r => r.TipoDespesaId).OnDelete(DeleteBehavior.Restrict);
    }
}
