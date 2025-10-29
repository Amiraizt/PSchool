using AutoMapper;
using PSchool.Application.Common;
using PSchool.Application.ViewModels.Parent;
using PSchool.Core;
using PSchool.Services.IServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace PSchool.Application.Services
{
    public class ParentService : IParentService
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;
        public ParentService(ApplicationDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }
        public async Task<GeneralResponse> Create(CreateParentViewModel model)
        {
            try
            {
                var parent = _mapper.Map<Parent>(model);
                await _db.Parents.AddAsync(parent);
                await _db.SaveChangesAsync();
                return new GeneralResponse { Success = true, Message = MessageConsts.SavedSuccessfully, Data = null };

            }
            catch (Exception ex)
            {
                return new GeneralResponse { Success = false, Message = "Error", Data = null };
            }
        }

        public async Task<GeneralResponse> Update(UpdateParentViewModel model)
        {
            try
            {
                var parent =_db.Parents.FirstOrDefault(a=>a.Id == model.Id);
                if(parent == null)
                    return new GeneralResponse { Success = false, Message = MessageConsts.ParentNotFound, Data = null };

                var updatedParent = _mapper.Map(model, parent);
                 _db.Parents.Update(updatedParent);
                await _db.SaveChangesAsync();

                return new GeneralResponse { Success = true, Message = MessageConsts.SavedSuccessfully, Data = null };

            }
            catch (Exception ex)
            {
                return new GeneralResponse { Success = false, Message = "Error", Data = null };
            }
        }

        public async Task<GeneralResponse> Delete(int id)
        {
            try
            {
                var parent = _db.Parents.FirstOrDefault(a => a.Id == id);
                if (parent == null)
                    return new GeneralResponse { Success = false, Message = MessageConsts.ParentNotFound, Data = null };

                _db.Parents.Remove(parent);
                await _db.SaveChangesAsync();

                return new GeneralResponse { Success = true, Message = MessageConsts.DeletedSuccessfully, Data = null };

            }
            catch (Exception ex)
            {
                return new GeneralResponse { Success = false, Message = "Error", Data = null };
            }
        }

        public async Task<GeneralResponse> Get()
        {
            try
            {
                var parents = _mapper.Map<List<GetParentViewModel>>(_db.Parents.ToList());
                return new GeneralResponse { Success = true, Message = MessageConsts.RetrievedSuccessfully, Data = parents };

            }
            catch (Exception ex)
            {
                return new GeneralResponse { Success = false, Message = "Error", Data = null };
            }
        }
        public async Task<GeneralResponse> Lookup()
        {
            try
            {
                var parents =_db.Parents.Select(a=> new
                {
                    Id = a.Id,
                    FullName = a.FirstName + " " + a.LastName

                }).ToList();
                return new GeneralResponse { Success = true, Message = MessageConsts.RetrievedSuccessfully, Data = parents };

            }
            catch (Exception ex)
            {
                return new GeneralResponse { Success = false, Message = "Error", Data = null };
            }
        }
        public async Task<GeneralResponse> GetById(int id)
        {
            try
            {
                var result = _db.Parents.FirstOrDefault(a => a.Id == id);
                if (result == null)
                    return new GeneralResponse { Success = false, Message = MessageConsts.ParentNotFound, Data = null };

                var parent = _mapper.Map<GetParentViewModel>(result);
                return new GeneralResponse { Success = true, Message = MessageConsts.RetrievedSuccessfully, Data = parent };

            }
            catch (Exception ex)
            {
                return new GeneralResponse { Success = false, Message = "Error", Data = null };
            }
        }

    }
}
