using System;

namespace AppMimosiGeShared.Contracts.V1.Responses;

/// <summary>
///     სწავლის საფასურის ბრძანების (OrderType 3) საკუთარი ველები (AppMimosiGe#14): მოსწავლის კონტრაქტი, დაფინანსების
///     პროცენტი და ბოლო მოქმედი დღე (ცარიელი: კონტრაქტის სასწავლო წლის ბოლომდე). StudentName სიასა და რედაქტორში
///     "გვარი სახელი"-ა, ბეჭდვისას "სახელი გვარი"
/// </summary>
public sealed record SalaryOrderTuitionResponse(
    int StudentContractId,
    string StudentName,
    string ContractNumber,
    int AcademicYearId,
    string AcademicYearName,
    decimal FundingPercent,
    DateTime? EndDate);
