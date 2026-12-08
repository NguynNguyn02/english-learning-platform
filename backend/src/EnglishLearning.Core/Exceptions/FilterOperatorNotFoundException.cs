using EnglishLearning.Core.Exceptions;

namespace EnglishLearning.Core.Exceptions;

public class FilterOperatorNotFoundException : FopException
{
    public FilterOperatorNotFoundException(string message) : base(message)
    {
    }
}
