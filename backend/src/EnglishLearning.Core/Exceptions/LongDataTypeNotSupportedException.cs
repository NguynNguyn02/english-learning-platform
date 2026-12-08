namespace EnglishLearning.Core.Exceptions;

public class LongDataTypeNotSupportedException : FopException
{
    public LongDataTypeNotSupportedException(string message) : base(message) { }
}
