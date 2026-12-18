// NativeCrypto — the class-B driver seam for node:crypto operations
// (arch-polyglot-csharp-microservices.md §10.2 fabric-crypto: "A + BCL
// crypto"). HAND-WRITTEN, never generated — the generated conversion emits
// mechanical calls into this port; this file is the reviewed implementation
// of the reference operational shape over System.Security.Cryptography.
//
// Shape fidelity contract: node streams cipher bytes through update/final;
// the reference always concatenates the two outputs — so this port accumulates
// plaintext in Update and produces the full ciphertext at Final. Concatenation
// equality is exact; interleaved-read deviation is impossible in the reference
// usage (ledgered adaptation decision).

using System.Security.Cryptography;
using System.Text;

namespace PrimeBrick.Sdk.Native;

/// <summary>Factory entry points mirroring the node:crypto creation calls.</summary>
public static class NativeCrypto
{
    /// <summary>HMAC-SHA256 factory — the only algorithm the reference uses.</summary>
    public static NativeHmac CreateHmac(string algorithm, string keyUtf8)
    {
        if (algorithm != "sha256") throw new global::System.NotSupportedException($"NativeCrypto: algorithm '{algorithm}' outside the reference shape (sha256 only)");
        return new NativeHmac(Encoding.UTF8.GetBytes(keyUtf8));
    }

    /// <summary>AES-256-GCM cipher factory — the only algorithm the reference uses.</summary>
    public static NativeCipher CreateCipheriv(string algorithm, byte[] key, byte[] iv)
    {
        if (algorithm != "aes-256-gcm") throw new global::System.NotSupportedException($"NativeCrypto: algorithm '{algorithm}' outside the reference shape (aes-256-gcm only)");
        return new NativeCipher(key, iv);
    }

    /// <summary>AES-256-GCM decipher factory.</summary>
    public static NativeDecipher CreateDecipheriv(string algorithm, byte[] key, byte[] iv)
    {
        if (algorithm != "aes-256-gcm") throw new global::System.NotSupportedException($"NativeCrypto: algorithm '{algorithm}' outside the reference shape (aes-256-gcm only)");
        return new NativeDecipher(key, iv);
    }

    /// <summary>Cryptographically secure random bytes — node randomBytes exact.</summary>
    public static byte[] RandomBytes(int count) => RandomNumberGenerator.GetBytes(count);
}

/// <summary>node-shaped HMAC: chainable Update feeding a final Digest.</summary>
public sealed class NativeHmac : global::System.IDisposable
{
    private readonly IncrementalHash inner;

    internal NativeHmac(byte[] key)
    {
        inner = IncrementalHash.CreateHMAC(HashAlgorithmName.SHA256, key);
    }

    /// <summary>Feeds utf8 text — returns this for chaining, exactly like node.</summary>
    public NativeHmac Update(string utf8)
    {
        inner.AppendData(Encoding.UTF8.GetBytes(utf8));
        return this;
    }

    /// <summary>Feeds raw bytes — returns this for chaining.</summary>
    public NativeHmac Update(byte[] data)
    {
        inner.AppendData(data);
        return this;
    }

    /// <summary>The 32 raw digest bytes — node digest() with no encoding.</summary>
    public byte[] Digest() => inner.GetHashAndReset();

    /// <summary>Releases the underlying hash state.</summary>
    public void Dispose() => inner.Dispose();
}

/// <summary>
/// node-shaped AES-256-GCM cipher. Streaming is emulated by accumulation —
/// see the file-header contract: Update returns empty, Final produces the
/// full ciphertext, GetAuthTag the 16-byte tag. Concatenation-exact.
/// </summary>
public sealed class NativeCipher
{
    private const int TagBytes = 16;
    private readonly byte[] key;
    private readonly byte[] iv;
    private readonly global::System.IO.MemoryStream plaintext = new();
    private byte[]? tag;
    private bool finalized;

    internal NativeCipher(byte[] key, byte[] iv)
    {
        this.key = key;
        this.iv = iv;
    }

    /// <summary>Feeds plaintext bytes — empty return (accumulation emulation).</summary>
    public byte[] Update(byte[] data)
    {
        plaintext.Write(data, 0, data.Length);
        return global::System.Array.Empty<byte>();
    }

    /// <summary>Feeds utf8 plaintext — empty return (accumulation emulation).</summary>
    public byte[] Update(string utf8) => Update(Encoding.UTF8.GetBytes(utf8));

    /// <summary>Encrypts everything fed so far — the full ciphertext.</summary>
    public byte[] Final()
    {
        if (finalized) throw new global::System.InvalidOperationException("cipher already finalized — the node shape forbids reuse");
        finalized = true;
        var data = plaintext.ToArray();
        var ciphertext = new byte[data.Length];
        tag = new byte[TagBytes];
        using var aes = new AesGcm(key, TagBytes);
        aes.Encrypt(iv, data, ciphertext, tag);
        return ciphertext;
    }

    /// <summary>The 16-byte GCM authentication tag — valid only after Final.</summary>
    public byte[] GetAuthTag()
    {
        if (tag is null) throw new global::System.InvalidOperationException("GetAuthTag before Final — the node shape forbids it");
        return tag;
    }
}

/// <summary>node-shaped AES-256-GCM decipher — authentication failure throws.</summary>
public sealed class NativeDecipher
{
    private const int TagBytes = 16;
    private readonly byte[] key;
    private readonly byte[] iv;
    private readonly global::System.IO.MemoryStream ciphertext = new();
    private byte[]? tag;
    private bool finalized;

    internal NativeDecipher(byte[] key, byte[] iv)
    {
        this.key = key;
        this.iv = iv;
    }

    /// <summary>Registers the expected authentication tag before decryption.</summary>
    public void SetAuthTag(byte[] authTag) => tag = authTag;

    /// <summary>Feeds ciphertext bytes — empty return (accumulation emulation).</summary>
    public byte[] Update(byte[] data)
    {
        ciphertext.Write(data, 0, data.Length);
        return global::System.Array.Empty<byte>();
    }

    /// <summary>
    /// Decrypts — a GCM authentication mismatch throws CryptographicException,
    /// exactly the failure domain the reference maps to its integrity error.
    /// </summary>
    public byte[] Final()
    {
        if (finalized) throw new global::System.InvalidOperationException("decipher already finalized — the node shape forbids reuse");
        if (tag is null) throw new global::System.InvalidOperationException("Final before SetAuthTag — the node shape forbids it");
        finalized = true;
        var data = ciphertext.ToArray();
        var plaintext = new byte[data.Length];
        using var aes = new AesGcm(key, TagBytes);
        aes.Decrypt(iv, data, tag, plaintext);
        return plaintext;
    }
}
