namespace AppMimosiGeShared.Contracts.V1.Routes;

public static class AppMimosiGeApiRoutes
{
    private const string Api = "api";
    private const string Version = "v1";
    public const string ApiBase = Api + "/" + Version;

    public static class StudentContractsRoute
    {
        public const string StudentContractsBase = "/studentcontracts";

        // GET api/v1/studentcontracts/rowsdata?filterSortRequest={base64}
        public const string RowsData = "/rowsdata";

        // GET api/v1/studentcontracts/formlookups
        public const string FormLookups = "/formlookups";

        // GET api/v1/studentcontracts/humans?search={text}
        public const string Humans = "/humans";

        // GET api/v1/studentcontracts/nextnumber?academicYearId={id}
        public const string NextNumber = "/nextnumber";

        // GET api/v1/studentcontracts/{scId:int}
        public const string GetOne = "/{scId:int}";

        // POST api/v1/studentcontracts
        public const string Create = "";

        // PUT api/v1/studentcontracts/{scId:int}
        public const string Update = "/{scId:int}";

        // DELETE api/v1/studentcontracts/{scId:int}
        public const string Delete = "/{scId:int}";
    }

    public static class TeacherContractsRoute
    {
        public const string TeacherContractsBase = "/teachercontracts";

        // GET api/v1/teachercontracts/rowsdata?filterSortRequest={base64}
        public const string RowsData = "/rowsdata";

        // GET api/v1/teachercontracts/formlookups
        public const string FormLookups = "/formlookups";

        // GET api/v1/teachercontracts/humans?search={text}
        public const string Humans = "/humans";

        // GET api/v1/teachercontracts/{id:int}
        public const string GetOne = "/{id:int}";

        // POST api/v1/teachercontracts
        public const string Create = "";

        // PUT api/v1/teachercontracts/{id:int}
        public const string Update = "/{id:int}";

        // DELETE api/v1/teachercontracts/{id:int}
        public const string Delete = "/{id:int}";
    }

    public static class GroupsRoute
    {
        public const string GroupsBase = "/groups";

        // GET api/v1/groups/rowsdata?filterSortRequest={base64}
        public const string RowsData = "/rowsdata";

        // GET api/v1/groups/formlookups
        public const string FormLookups = "/formlookups";

        // GET api/v1/groups/studentcontracts?academicYearId={id}
        public const string StudentContracts = "/studentcontracts";

        // GET api/v1/groups/{grpId:int}
        public const string GetOne = "/{grpId:int}";

        // POST api/v1/groups
        public const string Create = "";

        // PUT api/v1/groups/{grpId:int}
        public const string Update = "/{grpId:int}";

        // DELETE api/v1/groups/{grpId:int}
        public const string Delete = "/{grpId:int}";
    }

    //ჯგუფების ბრძანებები (GROUP_ORDERS.md, D183–D202): მენიუს პუნქტი groupOrders
    public static class GroupOrdersRoute
    {
        public const string GroupOrdersBase = "/grouporders";

        // GET api/v1/grouporders/rowsdata?filterSortRequest={base64}
        public const string RowsData = "/rowsdata";

        // GET api/v1/grouporders/formlookups?academicYearId={id}&orderDate=yyyy-MM-dd&grpId={id}&targetGrpId={id}
        //     &studentStatusId={id}&courseId={id}&groupSizeId={id}&orderId={id}
        public const string FormLookups = "/formlookups";

        // GET api/v1/grouporders/mode
        public const string Mode = "/mode";

        // GET api/v1/grouporders/{orderId:int}
        public const string GetOne = "/{orderId:int}";

        // GET api/v1/grouporders/{orderId:int}/print
        public const string Print = "/{orderId:int}/print";

        // POST api/v1/grouporders
        public const string Create = "";

        // PUT api/v1/grouporders/{orderId:int}
        public const string Update = "/{orderId:int}";

        // DELETE api/v1/grouporders/{orderId:int}
        public const string Delete = "/{orderId:int}";
    }

    //ბრძანებების რეჟიმის ვიზარდები (D194, D195): მენიუს პუნქტი groupOrdersMode, მხოლოდ Admin-ისთვის
    public static class GroupOrdersModeRoute
    {
        public const string GroupOrdersModeBase = "/grouporders/mode";

        // POST api/v1/grouporders/mode/toorders?dryRun={bool}
        public const string SwitchToGroupOrders = "/toorders";

        // POST api/v1/grouporders/mode/togroups
        public const string SwitchToGroupEditing = "/togroups";

        // GET api/v1/grouporders/mode/files/{fileName}
        public const string ExportFile = "/files/{fileName}";
    }

    public static class LessonGeneratorRoute
    {
        public const string LessonGeneratorBase = "/lessongenerator";

        // POST api/v1/lessongenerator/groups/{grpId:int}?dryRun={bool}
        public const string GroupLessons = "/groups/{grpId:int}";

        // POST api/v1/lessongenerator/groups/{grpId:int}/lastlesson
        public const string GroupLastLesson = "/groups/{grpId:int}/lastlesson";

        // POST api/v1/lessongenerator/dirtygroups?dryRun={bool}
        public const string DirtyGroups = "/dirtygroups";

        // POST api/v1/lessongenerator/allgroups?dryRun={bool}
        public const string AllGroups = "/allgroups";

        // GET api/v1/lessongenerator/log?grpId={id}
        public const string Log = "/log";
    }

    public static class LessonsRoute
    {
        public const string LessonsBase = "/lessons";

        // GET api/v1/lessons/rowsdata?filterSortRequest={base64}
        public const string RowsData = "/rowsdata";

        // GET api/v1/lessons/formlookups
        public const string FormLookups = "/formlookups";

        // GET api/v1/lessons/{lessonId:int}
        public const string GetOne = "/{lessonId:int}";

        // PUT api/v1/lessons/{lessonId:int}
        public const string Update = "/{lessonId:int}";
    }

    public static class PaymentsRoute
    {
        public const string PaymentsBase = "/payments";

        // GET api/v1/payments/rowsdata?filterSortRequest={base64}
        public const string RowsData = "/rowsdata";

        // GET api/v1/payments/formlookups
        public const string FormLookups = "/formlookups";

        // GET api/v1/payments/studentcontracts?academicYearId={id}
        public const string StudentContracts = "/studentcontracts";

        // GET api/v1/payments/{paymentId:int}
        public const string GetOne = "/{paymentId:int}";

        // POST api/v1/payments
        public const string Create = "";

        // PUT api/v1/payments/{paymentId:int}
        public const string Update = "/{paymentId:int}";

        // PUT api/v1/payments/{paymentId:int}/checked
        public const string Checked = "/{paymentId:int}/checked";

        // DELETE api/v1/payments/{paymentId:int}
        public const string Delete = "/{paymentId:int}";
    }

    //ბანკის ჩარიცხვები და მათი განაწილება მოსწავლეებზე (TBC_INTEGRATION.md, D164)
    public static class BankTransactionsRoute
    {
        public const string BankTransactionsBase = "/banktransactions";

        // GET api/v1/banktransactions?dateFrom=yyyy-MM-dd&dateTo=yyyy-MM-dd&filter={unallocated|ignored}
        public const string List = "";

        // GET api/v1/banktransactions/{bankTransactionId:int}
        public const string GetOne = "/{bankTransactionId:int}";

        // GET api/v1/banktransactions/studentcontracts?academicYearId={id}
        public const string StudentContracts = "/studentcontracts";

        // POST api/v1/banktransactions/import?dateFrom=yyyy-MM-dd&dateTo=yyyy-MM-dd&dryRun={bool}
        public const string Import = "/import";

        // PUT api/v1/banktransactions/{bankTransactionId:int}/allocation
        public const string Allocation = "/{bankTransactionId:int}/allocation";

        // PUT api/v1/banktransactions/{bankTransactionId:int}/ignored
        public const string Ignored = "/{bankTransactionId:int}/ignored";
    }

    public static class ChargesAndPaymentsRoute
    {
        public const string ChargesAndPaymentsBase = "/chargesandpayments";

        // GET api/v1/chargesandpayments/rowsdata?filterSortRequest={base64}
        public const string RowsData = "/rowsdata";

        // GET api/v1/chargesandpayments/formlookups
        public const string FormLookups = "/formlookups";

        // GET api/v1/chargesandpayments/studentcontracts?academicYearId={id}
        public const string StudentContracts = "/studentcontracts";
    }

    public static class DepositsRoute
    {
        public const string DepositsBase = "/deposits";

        // GET api/v1/deposits/rows?academicYearId={id}&maximum={number}&dateTo={yyyy-MM-dd}&filter={filter|call}
        public const string Rows = "/rows";

        // GET api/v1/deposits/formlookups
        public const string FormLookups = "/formlookups";

        // POST api/v1/deposits/recount
        public const string Recount = "/recount";

        // POST api/v1/deposits/fullrecount
        public const string FullRecount = "/fullrecount";
    }

    public static class CrmCallsRoute
    {
        public const string CrmCallsBase = "/crmcalls";

        // GET api/v1/crmcalls/rowsdata?filterSortRequest={base64}
        public const string RowsData = "/rowsdata";

        // GET api/v1/crmcalls/formlookups
        public const string FormLookups = "/formlookups";

        // GET api/v1/crmcalls/studentcontracts?academicYearId={id}
        public const string StudentContracts = "/studentcontracts";

        // GET api/v1/crmcalls/{crmCallId:int}
        public const string GetOne = "/{crmCallId:int}";

        // POST api/v1/crmcalls
        public const string Create = "";

        // PUT api/v1/crmcalls/{crmCallId:int}
        public const string Update = "/{crmCallId:int}";

        // DELETE api/v1/crmcalls/{crmCallId:int}
        public const string Delete = "/{crmCallId:int}";
    }

    public static class WorkHoursRoute
    {
        public const string WorkHoursBase = "/workhours";

        // GET api/v1/workhours/rowsdata?filterSortRequest={base64}
        public const string RowsData = "/rowsdata";

        // GET api/v1/workhours/formlookups
        public const string FormLookups = "/formlookups";

        // GET api/v1/workhours/{whId:int}
        public const string GetOne = "/{whId:int}";

        // POST api/v1/workhours
        public const string Create = "";

        // PUT api/v1/workhours/{whId:int}
        public const string Update = "/{whId:int}";

        // DELETE api/v1/workhours/{whId:int}
        public const string Delete = "/{whId:int}";

        // POST api/v1/workhours/start
        public const string Start = "/start";

        // POST api/v1/workhours/end
        public const string End = "/end";

        // POST api/v1/workhours/autogenerate
        public const string AutoGenerate = "/autogenerate";
    }

    public static class SalaryRoute
    {
        public const string SalaryBase = "/salary";

        // GET api/v1/salary/headers
        public const string Headers = "/headers";

        // GET api/v1/salary/dates?month=yyyy-MM-dd
        public const string Dates = "/dates";

        // GET api/v1/salary/formlookups
        public const string FormLookups = "/formlookups";

        // GET api/v1/salary/{shId:int}
        public const string GetOne = "/{shId:int}";

        // POST api/v1/salary
        public const string Create = "";

        // PUT api/v1/salary/{shId:int}
        public const string Update = "/{shId:int}";

        // DELETE api/v1/salary/{shId:int}
        public const string Delete = "/{shId:int}";

        // POST api/v1/salary/{shId:int}/parts
        public const string CreatePart = "/{shId:int}/parts";

        // PUT api/v1/salary/parts/{spId:int}
        public const string UpdatePart = "/parts/{spId:int}";

        // DELETE api/v1/salary/parts/{spId:int}
        public const string DeletePart = "/parts/{spId:int}";

        // POST api/v1/salary/{shId:int}/count
        public const string Count = "/{shId:int}/count";

        // GET api/v1/salary/{shId:int}/transferfile
        public const string TransferFile = "/{shId:int}/transferfile";

        // GET api/v1/salary/declarationfile?month=yyyy-MM-dd
        public const string DeclarationFile = "/declarationfile";

        // GET api/v1/salary/declarationxmlfile?month=yyyy-MM-dd
        public const string DeclarationXmlFile = "/declarationxmlfile";
    }

    //ხელფასის ბრძანებები (D223–D230): მენიუს პუნქტი salaryOrders (Admin, Accountant)
    public static class SalaryOrdersRoute
    {
        public const string SalaryOrdersBase = "/salaryorders";

        // GET api/v1/salaryorders
        public const string List = "";

        // GET api/v1/salaryorders/formlookups
        public const string FormLookups = "/formlookups";

        // GET api/v1/salaryorders/{orderId:int}
        public const string GetOne = "/{orderId:int}";

        // GET api/v1/salaryorders/{orderId:int}/print
        public const string Print = "/{orderId:int}/print";

        // POST api/v1/salaryorders
        public const string Create = "";

        // PUT api/v1/salaryorders/{orderId:int}
        public const string Update = "/{orderId:int}";

        // DELETE api/v1/salaryorders/{orderId:int}
        public const string Delete = "/{orderId:int}";
    }

    //ხელფასის დარიცხვის რიცხვის ბრძანებები (AppMimosiGe#15): უფლება ხელფასის სხვა ბრძანებებისაა (salaryOrders)
    public static class SalaryDayOrdersRoute
    {
        public const string SalaryDayOrdersBase = "/salarydayorders";

        // GET api/v1/salarydayorders
        public const string List = "";

        // GET api/v1/salarydayorders/{orderId:int}
        public const string GetOne = "/{orderId:int}";

        // GET api/v1/salarydayorders/{orderId:int}/print
        public const string Print = "/{orderId:int}/print";

        // POST api/v1/salarydayorders
        public const string Create = "";

        // PUT api/v1/salarydayorders/{orderId:int}
        public const string Update = "/{orderId:int}";

        // DELETE api/v1/salarydayorders/{orderId:int}
        public const string Delete = "/{orderId:int}";
    }

    //უქმე დღეები (AppMimosiGe#16): მენიუს პუნქტი Holidays; თავად ცხრილს carcass-ის masterdata ემსახურება
    public static class HolidaysRoute
    {
        public const string HolidaysBase = "/holidays";

        // POST api/v1/holidays/easter
        public const string Easter = "/easter";
    }

    public static class AcademicYearsRoute
    {
        // GET api/v1/academicyears
        public const string AcademicYearsBase = "/academicyears";

        public const string List = "";
    }

    public static class AcademicYearRoute
    {
        public const string AcademicYearBase = "/academicyear";

        // GET api/v1/academicyear/info
        public const string Info = "/info";

        // POST api/v1/academicyear/create?dryRun={bool}
        public const string Create = "/create";

        // POST api/v1/academicyear/{ayId:int}/closegroups?closeDate=yyyy-MM-dd&dryRun={bool}
        public const string CloseGroups = "/{ayId:int}/closegroups";
    }

    public static class ReportsRoute
    {
        public const string ReportsBase = "/reports";

        // GET api/v1/reports/catalog
        public const string Catalog = "/catalog";

        // GET api/v1/reports/lookups
        public const string Lookups = "/lookups";

        // GET api/v1/reports/{key}?startDate=yyyy-MM-dd&endDate=yyyy-MM-dd&teacherId=&courseId=&studentId=
        public const string Run = "/{key}";

        // GET api/v1/reports/{key}/excel?startDate=…&endDate=…
        public const string Excel = "/{key}/excel";
    }
}
