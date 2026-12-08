using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EnglishLearning.Core.Filter;
using EnglishLearning.Core.Order;
using EnglishLearning.Core.Page;

namespace EnglishLearning.Core.Queries;

public interface IFopRequest : IFilterRequest, IOrderRequest, IPageRequest
{

}
