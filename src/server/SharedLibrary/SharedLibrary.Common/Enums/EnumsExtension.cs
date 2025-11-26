using System.ComponentModel;
using System.Reflection;

namespace SharedLibrary.Common.Enums;

public static class EnumsExtension
{
	public static string GetDescription(this Enum value)
	{
		var field = value.GetType().GetField(value.ToString());
		var attr = (DescriptionAttribute)(field ?? throw new InvalidOperationException()).GetCustomAttribute(typeof(DescriptionAttribute))!;
		return attr.Description;
	}
}
