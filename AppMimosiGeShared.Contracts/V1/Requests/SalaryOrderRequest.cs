using System;
using System.Collections.Generic;

namespace AppMimosiGeShared.Contracts.V1.Requests;

/// <summary>
///     ხელფასის ბრძანების შექმნის ან შეცვლის მოთხოვნა (D223). OrderType: 1 დანიშვნა, 2 მოხსნა. დანიშვნას სჭირდება
///     თანამშრომელი, ხელფასის სახე, დარიცხული თანხა (საპენსიოს, საშემოსავლოს და ხელზე ასაღებს სერვერი ითვლის) და
///     თანამშრომლის სამუშაო კვირის დღეები (WeekDays-ის Id: 1 = ორშაბათი … 7 = კვირა), მოხსნას დანიშვნის ბრძანება. თარიღი ორივეს სჭირდება: დანიშვნისას პირველი ანაზღაურებადი დღე, მოხსნისას პირველი დღე
///     ხელფასის გარეშე. OrderType 3 სწავლის საფასურის დაკავებაა (AppMimosiGe#14): სჭირდება თანამშრომელი, მოსწავლის
///     კონტრაქტი, გააქტიურების თარიღი და დაფინანსების პროცენტი (0–100); EndDate ბოლო მოქმედი დღეა და არ არის სავალდებულო.
///     OrderType 4 დაუბეგრავი მინიმუმია (AppMimosiGe#17): თანამშრომელი, თარიღი და წლიური თანხა (TaxFreeAmount);
///     5 მისი გაუქმება: თანამშრომელი და თარიღი
/// </summary>
public sealed class SalaryOrderRequest
{
    public int OrderType { get; init; }
    public DateTime? OrderDate { get; init; }
    public int? TeacherContractId { get; init; }
    public int? SalaryPartTypeId { get; init; }
    public decimal? GrossAmount { get; init; }
    public IReadOnlyList<int>? WorkingWeekDayIds { get; init; }
    public int? AssignmentOrderId { get; init; }
    public int? StudentContractId { get; init; }
    public decimal? FundingPercent { get; init; }
    public DateTime? EndDate { get; init; }
    public decimal? TaxFreeAmount { get; init; }
}
