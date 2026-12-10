using System.Collections.Generic;

namespace AppMimosiGeShared.Contracts.V1.Responses;

/// <summary>
///     ხელფასის ბრძანების ფორმის ცნობარები: თანამშრომლები (ყველა კონტრაქტი), ხელფასის სახეები (დანამატის ტიპები, ტიპი
///     1-ის გარდა) და დანიშვნის ბრძანებები მოხსნისთვის
/// </summary>
public sealed record SalaryOrderFormLookupsResponse(
    List<SalaryOrderEmployeeResponse> Employees,
    List<LookupItemResponse> SalaryTypes,
    List<SalaryOrderAssignmentLookupResponse> Assignments);
