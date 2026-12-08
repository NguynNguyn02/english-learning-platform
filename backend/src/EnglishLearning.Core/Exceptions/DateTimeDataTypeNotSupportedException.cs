using EnglishLearning.Core.Exceptions;

namespace EnglishLearning.Core.Exceptions;

public class DateTimeDataTypeNotSupportedException : FopException
{
    public DateTimeDataTypeNotSupportedException(string message) : base(message) { }

}
