namespace club_backend.Utilities;

public class VerificationCodeUtility
{
    public static string GenerateVerificationCode(int length = 6)
    {
        int lowerLimit = (int)Math.Pow(10, length - 1);
        int upperLimit = (int)Math.Pow(10, length) - 1;

        return new Random().Next(lowerLimit, upperLimit).ToString();
    }
}