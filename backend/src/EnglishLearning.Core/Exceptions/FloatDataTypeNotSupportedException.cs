using EnglishLearning.Core.Exceptions;

namespace EnglishLearning.Core.Exceptions;

public class FloatDataTypeNotSupportedException : FopException
{
    public FloatDataTypeNotSupportedException(string message) : base(message) { }
}
