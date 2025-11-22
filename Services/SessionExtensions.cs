using System.Text.Json;
using System.Text.Json.Serialization;

namespace Lab3._1.Services;

public static class SessionExtensions
{
	private static readonly JsonSerializerOptions JsonOptions = new()
	{
		PropertyNameCaseInsensitive = true,
		DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
		WriteIndented = false
	};

	public static void SetJson(this ISession session, string key, object value)
	{
		session.SetString(key, JsonSerializer.Serialize(value, JsonOptions));
	}

	public static T? GetJson<T>(this ISession session, string key)
	{
		var data = session.GetString(key);
		if (string.IsNullOrEmpty(data))
			return default;
		
		try
		{
			return JsonSerializer.Deserialize<T>(data, JsonOptions);
		}
		catch
		{
			return default;
		}
	}
}


