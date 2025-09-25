using Microsoft.AspNetCore.DataProtection;

namespace IlanUygulamasi.API.Services;

public class EncryptionService
{
    private readonly IDataProtector _protector;

    public EncryptionService(IDataProtectionProvider provider)
    {
        _protector = provider.CreateProtector("IlanUygulamasi.Protector");
    }

    public string Protect(string plainText)
    {
        return _protector.Protect(plainText);
    }

    public string Unprotect(string cipherText)
    {
        return _protector.Unprotect(cipherText);
    }
}
