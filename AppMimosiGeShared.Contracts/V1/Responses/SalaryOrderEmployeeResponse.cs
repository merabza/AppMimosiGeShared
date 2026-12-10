using System;

namespace AppMimosiGeShared.Contracts.V1.Responses;

/// <summary>
///     თანამშრომელი ხელფასის ბრძანების ფორმისთვის ("გვარი სახელი / ნომერი"): საპენსიოში ჩართულობით ფორმა თანხებს ითვლის,
///     ინდ. მეწარმეს ბრძანება არ ეწერება, ბრძანება კი კონტრაქტის პერიოდში უნდა იყოს
/// </summary>
public sealed record SalaryOrderEmployeeResponse(
    int Id,
    string Name,
    bool PensionScheme,
    bool IndEnt,
    DateTime ContractDate,
    DateTime? ContractEndDate);
