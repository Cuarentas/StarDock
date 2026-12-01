using System;

namespace StarDock.Models;

public sealed class VlessNode
{
    public string Name { get; set; } = "VLESS 节点";

    public string Id { get; set; } = "";

    public string Address { get; set; } = "";

    public int Port { get; set; }

    public string Encryption { get; set; } = "none";

    public string Network { get; set; } = "tcp";

    public string Security { get; set; } = "none";

    public string? Sni { get; set; }

    public string? Fingerprint { get; set; }

    public string? PublicKey { get; set; }

    public string? ShortId { get; set; }

    public string? Flow { get; set; }

    public string? Path { get; set; }

    public string? Host { get; set; }

    public string? ServiceName { get; set; }

    public string? Remarks { get; set; }

    public static VlessNode Parse(string link)
    {
        if (string.IsNullOrWhiteSpace(link))
            throw new FormatException("节点链接不能为空。");

        if (!Uri.TryCreate(link.Trim(), UriKind.Absolute, out var uri) ||
            !uri.Scheme.Equals("vless", StringComparison.OrdinalIgnoreCase))
        {
            throw new FormatException("链接格式无效，请使用 vless:// 开头的链接。");
        }

        if (string.IsNullOrWhiteSpace(uri.UserInfo))
            throw new FormatException("链接中缺少 UUID。");

        var id = Uri.UnescapeDataString(uri.UserInfo);

        if (!Guid.TryParse(id, out _))
            throw new FormatException("UUID 格式无效。");

        if (string.IsNullOrWhiteSpace(uri.Host))
            throw new FormatException("链接中缺少服务器地址。");

        if (uri.Port is < 1 or > 65535)
            throw new FormatException("端口必须在 1 到 65535 之间。");

        var query = ParseQuery(uri.Query);

        string Get(string key, string fallback = "") =>
            query.TryGetValue(key, out var value) ? value : fallback;

        var node = new VlessNode
        {
            Id = id,
            Address = uri.Host,
            Port = uri.Port,
            Name = string.IsNullOrWhiteSpace(uri.Fragment)
                ? $"{uri.Host}:{uri.Port}"
                : Uri.UnescapeDataString(uri.Fragment.TrimStart('#')),
            Encryption = Get("encryption", "none"),
            Network = Get("type", "tcp").ToLowerInvariant(),
            Security = Get("security", "none").ToLowerInvariant(),
            Sni = EmptyToNull(Get("sni", Get("servername"))),
            Fingerprint = EmptyToNull(Get("fp")),
            PublicKey = EmptyToNull(Get("pbk")),
            ShortId = EmptyToNull(Get("sid")),
            Flow = EmptyToNull(Get("flow")),
            Path = EmptyToNull(Get("path")),
            Host = EmptyToNull(Get("host")),
            ServiceName = EmptyToNull(Get("serviceName")),
            Remarks = EmptyToNull(Get("remarks"))
        };

        return node;
    }

    private static string? EmptyToNull(string value) =>
        string.IsNullOrWhiteSpace(value) ? null : value;

    private static System.Collections.Generic.Dictionary<string, string> ParseQuery(
        string queryString)
    {
        var result = new System.Collections.Generic.Dictionary<string, string>(
            StringComparer.OrdinalIgnoreCase);

        var query = queryString.TrimStart('?');

        if (query.Length == 0)
            return result;

        foreach (var part in query.Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var pair = part.Split('=', 2);
            var key = Uri.UnescapeDataString(pair[0].Replace("+", " "));
            var value = pair.Length > 1
                ? Uri.UnescapeDataString(pair[1].Replace("+", " "))
                : "";

            result[key] = value;
        }

        return result;
    }
}
