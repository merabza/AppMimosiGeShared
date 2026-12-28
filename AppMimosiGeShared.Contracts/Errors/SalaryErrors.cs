using System.Collections.Generic;
using SystemTools.SharedKernel;

namespace AppMimosiGeShared.Contracts.Errors;

public static class SalaryErrors
{
    public static Error SalaryHeaderNotFound => Error.NotFound(nameof(SalaryHeaderNotFound), "უწყისი ვერ მოიძებნა");

    public static Error SalaryPartNotFound =>
        Error.NotFound(nameof(SalaryPartNotFound), "ხელფასის მდგენელი ვერ მოიძებნა");

    public static Error SalaryMonthIsRequired =>
        Error.Problem(nameof(SalaryMonthIsRequired), "ხელფასის თვე შევსებული უნდა იყოს");

    //მეორე უწყისი იმავე თვის ხელფასს თავიდან დაითვლიდა
    public static Error SalaryMonthHasHeader =>
        Error.Conflict(nameof(SalaryMonthHasHeader), "ამ თვის ხელფასის უწყისი უკვე არსებობს");

    public static Error ChargeDateIsRequired =>
        Error.Problem(nameof(ChargeDateIsRequired), "დარიცხვის თარიღი შევსებული უნდა იყოს");

    public static Error TransferDateIsRequired =>
        Error.Problem(nameof(TransferDateIsRequired), "გადარიცხვის თარიღი შევსებული უნდა იყოს");

    public static Error SalaryHeaderHasData =>
        Error.Conflict(nameof(SalaryHeaderHasData),
            "უწყისს მდგენელები ან სტრიქონები აქვს, ამიტომ ვერ წაიშლება. ჯერ მდგენელები წაშალეთ");

    public static Error EmployeeNotFound =>
        Error.Problem(nameof(EmployeeNotFound), "თანამშრომლის კონტრაქტი ვერ მოიძებნა");

    public static Error PartTypeIsRequired =>
        Error.Problem(nameof(PartTypeIsRequired), "მდგენელის ტიპი არჩეული უნდა იყოს");

    public static Error PartTypeNotFound => Error.Problem(nameof(PartTypeNotFound), "მდგენელის ტიპი ვერ მოიძებნა");

    public static Error PartIsCalculated =>
        Error.Conflict(nameof(PartIsCalculated),
            "ჩატარებული გაკვეთილების ხელფასს გამოთვლა ქმნის: ხელით ვერ დაემატება, შეიცვლება ან წაიშლება");

    public static Error DeductionMustBePositive =>
        Error.Problem(nameof(DeductionMustBePositive),
            "გამოქვითვა დადებითი თანხით იწერება: ფორმულა მას ხელზე ასაღებს აკლებს");

    public static Error DeclarationMonthIsRequired =>
        Error.Problem(nameof(DeclarationMonthIsRequired), "დეკლარაციის თვე არჩეული უნდა იყოს");

    //D227
    public static Error PartIsFromOrder =>
        Error.Conflict(nameof(PartIsFromOrder),
            "ბრძანებით დანიშნულ ხელფასს გამოთვლა ქმნის: ხელით ვერ შეიცვლება და ვერ წაიშლება, შეცვალეთ ბრძანება");

    //AppMimosiGe#14: შემოწმებულ გადახდას გამოთვლა არ ცვლის
    public static Error TuitionPaymentsAreChecked(IReadOnlyCollection<string> students)
    {
        return Error.Conflict(nameof(TuitionPaymentsAreChecked),
            "უწყისი არ დაითვლება: ამ მოსწავლეების ხელფასიდან დაკავებული გადახდა შემოწმებულია და უნდა შეიცვალოს: " +
            string.Join("; ", students) + ". ჯერ გადახდას შემოწმების ნიშანი მოხსენით");
    }

    //D229: ბრძანების ხელფასი და იმავე სახის ხელით ჩაწერილი მდგენელი ერთად ორმაგი ხელფასი იქნებოდა
    public static Error ManualPartDuplicatesOrder(IReadOnlyCollection<string> employees)
    {
        return Error.Conflict(nameof(ManualPartDuplicatesOrder),
            "უწყისი არ დაითვლება: ამ თანამშრომლებს ბრძანებით დანიშნული ხელფასიც აქვთ და იმავე სახის ხელით ჩაწერილი " +
            "მდგენელიც: " + string.Join("; ", employees) + ". ჯერ ხელით ჩაწერილი მდგენელი წაშალეთ");
    }
}
