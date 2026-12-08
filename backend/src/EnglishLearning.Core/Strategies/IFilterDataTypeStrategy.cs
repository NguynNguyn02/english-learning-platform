using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EnglishLearning.Core.Filter;

namespace EnglishLearning.Core.Strategies;

public interface IFilterDataTypeStrategy
{
    string ConvertFilterToText(IFilter filter);
}
