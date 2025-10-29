using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PSchool.Application.Common;
using PSchool.Application.IServices;
using PSchool.Application.ViewModels.Parent;
using PSchool.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PSchool.Application.Services
{
    public class StudentService: IStudentService
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;
        public StudentService(ApplicationDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }
        public async Task<GeneralResponse> Create(CreateStudentViewModel model)
        {
            try
            {
                var parent = _db.Parents.FirstOrDefault(a => a.Id == model.ParentId);
                if (parent == null)
                    return new GeneralResponse { Success = false, Message = MessageConsts.ParentNotFound, Data = null };

                var student = _mapper.Map<Student>(model);

                await _db.Students.AddAsync(student);
                await _db.SaveChangesAsync();
                return new GeneralResponse { Success = true, Message = MessageConsts.SavedSuccessfully, Data = null };

            }
            catch (Exception ex)
            {
                return new GeneralResponse { Success = false, Message = "Error", Data = null };
            }
        }

        public async Task<GeneralResponse> Update(UpdateStudentViewModel model)
        {
            try
            {
                var student = _db.Students.FirstOrDefault(a => a.Id == model.Id);
                if (student == null)
                    return new GeneralResponse { Success = false, Message = MessageConsts.StudentNotFound, Data = null };

                var updatedStudent = _mapper.Map(model, student);
                _db.Students.Update(updatedStudent);
                await _db.SaveChangesAsync();

                return new GeneralResponse { Success = true, Message = MessageConsts.UpdatedSuccessfully, Data = null };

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
                var student = _db.Students.FirstOrDefault(a => a.Id == id);
                if (student == null)
                    return new GeneralResponse { Success = false, Message = MessageConsts.ParentNotFound, Data = null };

                _db.Students.Remove(student);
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
                var students = _mapper.Map<List<GetStudentViewModel>>(_db.Students.Include(a=>a.Parent).ToList());
                return new GeneralResponse { Success = true, Message = MessageConsts.RetrievedSuccessfully, Data = students };
            }
            catch (Exception ex)
            {
                return new GeneralResponse { Success = false, Message = "Error", Data = null };
            }
        }
        public async Task<GeneralResponse> GetStudensByParentId(int parentId)
        {
            try
            {
                var students = _mapper.Map<List<GetStudentViewModel>>(_db.Students.Include(a => a.Parent).Where(a=>a.ParentId == parentId).ToList());
                return new GeneralResponse { Success = true, Message = MessageConsts.RetrievedSuccessfully, Data = students };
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
                var result = _db.Students.Include(a=>a.Parent).FirstOrDefault(a => a.Id == id);
                if (result == null)
                    return new GeneralResponse { Success = false, Message = MessageConsts.ParentNotFound, Data = null };

                var student = _mapper.Map<GetStudentViewModel>(result);
                return new GeneralResponse { Success = true, Message = MessageConsts.RetrievedSuccessfully, Data = student };

            }
            catch (Exception ex)
            {
                return new GeneralResponse { Success = false, Message = "Error", Data = null };
            }
        }
    }
}
