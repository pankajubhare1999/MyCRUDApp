using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UserProject.Model
{
    public class UserModel
    {
        [Key]
        public int ID { get; set; }
        [Required]
        [MinLength(2)]
        [MaxLength(100)]
        public string? userName { get; set; }
        public int userAge { get; set; }
        public string userGender { get; set; }
    }
}
