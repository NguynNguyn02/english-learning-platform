using EnglishLearning.Core.Exceptions;

namespace EnglishLearning.Core.Exceptions;

public class DoubleDataTypeNotSupportedException : FopException
{
    public DoubleDataTypeNotSupportedException(string message) : base(message) { }
}
