using Npgsql;

namespace PennyPilotApi.Extensions;

public static class ConnectionStringExtension
{
  /// <summary>
  /// Npgsql only understands key/value connection strings. Hosted providers
  /// (Neon, Fly Postgres, Heroku, ...) hand out URIs such as
  /// postgresql://user:pass@host:5432/db?sslmode=require, so convert those.
  /// Key/value strings are returned unchanged.
  /// </summary>
  public static string ToNpgsqlConnectionString(this string connectionString)
  {
    if (!connectionString.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase) &&
        !connectionString.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase))
    {
      return connectionString;
    }

    var uri = new Uri(connectionString);
    var userInfo = uri.UserInfo.Split(':', 2);

    var builder = new NpgsqlConnectionStringBuilder
    {
      Host = uri.Host,
      Port = uri.Port > 0 ? uri.Port : 5432,
      Database = Uri.UnescapeDataString(uri.AbsolutePath.TrimStart('/')),
      Username = Uri.UnescapeDataString(userInfo[0]),
    };

    if (userInfo.Length > 1)
    {
      builder.Password = Uri.UnescapeDataString(userInfo[1]);
    }

    var query = uri.Query.TrimStart('?');
    foreach (var pair in query.Split('&', StringSplitOptions.RemoveEmptyEntries))
    {
      var parts = pair.Split('=', 2);
      var key = Uri.UnescapeDataString(parts[0]).ToLowerInvariant();
      var value = parts.Length > 1 ? Uri.UnescapeDataString(parts[1]) : string.Empty;
      // Enum values like "verify-full" map to Npgsql's "VerifyFull".
      var enumValue = value.Replace("-", string.Empty);

      switch (key)
      {
        case "sslmode":
          builder.SslMode = Enum.Parse<SslMode>(enumValue, ignoreCase: true);
          break;
        case "channel_binding":
          builder.ChannelBinding = Enum.Parse<ChannelBinding>(enumValue, ignoreCase: true);
          break;
        default:
          // Pass through anything else Npgsql recognises (e.g. Pooling, Timeout).
          builder[key] = value;
          break;
      }
    }

    return builder.ConnectionString;
  }
}
