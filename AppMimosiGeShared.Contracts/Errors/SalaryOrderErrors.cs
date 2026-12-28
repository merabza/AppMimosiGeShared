using System;
using System.Globalization;
using SystemTools.SharedKernel;

namespace AppMimosiGeShared.Contracts.Errors;

//ხელფასის ბრძანებების შეცდომები (D223–D230)
public static class SalaryOrderErrors
{
    public static Error SalaryOrderNotFound =>
        Error.NotFound(nameof(SalaryOrderNotFound), "ხელფასის ბრძანება ვერ მოიძებნა");

    public static Error OrderTypeIsInvalid =>
        Error.Problem(nameof(OrderTypeIsInvalid),
            "ბრძანების სახე არასწორია: 1 დანიშვნა, 2 მოხსნა, 3 სწავლის საფასურის დაკავება, 4 დაუბეგრავი მინიმუმი, 5 დაუბეგრავი მინიმუმის გაუქმება");

    public static Error OrderTypeCannotChange =>
        Error.Problem(nameof(OrderTypeCannotChange), "ბრძანების სახე არ იცვლება");

    public static Error OrderDateIsRequired =>
        Error.Problem(nameof(OrderDateIsRequired), "ბრძანების თარიღი შევსებული უნდა იყოს");

    public static Error EmployeeIsRequired =>
        Error.Problem(nameof(EmployeeIsRequired), "თანამშრომელი არჩეული უნდა იყოს");

    public static Error EmployeeNotFound =>
        Error.Problem(nameof(EmployeeNotFound), "თანამშრომლის კონტრაქტი ვერ მოიძებნა");

    //ინდ. მეწარმის ფორმულა სხვაა (1%, საპენსიოს გარეშე)
    public static Error EmployeeIsIndividualEntrepreneur =>
        Error.Problem(nameof(EmployeeIsIndividualEntrepreneur),
            "ინდივიდუალურ მეწარმეს ხელფასი ბრძანებით არ ენიშნება");

    public static Error OrderDateBeforeContract =>
        Error.Problem(nameof(OrderDateBeforeContract), "ხელფასი კონტრაქტის თარიღამდე ვერ დაინიშნება");

    public static Error OrderDateAfterContractEnd =>
        Error.Problem(nameof(OrderDateAfterContractEnd),
            "ხელფასის ბრძანების თარიღი კონტრაქტის დასრულების თარიღზე გვიანი ვერ იქნება");

    public static Error SalaryTypeIsRequired =>
        Error.Problem(nameof(SalaryTypeIsRequired), "ხელფასის სახე არჩეული უნდა იყოს");

    public static Error SalaryTypeIsInvalid =>
        Error.Problem(nameof(SalaryTypeIsInvalid),
            "ხელფასის სახე დანამატის ტიპი უნდა იყოს, ჩატარებული გაკვეთილების ხელფასის გარდა");

    public static Error GrossAmountMustBePositive =>
        Error.Problem(nameof(GrossAmountMustBePositive), "დარიცხული ხელფასი დადებითი უნდა იყოს");

    public static Error WorkingWeekDaysAreRequired =>
        Error.Problem(nameof(WorkingWeekDaysAreRequired), "კვირის ერთი სამუშაო დღე მაინც მონიშნული უნდა იყოს");

    public static Error WorkingWeekDaysAreInvalid =>
        Error.Problem(nameof(WorkingWeekDaysAreInvalid),
            "სამუშაო კვირის დღეები 1-დან (ორშაბათი) 7-მდე (კვირა) უნდა იყოს, თითო მხოლოდ ერთხელ");

    public static Error AssignmentIsRequired =>
        Error.Problem(nameof(AssignmentIsRequired), "მოსახსნელი დანიშვნის ბრძანება არჩეული უნდა იყოს");

    public static Error AssignmentNotFound =>
        Error.Problem(nameof(AssignmentNotFound), "დანიშვნის ბრძანება ვერ მოიძებნა");

    public static Error AssignmentAlreadyRemoved =>
        Error.Conflict(nameof(AssignmentAlreadyRemoved), "ამ დანიშვნას მოხსნის ბრძანება უკვე აქვს");

    public static Error RemovalDateMustBeAfterAssignmentDate =>
        Error.Problem(nameof(RemovalDateMustBeAfterAssignmentDate),
            "მოხსნის თარიღი დანიშვნის თარიღზე გვიანი უნდა იყოს");

    public static Error AssignmentHasRemoval =>
        Error.Conflict(nameof(AssignmentHasRemoval),
            "დანიშვნას მოხსნის ბრძანება აქვს, ამიტომ ვეღარ შეიცვლება და ვეღარ წაიშლება: ჯერ მოხსნა წაშალეთ");

    public static Error OrderSavedConcurrently =>
        Error.Conflict(nameof(OrderSavedConcurrently),
            "ბრძანება ამავე დროს სხვამაც შეინახა: გვერდი განაახლეთ და თავიდან სცადეთ");

    //სწავლის საფასურის ბრძანება (AppMimosiGe#14)
    public static Error StudentIsRequired =>
        Error.Problem(nameof(StudentIsRequired), "მოსწავლის კონტრაქტი არჩეული უნდა იყოს");

    public static Error StudentNotFound =>
        Error.Problem(nameof(StudentNotFound), "მოსწავლის კონტრაქტი ვერ მოიძებნა");

    public static Error FundingPercentIsInvalid =>
        Error.Problem(nameof(FundingPercentIsInvalid),
            "დაფინანსების პროცენტი 0-დან 100-მდე უნდა იყოს, არაუმეტეს 2 ათწილადით");

    public static Error TuitionDateBeforeEmployeeContract =>
        Error.Problem(nameof(TuitionDateBeforeEmployeeContract),
            "გააქტიურების თარიღი თანამშრომლის კონტრაქტის თარიღზე ადრე ვერ იქნება");

    public static Error TuitionDateAfterEmployeeContract =>
        Error.Problem(nameof(TuitionDateAfterEmployeeContract),
            "გააქტიურების თარიღი თანამშრომლის კონტრაქტის დასრულების თარიღზე გვიანი ვერ იქნება");

    public static Error EndDateBeforeOrderDate =>
        Error.Problem(nameof(EndDateBeforeOrderDate), "დასრულების თარიღი გააქტიურების თარიღზე ადრე ვერ იქნება");

    public static Error EndDateMustBeInFuture =>
        Error.Problem(nameof(EndDateMustBeInFuture), "დასრულების თარიღი მომავალში უნდა იყოს");

    public static Error SalaryDayOrderIsRequired =>
        Error.Problem(nameof(SalaryDayOrderIsRequired),
            "ხელფასის დარიცხვის რიცხვი განსაზღვრული არ არის: ჯერ დარიცხვის რიცხვის ბრძანება შექმენით");

    public static Error TuitionPaymentIsChecked =>
        Error.Conflict(nameof(TuitionPaymentIsChecked),
            "ბრძანება ვერ წაიშლება: მისით ხელფასიდან დაკავებული გადახდა უკვე შემოწმებულია");

    //დაუბეგრავი მინიმუმის ბრძანებები (AppMimosiGe#17)
    public static Error TaxFreeAmountIsInvalid =>
        Error.Problem(nameof(TaxFreeAmountIsInvalid),
            "დაუბეგრავი მინიმუმი დადებითი უნდა იყოს, არაუმეტეს 2 ათწილადით");

    //ინდ. მეწარმეს ხელფასიდან 20%-იანი საშემოსავლო არ უკავდება
    public static Error TaxFreeEmployeeIsIndividualEntrepreneur =>
        Error.Problem(nameof(TaxFreeEmployeeIsIndividualEntrepreneur),
            "ინდივიდუალურ მეწარმეზე დაუბეგრავი მინიმუმის ბრძანება არ გამოიცემა: უწყისი მას საშემოსავლოს არ უკავებს");

    public static Error TaxFreeMinimumNotFound =>
        Error.Problem(nameof(TaxFreeMinimumNotFound),
            "გაუქმების თარიღისთვის თანამშრომელს მოქმედი დაუბეგრავი მინიმუმი არ აქვს");

    //ერთ დღეს ერთი ბრძანება: სხვაგვარად არ ჩანს, რომელი მოქმედებს
    public static Error TaxFreeOrderOfSameDate(string orderNumber)
    {
        return Error.Conflict(nameof(TaxFreeOrderOfSameDate),
            $"თანამშრომელს ამავე თარიღით დაუბეგრავი მინიმუმის ბრძანება უკვე აქვს: № {orderNumber}");
    }

    //ბრძანება მხოლოდ მოსწავლის კონტრაქტის სასწავლო წელში მოქმედებს
    public static Error TuitionDatesOutsideAcademicYear(DateTime startDate, DateTime lastDate)
    {
        return Error.Problem(nameof(TuitionDatesOutsideAcademicYear),
            string.Create(CultureInfo.InvariantCulture,
                $"ბრძანების თარიღები მოსწავლის კონტრაქტის სასწავლო წელში უნდა იყოს: {startDate:dd.MM.yyyy} – {lastDate:dd.MM.yyyy}"));
    }

    //ერთი მოსწავლის საფასური ერთსა და იმავე დროს ერთი ბრძანებით კავდება
    public static Error StudentHasTuitionOrder(string orderNumber, string employeeName)
    {
        return Error.Conflict(nameof(StudentHasTuitionOrder),
            $"ამ პერიოდში მოსწავლის საფასური უკვე კავდება ბრძანებით № {orderNumber} ({employeeName})");
    }

    //D225: თანხა უწყისის ბადეზეა, რომ უწყისმა ბრძანების თანხა ზუსტად გადაიხადოს
    public static Error GrossAmountIsNotRounded(decimal roundedGrossAmount)
    {
        return Error.Problem(nameof(GrossAmountIsNotRounded),
            string.Create(CultureInfo.InvariantCulture,
                $"დარიცხული ხელფასი უწყისის დამრგვალებას უნდა შეესაბამებოდეს (საპენსიოში ჩართულისთვის 2.50-ის, სხვებისთვის 0.05-ის ჯერადი); უახლოესი ზემოთ: {roundedGrossAmount:0.00}"));
    }

    //D230
    public static Error OrderIsLocked(DateTime chargeDate, DateTime transferDate)
    {
        return Error.Conflict(nameof(OrderIsLocked),
            string.Create(CultureInfo.InvariantCulture,
                $"ამ ბრძანებით დათვლილი ხელფასი უკვე გაცემულია (უწყისი: დარიცხვა {chargeDate:dd.MM.yyyy}, გადარიცხვა {transferDate:dd.MM.yyyy}), ამიტომ ბრძანება ვეღარ შეიცვლება და ვეღარ წაიშლება"));
    }
}
