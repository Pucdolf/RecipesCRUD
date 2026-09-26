namespace Cookbook.Core.Domain.Exceptions;

public class InvalidRecipeIdException : ArgumentException
{
    public InvalidRecipeIdException()
    {
    }

    public InvalidRecipeIdException(string message) : base(message)
    {
    }

    public InvalidRecipeIdException(string message, Exception innerException) : base(message, innerException)
    {
    }
}