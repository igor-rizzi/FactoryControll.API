using FactoryControll.InfraData.Identidade;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FactoryControll.InfraData.Configuracoes;

internal sealed class UsuarioIdentityConfiguration : IEntityTypeConfiguration<UsuarioIdentity>
{
    public void Configure(EntityTypeBuilder<UsuarioIdentity> builder)
    {
        builder.HasOne(u => u.UsuarioApp)
            .WithOne()
            .HasForeignKey<UsuarioIdentity>(u => u.UsuarioAppId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
