using Microsoft.Extensions.Caching.Memory;

namespace club_backend.Services
{
    public class VerificationCodeService(IMemoryCache memoryCache)
    {
        public void StoreCode(string email, string code)
        {
            memoryCache.Set(email, code, TimeSpan.FromMinutes(10));
        }


        public bool IsValidCode(string email, string code)
        {
            var storedCode = memoryCache.Get<string>(email);
            return storedCode != null && storedCode == code;
        }


        public void RemoveCode(string email)
        {
            memoryCache.Remove(email);
        }
    }
}