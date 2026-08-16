using System.ComponentModel.DataAnnotations;

namespace Labs.Models
{
    public class Student : IValidatableObject
    {
        public int Id { get; set; }//Mã sinh viên

        [Required(ErrorMessage = "Họ tên không được để trống")]
        [StringLength(100, MinimumLength = 4, ErrorMessage = "Họ tên phải từ 4 đến 100 ký tự")]
        [Display(Name = "Họ tên")]
        public string? Name { get; set; } //Họ tên

        [Required(ErrorMessage = "Email bắt buộc phải được nhập")]
        [RegularExpression(@"^[A-Za-z0-9._%+-]+@gmail\.com$", ErrorMessage = "Email phải có đuôi @gmail.com")]
        [Display(Name = "Email")]
        public string? Email { get; set; } //Email

        [Required(ErrorMessage = "Mật khẩu không được để trống")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z0-9]).{8,}$",
            ErrorMessage = "Mật khẩu phải từ 8 ký tự trở lên, gồm chữ hoa, chữ thường, chữ số và ký tự đặc biệt")]
        [DataType(DataType.Password)]
        [Display(Name = "Mật khẩu")]
        public string? Password { get; set; }//Mật khẩu

        [Required(ErrorMessage = "Vui lòng chọn ngành học")]
        [Display(Name = "Ngành học")]
        public Branch? Branch { get; set; }//Ngành học

        [Required(ErrorMessage = "Vui lòng chọn giới tính")]
        [Display(Name = "Giới tính")]
        public Gender? Gender { get; set; }//Giới tính

        [Display(Name = "Hệ đào tạo")]
        public bool IsRegular { get; set; }//Hệ: true-chính quy, false-phi chính quy

        [Required(ErrorMessage = "Địa chỉ không được để trống")]
        [DataType(DataType.MultilineText)]
        [Display(Name = "Địa chỉ")]
        public string? Address { get; set; }//Địa chỉ

        [Required(ErrorMessage = "Vui lòng nhập ngày sinh")]
        [DataType(DataType.Date)]
        [Display(Name = "Ngày sinh")]
        public DateTime DateOfBorth { get; set; }//Ngày sinh

        [Required(ErrorMessage = "Điểm không được để trống")]
        [Range(0.0, 10.0, ErrorMessage = "Điểm phải trong khoảng 0.0 đến 10.0")]
        [Display(Name = "Điểm")]
        public double Score { get; set; }//Điểm

        public string? AvatarUrl { get; set; }//Đường dẫn ảnh đại diện

        //Validate khoảng ngày sinh ở server (tránh lỗi so sánh chuỗi ngày của jQuery Validate
        //khi dùng [Range(typeof(DateTime), ...)] kết hợp <input type="date">)
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var min = new DateTime(1963, 1, 1);
            var max = new DateTime(2005, 12, 31);
            if (DateOfBorth < min || DateOfBorth > max)
            {
                yield return new ValidationResult(
                    "Ngày sinh phải trong khoảng 1/1/1963 - 31/12/2005",
                    new[] { nameof(DateOfBorth) });
            }
        }
    }
}
