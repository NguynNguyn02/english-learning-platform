using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnglishLearning.Core.Page;

public interface IIsDelete
{
    bool? Deleted { get; set; }
}
