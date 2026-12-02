namespace Vnc.Common.BinaryConverter;

internal static class MessageTypeId
{
    public static int FromName(string value)
    {
        return value.GetHashCode();
    }
}
