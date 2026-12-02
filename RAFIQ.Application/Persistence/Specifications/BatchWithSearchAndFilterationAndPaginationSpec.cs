using RAFIQ.Domain.Entities.CourseModule.Offline;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Persistence.Specifications
{
    public class BatchWithSearchAndFilterationAndPaginationSpec
     : BaseSpecification<Batch>
    {
        public BatchWithSearchAndFilterationAndPaginationSpec(
            BatchSpecParams specParams)
            : base(b =>
                (string.IsNullOrEmpty(specParams.Search) ||
                 b.CourseTitle.Contains(specParams.Search) ||
                 b.Description.Contains(specParams.Search))
                &&
                (!specParams.CourseCategoryId.HasValue ||
                 b.CourseCategoryId == specParams.CourseCategoryId.Value)
            )
        {
            // Sorting
            switch (specParams.Sort?.ToLower())
            {
                case "priceasc":
                    AddOrderBy(b => b.Price);
                    break;

                case "pricedesc":
                    AddOrderByDecsending(b => b.Price);
                    break;

                case "startdateasc":
                    AddOrderBy(b => b.StartDate);
                    break;

                case "startdatedesc":
                    AddOrderByDecsending(b => b.StartDate);
                    break;

                case "titleasc":
                    AddOrderBy(b => b.CourseTitle);
                    break;

                case "titledesc":
                    AddOrderByDecsending(b => b.CourseTitle);
                    break;

                default:
                    AddOrderBy(b => b.StartDate);
                    break;
            }

            // Pagination
            ApplyPagination(
                (specParams.PageIndex - 1) * specParams.PageSize,
                specParams.PageSize
            );
        }
    }
}
