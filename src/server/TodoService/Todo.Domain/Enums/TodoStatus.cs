using System.ComponentModel;

namespace Todo.Domain.Enums;

public enum TodoStatus
{
	[Description("Started")]
	NOT_STARTED = 0,
	[Description("In progress")]
	IN_PROGRESS = 1,
	[Description("Completed")]
	COMPLETED = 2
}
