
using HR_System.BLL.DTOs.Employee.Request;
using HR_System.BLL.DTOs.Employee.Response;

namespace HR_System.BLL.Service.Implementation
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepo employeeRepo;
        private readonly IMapper mapper;

        public EmployeeService(IEmployeeRepo employeeRepo, IMapper mapper)
        {
            this.employeeRepo = employeeRepo;
            this.mapper = mapper;
        }

        public Response<CreateEmployeeRequestDto> Create(CreateEmployeeRequestDto model)
        {
            try
            {
                var emp = new Employee(model.Name, model.Salary, model.DepartmentId, model.File, "Mostafa", model.Email);
                var result = employeeRepo.Add(emp);
                if (result)
                    return new Response<CreateEmployeeRequestDto>(model, null, false);

                return new Response<CreateEmployeeRequestDto>(model, "There was a problem saving data", true);

            }
            catch (Exception ex)
            {
                return new Response<CreateEmployeeRequestDto>(model, ex.Message, true);
            }
        }

        public Response<List<EmployeeListResponseDto>> GetAllActive()
        {
            try
            {
                var employees = employeeRepo.GetAll(e=>!e.IsDeleted);
                var result = mapper.Map<List<EmployeeListResponseDto>>(employees);

                return new Response<List<EmployeeListResponseDto>>(result, null, false);
            }
            catch(Exception ex)
            {
                return new Response<List<EmployeeListResponseDto>>(null, ex.Message, true);
            }
        }

        public Response<EmployeeResponseDto> GetById(int id)
        {
            try
            {
                var employee = employeeRepo.GetById(id);
                if (employee == null)
                    return new Response<EmployeeResponseDto>(null, "Employee Not Found", true);

                var result = mapper.Map<EmployeeResponseDto>(employee);
                return new Response<EmployeeResponseDto>(result, null, false);
            }
            catch (Exception ex)
            {
                return new Response<EmployeeResponseDto>(null, ex.Message, true);
            }
        }

        public Response<bool> ToggleStatus(int id)
        {
            try
            {

                var result = employeeRepo.ToggaleStatus(id);
                if (result)
                    return new Response<bool>(true, null, false);

                return new Response<bool>(false, "Failed to delete employee", true);
            }
            catch (Exception ex)
            {
                return new Response<bool>(false, ex.Message, true);
            }
        }

        public Response<UpdateEmployeeRequestDto> Update(UpdateEmployeeRequestDto model)
        {
            try
            {   // 1. هات الموظف الموجود فعلياً من قاعدة البيانات (Tracked Entity)
                var oldEmployee = employeeRepo.GetById(model.Id);
                if (oldEmployee == null)
                    return new Response<UpdateEmployeeRequestDto>(model, "Employee Not Found", true);

                // 2. تحديث البيانات باستخدام ميثود الـ Update الموجودة في الـ Entity
                // هذا يضمن أن الـ Entity State أصبحت Modified
                oldEmployee.Update(model.Name, model.Salary, model.DepartmentId, "Mostafa", model.Email);

                // 3. تحديث حقل الملف يدوياً لضمان عدم ضياعه أثناء الـ Mapping
                if (!string.IsNullOrEmpty(model.File))
                {
                    oldEmployee.SetFile(model.File);
                }

                // 4. حفظ التغييرات
                var result = employeeRepo.Edit(oldEmployee);

                if (result)
                    return new Response<UpdateEmployeeRequestDto>(model, null, false);

                return new Response<UpdateEmployeeRequestDto>(model, "Failed To Update Employee", true);
            }

            catch (Exception ex)
            {
                return new Response<UpdateEmployeeRequestDto>(model, ex.Message, true);
            }
        }
    }
}    

