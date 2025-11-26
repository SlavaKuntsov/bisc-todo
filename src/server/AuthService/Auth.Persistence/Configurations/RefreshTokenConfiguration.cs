using Auth.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Auth.Persistence.Configurations;

public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
	public void Configure(EntityTypeBuilder<RefreshToken> builder)
	{
		builder.HasKey(t => t.Id);

		builder.Property(t => t.UserId)
			.IsRequired();

		builder.Property(t => t.Token)
			.IsRequired()
			.HasMaxLength(500);

		builder.Property(t => t.ExpiresAt)
			.IsRequired();

		builder.Property(t => t.CreatedAt)
			.IsRequired();

		builder.Property(t => t.IsRevoked)
			.IsRequired();

		builder.HasOne(t => t.User)
			.WithOne(r => r.RefreshToken)
			.HasForeignKey<RefreshToken>(r => r.UserId);
	}
}