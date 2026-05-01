namespace websiteProject.Models
{
    public class EmployeeSalaryOperationVM
    {
        public int Employee_ID { get; set; }
        public string Employee_Name { get; set; }

        public decimal Current_Salary { get; set; }
        public decimal Bonus { get; set; }
        public decimal Deduction { get; set; }
        public decimal Final { get; set; }
        public decimal FinalSalary => Current_Salary + Bonus - Deduction;
    }
}
