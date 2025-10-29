using AutoMapper;
using PSchool.Application.ViewModels.Parent;
using PSchool.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PSchool.Application.Common
{
    public class CustomMapping : Profile
    {
        public CustomMapping()
        {
            CreateMap<CreateParentViewModel, Parent>().ReverseMap();
            CreateMap<UpdateParentViewModel, Parent>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ReverseMap();
            CreateMap<Parent, GetParentViewModel>().ReverseMap();
            CreateMap<CreateStudentViewModel, Student>() .ReverseMap();
            CreateMap<Student, GetStudentViewModel>()
            .ForMember(a => a.ParentName, c=>c.MapFrom(a=>a.Parent.FirstName + a.Parent.LastName))
                .ReverseMap();
            CreateMap<UpdateStudentViewModel, Student>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ReverseMap();
        }
    }
}
