using System.ComponentModel;

namespace SharedLibrary.Domain.Enums;

public enum Role
{
	[Description(nameof(User))]
	User = 0,
	[Description(nameof(Admin))]
	Admin = 1,
	[Description(nameof(All))]
	All = 2
}
