using AutoMapper;
using ERP.Application.DTOs.Common;
using ERP.Application.DTOs.Installments;
using ERP.Application.Interfaces.Services;
using ERP.Domain.Entities.Installments;
using ERP.Domain.Enums;
using ERP.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infrastructure.Services;

public class InstallmentService : IInstallmentService
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;
    private readonly IExcelService _excel;

    public InstallmentService(AppDbContext db, IMapper mapper, IExcelService excel)
    {
        _db = db;
        _mapper = mapper;
        _excel = excel;
    }

    public async Task<PagedResult<ClientDto>> GetClientsAsync(PagedRequest request)
    {
        var query = _db.Clients
            .Include(c => c.Apartments)
            .Where(c => !c.IsDeleted);

        if (!string.IsNullOrEmpty(request.SearchTerm))
        {
            var t = request.SearchTerm.ToLower();
            query = query.Where(c => c.FullName.ToLower().Contains(t) || c.Phone!.Contains(t) || c.NationalId!.Contains(t));
        }

        var total = await query.CountAsync();
        var items = await query.Skip((request.PageNumber - 1) * request.PageSize).Take(request.PageSize).ToListAsync();

        var dtos = items.Select(c =>
        {
            var dto = _mapper.Map<ClientDto>(c);
            // Calculate totals
            return dto;
        }).ToList();

        return new PagedResult<ClientDto>(dtos, total, request.PageNumber, request.PageSize,
            (int)Math.Ceiling(total / (double)request.PageSize));
    }

    public async Task<ClientDto?> GetClientByIdAsync(int id)
    {
        var client = await _db.Clients.Include(c => c.Apartments)
            .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);
        return client == null ? null : _mapper.Map<ClientDto>(client);
    }

    public async Task<ClientDto> CreateClientAsync(CreateClientDto dto)
    {
        var client = _mapper.Map<Client>(dto);
        _db.Clients.Add(client);
        await _db.SaveChangesAsync();
        return _mapper.Map<ClientDto>(client);
    }

    public async Task<ClientDto> UpdateClientAsync(int id, UpdateClientDto dto)
    {
        var client = await _db.Clients.FindAsync(id) ?? throw new KeyNotFoundException("Client not found.");
        _mapper.Map(dto, client);
        client.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return (await GetClientByIdAsync(id))!;
    }

    public async Task DeleteClientAsync(int id)
    {
        var client = await _db.Clients.FindAsync(id) ?? throw new KeyNotFoundException("Client not found.");
        client.IsDeleted = true;
        await _db.SaveChangesAsync();
    }

    public async Task<PagedResult<ApartmentDto>> GetApartmentsAsync(PagedRequest request)
    {
        var query = _db.Apartments.Include(a => a.Client).Where(a => !a.IsDeleted);

        if (!string.IsNullOrEmpty(request.SearchTerm))
        {
            var t = request.SearchTerm.ToLower();
            query = query.Where(a => a.UnitNumber.ToLower().Contains(t) || a.Building!.ToLower().Contains(t));
        }

        var total = await query.CountAsync();
        var items = await query.Skip((request.PageNumber - 1) * request.PageSize).Take(request.PageSize).ToListAsync();

        var dtos = new List<ApartmentDto>();
        foreach (var apt in items)
        {
            var plan = await _db.InstallmentPlans
                .Include(p => p.Installments).ThenInclude(i => i.Payments)
                .FirstOrDefaultAsync(p => p.ApartmentId == apt.Id && !p.IsDeleted);

            decimal totalPaid = plan?.Installments.SelectMany(i => i.Payments).Sum(p => p.Amount) ?? 0;
            decimal totalRemaining = (plan?.TotalAmount ?? apt.TotalPrice) - totalPaid;

            var dto = _mapper.Map<ApartmentDto>(apt);
            dto.TotalPaid = totalPaid;
            dto.TotalRemaining = totalRemaining;
            dtos.Add(dto);
        }

        return new PagedResult<ApartmentDto>(dtos, total, request.PageNumber, request.PageSize,
            (int)Math.Ceiling(total / (double)request.PageSize));
    }

    public async Task<ApartmentDto?> GetApartmentByIdAsync(int id)
    {
        var apt = await _db.Apartments.Include(a => a.Client)
            .FirstOrDefaultAsync(a => a.Id == id && !a.IsDeleted);
        if (apt == null) return null;

        var plan = await _db.InstallmentPlans
            .Include(p => p.Installments).ThenInclude(i => i.Payments)
            .FirstOrDefaultAsync(p => p.ApartmentId == id);

        decimal totalPaid = plan?.Installments.SelectMany(i => i.Payments).Sum(p => p.Amount) ?? 0;
        decimal totalRemaining = (plan?.TotalAmount ?? apt.TotalPrice) - totalPaid;

        var result = _mapper.Map<ApartmentDto>(apt);
        result.TotalPaid = totalPaid;
        result.TotalRemaining = totalRemaining;
        return result;
    }

    public async Task<ApartmentDto> CreateApartmentAsync(CreateApartmentDto dto)
    {
        var apt = _mapper.Map<Apartment>(dto);
        _db.Apartments.Add(apt);
        await _db.SaveChangesAsync();
        return (await GetApartmentByIdAsync(apt.Id))!;
    }

    public async Task<ApartmentDto> UpdateApartmentAsync(int id, UpdateApartmentDto dto)
    {
        var apt = await _db.Apartments.FindAsync(id) ?? throw new KeyNotFoundException("Apartment not found.");
        _mapper.Map(dto, apt);
        apt.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return (await GetApartmentByIdAsync(id))!;
    }

    public async Task AssignApartmentToClientAsync(int apartmentId, int clientId)
    {
        var apt = await _db.Apartments.FindAsync(apartmentId) ?? throw new KeyNotFoundException("Apartment not found.");
        var client = await _db.Clients.FindAsync(clientId) ?? throw new KeyNotFoundException("Client not found.");
        apt.ClientId = clientId;
        apt.Status = ApartmentStatus.Sold;
        await _db.SaveChangesAsync();
    }

    public async Task<InstallmentPlanDto?> GetInstallmentPlanAsync(int id)
    {
        var plan = await _db.InstallmentPlans
            .Include(p => p.Apartment).ThenInclude(a => a.Client)
            .Include(p => p.Installments)
            .FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted);
        return plan == null ? null : _mapper.Map<InstallmentPlanDto>(plan);
    }

    public async Task<InstallmentPlanDto?> GetApartmentInstallmentPlanAsync(int apartmentId)
    {
        var plan = await _db.InstallmentPlans
            .Include(p => p.Apartment).ThenInclude(a => a.Client)
            .Include(p => p.Installments)
            .FirstOrDefaultAsync(p => p.ApartmentId == apartmentId && !p.IsDeleted);
        return plan == null ? null : _mapper.Map<InstallmentPlanDto>(plan);
    }

    public async Task<InstallmentPlanDto> CreateInstallmentPlanAsync(CreateInstallmentPlanDto dto)
    {
        if (await _db.InstallmentPlans.AnyAsync(p => p.ApartmentId == dto.ApartmentId && !p.IsDeleted))
            throw new ArgumentException("Apartment already has an installment plan.");

        var installmentAmount = (dto.TotalAmount - dto.DownPayment) / dto.NumberOfInstallments;
        var plan = new InstallmentPlan
        {
            ApartmentId = dto.ApartmentId,
            TotalAmount = dto.TotalAmount,
            DownPayment = dto.DownPayment,
            RemainingAmount = dto.TotalAmount - dto.DownPayment,
            NumberOfInstallments = dto.NumberOfInstallments,
            InstallmentAmount = installmentAmount,
            StartDate = dto.StartDate,
            IntervalDays = dto.IntervalDays
        };

        plan.Installments = Enumerable.Range(1, dto.NumberOfInstallments).Select(i => new Installment
        {
            InstallmentNumber = i,
            Amount = installmentAmount,
            PaidAmount = 0,
            DueDate = dto.StartDate.AddDays(dto.IntervalDays * (i - 1)),
            Status = InstallmentStatus.Pending
        }).ToList();

        _db.InstallmentPlans.Add(plan);

        var apt = await _db.Apartments.FindAsync(dto.ApartmentId);
        if (apt != null) apt.Status = ApartmentStatus.Sold;

        await _db.SaveChangesAsync();
        return (await GetInstallmentPlanAsync(plan.Id))!;
    }

    public async Task<List<InstallmentDto>> GetInstallmentsAsync(int planId)
    {
        var installments = await _db.Installments
            .Where(i => i.InstallmentPlanId == planId && !i.IsDeleted)
            .OrderBy(i => i.InstallmentNumber)
            .ToListAsync();
        return _mapper.Map<List<InstallmentDto>>(installments);
    }

    public async Task<List<UpcomingInstallmentDto>> GetUpcomingInstallmentsAsync(int days = 30)
    {
        var cutoff = DateTime.Today.AddDays(days);
        var installments = await _db.Installments
            .Include(i => i.InstallmentPlan).ThenInclude(p => p.Apartment).ThenInclude(a => a.Client)
            .Where(i => !i.IsDeleted && i.Status == InstallmentStatus.Pending &&
                        i.DueDate >= DateTime.Today && i.DueDate <= cutoff)
            .OrderBy(i => i.DueDate)
            .ToListAsync();

        return installments.Select(i => new UpcomingInstallmentDto
        {
            InstallmentId = i.Id,
            ClientName = i.InstallmentPlan.Apartment.Client?.FullName ?? "N/A",
            ApartmentUnit = i.InstallmentPlan.Apartment.UnitNumber,
            Amount = i.Amount, PaidAmount = i.PaidAmount, RemainingAmount = i.Amount - i.PaidAmount,
            DueDate = i.DueDate, DaysUntilDue = (i.DueDate - DateTime.Today).Days
        }).ToList();
    }

    public async Task<List<UpcomingInstallmentDto>> GetOverdueInstallmentsAsync()
    {
        var installments = await _db.Installments
            .Include(i => i.InstallmentPlan).ThenInclude(p => p.Apartment).ThenInclude(a => a.Client)
            .Where(i => !i.IsDeleted &&
                (i.Status == InstallmentStatus.Overdue ||
                (i.Status == InstallmentStatus.Pending && i.DueDate < DateTime.Today)))
            .OrderBy(i => i.DueDate)
            .ToListAsync();

        foreach (var i in installments.Where(i => i.Status == InstallmentStatus.Pending && i.DueDate < DateTime.Today))
        {
            i.Status = InstallmentStatus.Overdue;
        }
        await _db.SaveChangesAsync();

        return installments.Select(i => new UpcomingInstallmentDto
        {
            InstallmentId = i.Id,
            ClientName = i.InstallmentPlan.Apartment.Client?.FullName ?? "N/A",
            ApartmentUnit = i.InstallmentPlan.Apartment.UnitNumber,
            Amount = i.Amount, PaidAmount = i.PaidAmount, RemainingAmount = i.Amount - i.PaidAmount,
            DueDate = i.DueDate, DaysUntilDue = (i.DueDate - DateTime.Today).Days
        }).ToList();
    }

    public async Task<PaymentDto> RecordPaymentAsync(CreatePaymentDto dto)
    {
        var installment = await _db.Installments
            .Include(i => i.InstallmentPlan).ThenInclude(p => p.Apartment).ThenInclude(a => a.Client)
            .FirstOrDefaultAsync(i => i.Id == dto.InstallmentId && !i.IsDeleted)
            ?? throw new KeyNotFoundException("Installment not found.");

        if (dto.Amount > installment.Amount - installment.PaidAmount)
            throw new ArgumentException("Payment amount exceeds remaining installment amount.");

        var payment = _mapper.Map<Payment>(dto);
        installment.PaidAmount += dto.Amount;

        if (installment.PaidAmount >= installment.Amount)
            installment.Status = InstallmentStatus.Paid;
        else if (installment.PaidAmount > 0)
            installment.Status = InstallmentStatus.PartiallyPaid;

        _db.Payments.Add(payment);
        await _db.SaveChangesAsync();

        var loaded = await _db.Payments
            .Include(p => p.Installment).ThenInclude(i => i.InstallmentPlan).ThenInclude(p => p.Apartment).ThenInclude(a => a.Client)
            .FirstAsync(p => p.Id == payment.Id);
        return _mapper.Map<PaymentDto>(loaded);
    }

    public async Task<List<PaymentDto>> GetPaymentsAsync(int? installmentId = null, int? clientId = null)
    {
        var query = _db.Payments
            .Include(p => p.Installment).ThenInclude(i => i.InstallmentPlan).ThenInclude(p => p.Apartment).ThenInclude(a => a.Client)
            .Where(p => !p.IsDeleted);

        if (installmentId.HasValue) query = query.Where(p => p.InstallmentId == installmentId.Value);
        if (clientId.HasValue) query = query.Where(p => p.Installment.InstallmentPlan.Apartment.ClientId == clientId.Value);

        var payments = await query.OrderByDescending(p => p.PaymentDate).ToListAsync();
        return _mapper.Map<List<PaymentDto>>(payments);
    }

    public async Task<InstallmentSummaryDto?> GetClientSummaryAsync(int clientId, int apartmentId)
    {
        var plan = await _db.InstallmentPlans
            .Include(p => p.Apartment).ThenInclude(a => a.Client)
            .Include(p => p.Installments).ThenInclude(i => i.Payments)
            .FirstOrDefaultAsync(p => p.ApartmentId == apartmentId && !p.IsDeleted);

        if (plan == null) return null;

        var paidInstallments = plan.Installments.Count(i => i.Status == InstallmentStatus.Paid);
        var overdueInstallments = plan.Installments.Count(i => i.Status == InstallmentStatus.Overdue ||
            (i.Status == InstallmentStatus.Pending && i.DueDate < DateTime.Today));
        var totalPaid = plan.Installments.SelectMany(i => i.Payments).Sum(p => p.Amount);
        var nextInstallment = plan.Installments
            .Where(i => i.Status != InstallmentStatus.Paid)
            .OrderBy(i => i.DueDate)
            .FirstOrDefault();

        return new InstallmentSummaryDto
        {
            ClientId = clientId, ClientName = plan.Apartment.Client?.FullName ?? "",
            ApartmentId = apartmentId, ApartmentUnit = plan.Apartment.UnitNumber,
            TotalAmount = plan.TotalAmount, PaidAmount = totalPaid,
            RemainingAmount = plan.TotalAmount - totalPaid,
            TotalInstallments = plan.NumberOfInstallments, PaidInstallments = paidInstallments,
            OverdueInstallments = overdueInstallments,
            NextPaymentDate = nextInstallment?.DueDate,
            NextPaymentAmount = nextInstallment?.Amount - nextInstallment?.PaidAmount ?? 0
        };
    }

    public async Task<byte[]> ExportInstallmentReportAsync(int? clientId, string format)
    {
        var query = _db.Installments
            .Include(i => i.InstallmentPlan).ThenInclude(p => p.Apartment).ThenInclude(a => a.Client)
            .Where(i => !i.IsDeleted);

        if (clientId.HasValue)
            query = query.Where(i => i.InstallmentPlan.Apartment.ClientId == clientId.Value);

        var installments = await query.ToListAsync();
        var dtos = _mapper.Map<List<InstallmentDto>>(installments);
        return await _excel.ExportToExcelAsync(dtos, "Installment Report");
    }

    public async Task SendDueDateRemindersAsync()
    {
        var upcoming = await GetUpcomingInstallmentsAsync(7);
        foreach (var i in upcoming)
        {
            var installment = await _db.Installments.FindAsync(i.InstallmentId);
            if (installment != null && !installment.NotificationSent)
            {
                installment.NotificationSent = true;
            }
        }
        await _db.SaveChangesAsync();
    }
}
