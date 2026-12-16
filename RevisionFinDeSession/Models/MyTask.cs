using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RevisionFinDeSession.Models
{
    public class MyTask
    {
        [Key]
        public int Id { get; set; }
        [Display(Name="TaskName")]
        [Required(ErrorMessage ="TaskNameRequired")]
        [StringLength(64, MinimumLength =4, ErrorMessage ="TaskNameLength")]
        public string Name { get; set; }
        [Display(Name = "Comments")]
        [Required(ErrorMessage ="CommentsRequired")]
        [MinLength(10, ErrorMessage ="CommentsMinLength")]
        [MaxLength(1024, ErrorMessage ="CommentsMaxLength")]
        public string Comments { get; set; }
        [Display(Name="CompletionDate")]
        public DateTime? CompletionDate { get; set; }
        [ForeignKey("ProjectId")]
        [Display(Name="Project")]
        public int ProjectId { get; set; }
        [ValidateNever]
        public Project Project { get; set; }
    }
}
