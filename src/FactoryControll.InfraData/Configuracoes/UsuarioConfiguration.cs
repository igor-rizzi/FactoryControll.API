using FactoryControll.Domain.Entities.Usuarios;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FactoryControll.InfraData.Configuracoes;

internal sealed class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("Usuarios");
        builder.HasKey(u => u.Id);

        builder.Property(u => u.Nome).IsRequired().HasMaxLength(Usuario.NomeTamanhoMaximo);
        builder.Property(u => u.Email).IsRequired().HasMaxLength(Usuario.EmailTamanhoMaximo);
        builder.Property(u => u.TipoUsuario).IsRequired().HasConversion<int>();

        builder.HasIndex(u => u.Email).IsUnique();

        builder.HasOne(u => u.Colaborador)
            .WithOne()
            .HasForeignKey<Usuario>(u => u.ColaboradorId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
