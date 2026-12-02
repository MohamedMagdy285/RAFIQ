using Microsoft.EntityFrameworkCore;
using RAFIQ.Application.Persistence;
using RAFIQ.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Infrastructure.Persistence
{
    internal class SpecificationEvaluator<T> where T : BaseEntity
    {
        public static IQueryable<T> GetQuery(IQueryable<T> inputQuery, ISpecification<T> spec)
        {
            var query = inputQuery;

            if (spec.Criteria is not null)
                query = query.Where(spec.Criteria);

            //if (spec.OrderBy is not null)
            //    query = query.OrderBy(spec.OrderBy);

            //if (spec.OrderByDescending is not null)
            //    query = query.OrderByDescending(spec.OrderByDescending);

            //if (spec.IsPaginationEnabled)
            //    query = query.Skip(spec.Skip).Take(spec.Take);
            // Query For Sorting
            if (spec.OrderBy != null)
                query = query.OrderBy(spec.OrderBy);

            // Query for Pagination
            if (spec.IsPaginationEnabled)
                query = query.Skip(spec.Skip).Take(spec.Take);

            if (spec.OrderByDecsending != null)
                query = query.OrderByDescending(spec.OrderByDecsending);

            if (spec.IsPaginationEnabled)
                  query = query.Skip(spec.Skip).Take(spec.Take);

            query = spec.Includes.Aggregate(query, (currentquery, includeExpresstion) => currentquery.Include(includeExpresstion));

            // String Includes
            query = spec.IncludesString.Aggregate(query, (currentQuery, includeString) => currentQuery.Include(includeString));

            return query;
        }
    }
}
