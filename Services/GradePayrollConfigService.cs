using Demo.DTOs;
using Demo.Enums;
using Demo.Models;
using Demo.Repositories;

namespace Demo.Services
{
    public class GradePayrollConfigService
    {
        private readonly IRepository<GradePayrollConfig> _repo;
        private readonly IRepository<PayrollResult> _payrollResultRepo;

        public GradePayrollConfigService(
            IRepository<GradePayrollConfig> repo,
            IRepository<PayrollResult> payrollResultRepo)
        {
            _repo = repo;
            _payrollResultRepo = payrollResultRepo;
        }

        // GET ALL
        public async Task<List<GradePayrollConfigDto>> GetAll()
        {
            var configs = await _repo.GetAllAsync();
            return configs.Select(x => new GradePayrollConfigDto
            {
                Id = x.Id,
                GradeId = x.GradeId,
                PayrollHeadId = x.PayrollHeadId,
                ValueType = (int)x.ValueType,
                Value = x.Value,
                IsActive = x.IsActive
            }).ToList();
        }

        // CREATE
        public async Task Create(GradePayrollConfigCreateDto dto)
        {
            var config = new GradePayrollConfig
            {
                GradeId = dto.GradeId,
                PayrollHeadId = dto.PayrollHeadId,
                ValueType = (PayrollValueType)dto.ValueType,
                Value = dto.Value,
                IsActive = dto.IsActive
            };

            await _repo.AddAsync(config);
            await _repo.SaveAsync();
        }

        // UPDATE (🔒 LOCKED AFTER PAYROLL)
        public async Task Update(long id, GradePayrollConfigCreateDto dto)
        {
            // 🔒 Payroll lock
            var payrollExists = (await _payrollResultRepo.GetAllAsync()).Any();
            if (payrollExists)
                throw new Exception("Payroll already processed. Grade payroll config update is locked.");

            var config = await _repo.GetByIdAsync(id);
            if (config == null)
                throw new Exception("Grade payroll config not found");

            config.ValueType = (PayrollValueType)dto.ValueType;
            config.Value = dto.Value;
            config.IsActive = dto.IsActive;

            _repo.Update(config);
            await _repo.SaveAsync();
        }

        // DELETE (🔒 LOCKED AFTER PAYROLL)
        public async Task Delete(long id)
        {
            var payrollExists = (await _payrollResultRepo.GetAllAsync()).Any();
            if (payrollExists)
                throw new Exception("Payroll already processed. Grade payroll config delete is locked.");

            var config = await _repo.GetByIdAsync(id);
            if (config == null)
                throw new Exception("Grade payroll config not found");

            _repo.Delete(config);
            await _repo.SaveAsync();
        }
    }
}

