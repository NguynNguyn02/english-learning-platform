using EnglishLearning.Core.Exceptions;

namespace EnglishLearning.Core.Exceptions;

public class IntDataTypeNotSupportedException : FopException
{
    public IntDataTypeNotSupportedException(string message) : base(message) { }
}
