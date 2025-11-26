using Auth.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SharedLibrary.Domain.Enums;

namespace Auth.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
	public void Configure(EntityTypeBuilder<User> builder)
	{
		builder.HasKey(t => t.Id);

		builder.Property(t => t.Email)
			.IsRequired()
			.HasMaxLength(256);

		builder.Property(t => t.PasswordHash)
			.IsRequired();

		builder.Property(t => t.Role)
			.HasConversion(
				role => role.ToString(),
				value => Enum.Parse<Role>(value)
			);

		builder.Property(t => t.FirstName)
			.IsRequired()
			.HasMaxLength(100);

		builder.Property(t => t.LastName)
			.IsRequired()
			.HasMaxLength(100);

		builder.Property(t => t.CreatedAt)
			.IsRequired();

		builder.Property(t => t.UpdatedAt)
			.IsRequired();

		builder.HasOne(t => t.RefreshToken)
			.WithOne(r => r.User)
			.HasForeignKey<RefreshToken>(r => r.UserId);

		builder.HasData(new User
		{
			Id = Guid.Parse("54A27305-DAA2-426A-AE2A-1E4AF5FCED4B"),
			Email = "admin@gmail.com",
			PasswordHash = "...",
			Role = Role.Admin,
			FirstName = "admin",
			LastName = "admin",
			CreatedAt = new DateTime(2025, 10, 27)
		});
	}
}