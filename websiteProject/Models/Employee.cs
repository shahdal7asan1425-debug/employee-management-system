using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace websiteProject.Models
{
    public class Employee
    {
        [Key]
        public int Employee_ID { get; set; }

        //[DisplayName("Emp Name")]
        //[Display(Name ="Emp Name")]
        [Required(ErrorMessage =" This field is required ")]

        public string Full_Name { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        [Range(0, double.MaxValue)]
        public decimal? Salary { get; set; }

        // تسمح كتابة ارقام بس ممنوع احط برقم التلفون رموز وكلمات لا ما رح تسمح  ترسل
        [Phone]
        [Required(ErrorMessage ="this Field is required ")]
        [StringLength(15,ErrorMessage ="The field is 15 char")]
        [DisplayName("Employee Phone")]
        public string? Phone { get; set; }
        [EmailAddress]
        [Required(ErrorMessage = " This field is required ")]
        [StringLength(50, ErrorMessage = "The field is 50 char")]

        public string? Email { get; set; }

        [StringLength(25)]
        public string? info { get; set; }

        //بس تاريخ بدي 
        [DataType(DataType.Date)]
        public DateTime HireDate { get; set; }

        

        [DefaultValue(false)]
        public bool Is_Active { get; set; }

        [Column(TypeName ="nvarchar(max)")]
        public  string? Image_Name { get; set; }

        public int? Dep_Id { get; set; }

 [ForeignKey("Dep_Id")]
        [ValidateNever]
        public Department Department { get; set; }

        public int? Gender_Id { get; set; }  // مفقودة


        [ForeignKey("Gender_Id")]
        [ValidateNever]

        public Gender Gender { get; set; }

    }
}
