using System.ComponentModel.DataAnnotations;
using TH1LTW.Models;

namespace TH1LTW.Models
{
    public class StudentCreateModel
    {
        // Copy các thuộc tính bạn cần từ Student
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public Branch Branch { get; set; }
        public Gender Gender { get; set; }
        public bool IsRegular { get; set; }
        public DateTime DateOfBorth { get; set; }
        public string Address { get; set; }

        [Display(Name = "Ảnh đại diện")]
        public IFormFile? AvatarFile { get; set; }
    }
}