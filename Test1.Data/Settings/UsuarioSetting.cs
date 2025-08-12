using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Test1.Data.Entities;

namespace Test1.Data.Settings
{
    public class UsuarioSetting : IEntityTypeConfiguration<Usuario>
    {
        public void Configure(EntityTypeBuilder<Usuario> builder)
        {
            builder.HasKey(u => u.UsuarioID);
            builder.Property(p => p.UsuarioID).ValueGeneratedOnAdd();
        }
    }
}
