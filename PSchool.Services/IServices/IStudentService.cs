using PSchool.Application.Common;
using PSchool.Application.ViewModels.Parent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PSchool.Application.IServices
{
    public interface IStudentService
    {
        Task<GeneralResponse> Get();
        Task<GeneralResponse> GetById(int id);
        Task<GeneralResponse> Delete(int id);
        Task<GeneralResponse> Create(CreateStudentViewModel model);
        Task<GeneralResponse> Update(UpdateStudentViewModel model);
        Task<GeneralResponse> GetStudensByParentId(int parentId);
    }
}
