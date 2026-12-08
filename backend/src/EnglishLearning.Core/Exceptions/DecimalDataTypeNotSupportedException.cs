using EnglishLearning.Core.Exceptions;

namespace EnglishLearning.Core.Exceptions;

public class DecimalDataTypeNotSupportedException : FopException
{
    public DecimalDataTypeNotSupportedException(string message) : base(message) { }
}
