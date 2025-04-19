namespace club_backend.Utilities;

using BCrypt.Net;

public static class HashUtility
{
    public static string GenerateHash(string originalString)
    {
        return BCrypt.HashPassword(originalString);
    }


    public static bool VerifyHash(string originalString, string hashedString)
    {
        return BCrypt.Verify(originalString, hashedString);
    }
}