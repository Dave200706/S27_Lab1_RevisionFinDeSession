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
        [StringLength(64, MinimumLength =4)]
        public string Name { get; set; }
        [MinLength(10)]
        [MaxLength(1024)]
        public string Comments { get; set; }
        public DateTime? CompletionDate { get; set; }
        [ForeignKey("ProjectId")]
        public int ProjectId { get; set; }
        [ValidateNever]
        public Project Project { get; set; }
    }
}
