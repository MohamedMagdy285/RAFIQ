using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Persistence
{
    public interface ISpecification<T>
    {
        Expression<Func<T, bool>> Criteria { get; }
        IReadOnlyList<Expression<Func<T, object>>> Includes { get; }
        List<string> IncludesString { get; }

        // Property to Sort OrderBy
        public Expression<Func<T, object>> OrderBy { get; set; }

        // Property to Sort OrderByDecsending
        public Expression<Func<T, object>> OrderByDecsending { get; set; }

        public int Skip { get; set; }
        public int Take { get; set; }
        public bool IsPaginationEnabled { get; set; }
    }
}
