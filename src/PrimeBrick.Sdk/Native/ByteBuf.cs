// ByteBuf — node Buffer operation equivalents over byte[] (hand-written
// driver seam, class B). Encoding-exact: base64url is the unpadded RFC 4648
// alphabet exactly as node emits it; hex is lowercase exactly as node emits
// it (Convert.ToHexString uppercases — lowered here, byte-exactness is the
// contract).

using System.Text;

namespace PrimeBrick.Sdk.Native;

/// <summary>Buffer-equivalent static operations — encoding-exact mirrors.</summary>
public static class ByteBuf
{
    /// <summary>Decodes unpadded base64url — node Buffer.from(x, "base64url").</summary>
    public static byte[] FromBase64Url(string text)
    {
        var b64 = text.Replace('-', '+').Replace('_', '/');
        switch (b64.Length % 4)
        {
            case 2: b64 += "=="; break;
            case 3: b64 += "="; break;
        }
        return global::System.Convert.FromBase64String(b64);
    }

    /// <summary>Encodes unpadded base64url — node buf.toString("base64url").</summary>
    public static string ToBase64Url(byte[] data) =>
        global::System.Convert.ToBase64String(data).Replace('+', '-').Replace('/', '_').TrimEnd('=');

    /// <summary>Decodes lowercase hex — node Buffer.from(x, "hex").</summary>
    public static byte[] FromHex(string hex) => global::System.Convert.FromHexString(hex);

    /// <summary>Encodes LOWERCASE hex — node buf.toString("hex") byte-exact.</summary>
    public static string ToHex(byte[] data) => global::System.Convert.ToHexString(data).ToLowerInvariant();

    /// <summary>utf8 bytes — node Buffer.from(x, "utf8").</summary>
    public static byte[] FromUtf8(string text) => Encoding.UTF8.GetBytes(text);

    /// <summary>utf8 text — node buf.toString("utf8").</summary>
    public static string ToUtf8(byte[] data) => Encoding.UTF8.GetString(data);

    /// <summary>Concatenation — node Buffer.concat, order-exact.</summary>
    public static byte[] Concat(params byte[][] parts)
    {
        var total = 0;
        foreach (var p in parts) total += p.Length;
        var result = new byte[total];
        var offset = 0;
        foreach (var p in parts)
        {
            global::System.Array.Copy(p, 0, result, offset, p.Length);
            offset += p.Length;
        }
        return result;
    }

    /// <summary>View semantics copy — node buf.subarray(start, end-exclusive).</summary>
    public static byte[] Slice(byte[] data, int start, int? end = null)
    {
        var e = end ?? data.Length;
        var len = e - start;
        var result = new byte[len];
        global::System.Array.Copy(data, start, result, 0, len);
        return result;
    }
}
