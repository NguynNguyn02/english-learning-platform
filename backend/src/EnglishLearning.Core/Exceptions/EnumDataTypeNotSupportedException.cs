using EnglishLearning.Core.Exceptions;

namespace EnglishLearning.Core.Exceptions;

public class EnumDataTypeNotSupportedException : FopException
{
    public EnumDataTypeNotSupportedException(string message) : base(message) { }
}
