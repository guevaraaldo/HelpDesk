namespace HelpDesk.Application.Exceptions;

public class NotFoundException: Exception
{
    public NotFoundException() { }

    public NotFoundException(string message) : base(message) { }

    public NotFoundException(string name, object key)
        : base($"No se encontró '{name}' ({key}).") { }
}
