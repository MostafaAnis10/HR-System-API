using HR_System.BLL.DTOs.Department.Request;
using HR_System.BLL.DTOs.Department.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace HR_System.BLL.Service.Implementation
{
    public class DepartmentService:IDepartmentService  
    {
        private readonly IDepartmentRepo departmentRepo;
        private readonly IMapper mapper;

        public DepartmentService(IDepartmentRepo departmentRepo ,IMapper mapper )
        {
            this.departmentRepo = departmentRepo;
            this.mapper = mapper;
        }

        public Response<DepartmentResponseDto> CreateDepartment(CreateDepartmentRequestDto model)
        {
            try
            {
                var depatement = new Department(model.Name, "Mostafa Anis");
                var result = departmentRepo.Add(depatement);
                if (result)
                {
                       var responseData = mapper.Map<DepartmentResponseDto>(depatement);

                    return new Response<DepartmentResponseDto>(responseData, null, false);
                }

                return new Response<DepartmentResponseDto>(null, "There was a problem saving data in CreateDepartement", true);
            }
            catch (Exception ex)
            {
                return new Response<DepartmentResponseDto>(null, ex.Message, true);

            }
        }

        public Response<DepartmentResponseDto> EditDepartment(UpdateDepartmentRequestDto model)
        {
            try
            {
                var oldDepartement = departmentRepo.GetById(model.Id);
                if (oldDepartement == null)
                      return new Response<DepartmentResponseDto>(null, "Departement Not Found", true);


                oldDepartement.Update(model.Name, "Mostafa Anis");

                var result = departmentRepo.Edit(oldDepartement);
                if (result)
                {
                    var responseData = mapper.Map<DepartmentResponseDto>(oldDepartement);
                    return new Response<DepartmentResponseDto>(responseData, null, false);
                }


                return new Response<DepartmentResponseDto>(null, "Failed To Update Departement", true);

            }
            catch (Exception ex)
            {
                return new Response<DepartmentResponseDto>(null, ex.Message, true);

            }
        }

        public Response<List<DepartmentListResponseDto>> GetAllDepartments()
        {
            try
            {
                var result = departmentRepo.GetAll(e => e.IsDeleted == false);
                var mapp = mapper.Map<List<DepartmentListResponseDto>>(result);
                return new Response<List<DepartmentListResponseDto>>(mapp, null, false);
            }
            catch (Exception ex)
            {
                return new Response<List<DepartmentListResponseDto>>(null, ex.Message, true);

            }
        }

        public Response<DepartmentResponseDto> GetDepartmentById(int id)
        {
            try
            {
                var result = departmentRepo.GetById(id);
                if (result != null)
                {
                   var mapp = mapper.Map<DepartmentResponseDto>(result);
                    return new Response<DepartmentResponseDto>(mapp, null, false);
                }

                return new Response<DepartmentResponseDto>(null, "Department Not Found", true);


            }
            catch (Exception ex)
            {
                return new Response<DepartmentResponseDto>(null, ex.Message, true);

            }
        }

        public Response<bool> ToggleStatus(int id)
        {
            try
            {
                var result = departmentRepo.ToggaleStatus(id);
                if (result)
                    return new Response<bool>(true, null, false);

                return new Response<bool>(false, "Failed to delete employee", true);
            }
            catch (Exception ex)
            {
                return new Response<bool>(false, ex.Message, true);
            }
        }
    }
}
