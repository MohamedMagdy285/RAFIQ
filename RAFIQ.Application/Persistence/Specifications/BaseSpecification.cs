using RAFIQ.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Persistence.Specifications
{
    public class BaseSpecification<T> : ISpecification<T> where T : BaseEntity
    {
        public Expression<Func<T, bool>> Criteria { get; private set; }

        private readonly List<Expression<Func<T, object>>> includes = new List<Expression<Func<T, object>>>();
        //private readonly List<Expression<Func<T, object>>> includes = new();
        public IReadOnlyList<Expression<Func<T, object>>> Includes => includes;
        public List<string> IncludesString { get; } = new List<string>();
        public Expression<Func<T, object>> OrderBy { get; set; }
        public Expression<Func<T, object>> OrderByDecsending { get; set; }
        public int Skip { get; set; }
        public int Take { get; set; }
        public bool IsPaginationEnabled { get; set; }

        public BaseSpecification()
        {
            
        }

        public BaseSpecification(Expression<Func<T, bool>> criteria)
        {
            Criteria = criteria;
        }

        public void AddInclude(Expression<Func<T, object>> includeExpression)
        {
            includes.Add(includeExpression);
        }

        public void AddInclude(string includeExpressionString)
        {
            IncludesString.Add(includeExpressionString);
        }

        public void AddOrderBy(Expression<Func<T, object>> orderByExpression)
        {
            OrderBy = orderByExpression;
        }
        public void AddOrderByDecsending(Expression<Func<T, object>> orderByDecsendingExpression)
        {
            OrderByDecsending = orderByDecsendingExpression;
        }
        public void ApplyPagination(int skip, int take)
        {
            IsPaginationEnabled = true;
            Skip = skip;
            Take = take;
        }
    }
}
