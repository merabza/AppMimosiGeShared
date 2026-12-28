namespace AppMimosiGeShared.Contracts.V1.Responses;

/// <summary>
///     მოსწავლის კონტრაქტი სწავლის საფასურის ბრძანების ფორმისთვის ("გვარი სახელი / ნომერი")
/// </summary>
public sealed record SalaryOrderStudentResponse(int Id, string Name, int AcademicYearId, string AcademicYearName);
