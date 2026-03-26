namespace OnionArch.Domain.Exceptions;

public class NotFoundException : Exception
{
    public NotFoundException(string name, object key)
        : base($"\"{name}\" ({key}) bulunamadı.")
    {
    }
}
