using System.Text;

namespace club_backend.Utilities;

public static class HashUtility
{
    private static string _key = "dkjnclhbqoehrbkjbld10h3ryuflkacn";
    private static StringBuilder _output = new();


    public static string GenerateHash(string originalString)
    {
        return EncryptDecrypt(originalString);
    }


    public static bool VerifyHash(string originalString, string hashedString)
    {
        return EncryptDecrypt(originalString) == hashedString;
    }


    public static string Unhash(string hashedString)
    {
        return EncryptDecrypt(hashedString);
    }


    private static string EncryptDecrypt(string input)
    {
        _output.Clear();
        for (int i = 0; i < input.Length; i++)
        {
            _output.Append((char)(input[i] ^ _key[i % _key.Length]));
        }

        return _output.ToString();
    }
}