using System;

namespace AppMimosiGeShared.Contracts.V1.Responses;

/// <summary>
///     თვის ხელფასის დარიცხვისა და გადარიცხვის თარიღები მოქმედი ბრძანებით (AppMimosiGe#15). სამივე null-ია, თუ ამ თვეზე
///     ბრძანება არ მოქმედებს: თარიღებს მაშინ ოპერატორი წერს
/// </summary>
public sealed record SalaryDatesResponse(DateTime? ChargeDate, DateTime? TransferDate, string? OrderNumber);
