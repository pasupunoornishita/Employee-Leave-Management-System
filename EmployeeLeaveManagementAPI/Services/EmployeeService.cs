using AutoMapper;
using EmployeeLeaveManagementAPI.DTOs;
using EmployeeLeaveManagementAPI.Interfaces.Repositories;
using EmployeeLeaveManagementAPI.Interfaces.Services;
using EmployeeLeaveManagementAPI.Models;

namespace EmployeeLeaveManagementAPI.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IMapper _mapper;

        public EmployeeService(IEmployeeRepository employeeRepository, IMapper mapper)
        {
            _employeeRepository = employeeRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<EmployeeDto>>GetAllEmployeesAsync()
        {
            var employees =
                await _employeeRepository.GetAllAsync();

            return _mapper.Map<IEnumerable<EmployeeDto>>(employees);
        }

        public async Task<EmployeeDto?>GetEmployeeByIdAsync(int id)
        {
            var employee =
                await _employeeRepository.GetByIdAsync(id);

            if (employee == null)
                return null;

            return _mapper.Map<EmployeeDto>(employee);
        }

        public async Task<EmployeeDto>AddEmployeeAsync(EmployeeDto dto)
        {
            var employee =
                _mapper.Map<Employee>(dto);

            var result =
                await _employeeRepository.AddAsync(employee);

            return _mapper.Map<EmployeeDto>(result);
        }

        public async Task<EmployeeDto?>UpdateEmployeeAsync(EmployeeDto dto)
        {
            var employee =
                _mapper.Map<Employee>(dto);

            var result =
                await _employeeRepository.UpdateAsync(employee);

            if (result == null)
                return null;

            return _mapper.Map<EmployeeDto>(result);
        }

        public async Task<bool> DeleteEmployeeAsync(int id)
        {
            return await _employeeRepository.DeleteAsync(id);
        }
    }
}