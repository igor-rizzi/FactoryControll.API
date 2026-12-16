using FactoryControll.Domain.Entities.Colaboradores;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FactoryControll.InfraData.Configuracoes;

internal sealed class ColaboradorConfiguration : IEntityTypeConfiguration<Colaborador>
{
    public void Configure(EntityTypeBuilder<Colaborador> builder)
    {
        builder.ToTable("Colaboradores");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Cpf).IsRequired().HasMaxLength(Colaborador.CpfTamanho);
        builder.Property(c => c.Nome).IsRequired().HasMaxLength(Colaborador.NomeTamanhoMaximo);
        builder.Property(c => c.Email).IsRequired().HasMaxLength(Colaborador.EmailTamanhoMaximo);

        // DateOnly => coluna "date": datas de calendário não têm fuso horário.
        builder.Property(c => c.DataNascimento).IsRequired();
        builder.Property(c => c.DataAdmissao).IsRequired();
        builder.Property(c => c.DataRescisao);

        builder.HasIndex(c => c.Cpf).IsUnique();
        builder.HasIndex(c => c.Email).IsUnique();

        builder.HasOne(c => c.Cargo).WithMany().HasForeignKey(c => c.CargoId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(c => c.Funcao).WithMany().HasForeignKey(c => c.FuncaoId).OnDelete(DeleteBehavior.Restrict);
    }
}
