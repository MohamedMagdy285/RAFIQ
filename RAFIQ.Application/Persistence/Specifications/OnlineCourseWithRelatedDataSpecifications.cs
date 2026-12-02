using RAFIQ.Domain.Entities.CourseModule;
using RAFIQ.Domain.Entities.CourseModule.Online;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Application.Persistence.Specifications
{
    public class OnlineCourseWithRelatedDataSpecifications : BaseSpecification<OnlineCourse>
    {
        //public OnlineCourseWithRelatedDataSpecifications()
        //{
        //    AddInclude(course => course.Sections.Select(section => section.Lessons));
        //}
        //public OnlineCourseWithRelatedDataSpecifications(int id):base(course => course.Id == id)
        //{
        //    AddInclude(course => course.Sections.Select(section => section.Lessons));
        //}
        public OnlineCourseWithRelatedDataSpecifications()
        {
            AddInclude("Sections.Lessons");
        }

        public OnlineCourseWithRelatedDataSpecifications(int id):base(course => course.Id == id)
        {
            AddInclude("Sections.Lessons");
        }
    }
}
