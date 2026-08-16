using System.ComponentModel.DataAnnotations;

namespace Labs.Models
{
    //Annotation tự viết để validate khoảng ngày ở server.
    //Không implement IClientModelValidator nên không sinh rule phía client,
    //nhờ đó tránh được lỗi so sánh chuỗi ngày của jQuery Validate khi dùng
    //RangeAttribute mặc định kết hợp <input type="date">.
    public class DateRangeAttribute : ValidationAttribute
    {
        private readonly DateTime _min;
        private readonly DateTime _max;

        public DateRangeAttribute(string min, string max)
        {
            _min = DateTime.Parse(min);
            _max = DateTime.Parse(max);
        }

        public override bool IsValid(object? value)
        {
            return value is DateTime date && date >= _min && date <= _max;
        }
    }
}
