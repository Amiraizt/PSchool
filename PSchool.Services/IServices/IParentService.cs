using PSchool.Application.Common;
using PSchool.Application.ViewModels.Parent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PSchool.Services.IServices
{
    public interface IParentService
    {
        Task<GeneralResponse> Get();
        Task<GeneralResponse> GetById(int id);
        Task<GeneralResponse> Delete(int id);
        Task<GeneralResponse> Create(CreateParentViewModel model);
        Task<GeneralResponse> Update(UpdateParentViewModel model);
        Task<GeneralResponse> Lookup();
    }
}
