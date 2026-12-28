using System.Collections.Generic;

namespace AppMimosiGeShared.Contracts.V1.Responses;

/// <summary>
///     ხელფასის ბრძანების ფორმის ცნობარები: თანამშრომლები (ყველა კონტრაქტი), ხელფასის სახეები (დანამატის ტიპები, ტიპი
///     1-ის გარდა) და დანიშვნის ბრძანებები მოხსნისთვის. Students: ყველა წლის მოსწავლეების კონტრაქტები სწავლის საფასურის ბრძანებისთვის
/// </summary>
public sealed record SalaryOrderFormLookupsResponse(
    List<SalaryOrderEmployeeResponse> Employees,
    List<LookupItemResponse> SalaryTypes,
    List<SalaryOrderAssignmentLookupResponse> Assignments,
    List<SalaryOrderStudentResponse> Students);
