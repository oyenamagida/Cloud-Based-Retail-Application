using System.Text.Json;

namespace ABCRetail.Services
{
    public static class SessionExtentions
    {

        public static void SetObject<T>(this ISession session, string key, T value)
           
            => session.SetString(key, JsonSerializer.Serialize(value));

        public static T? GetObject<T>(this ISession session, string key)
            => session.GetString(key) is string json
            ? JsonSerializer .Deserialize<T>(json) : default;
 
    }
}
