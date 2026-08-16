using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Labs.Models
{
    //Annotation tự viết để validate khoảng ngày, có cả server-side (IsValid)
    //lẫn client-side (IClientModelValidator) — dùng rule JS riêng tên "daterange"
    //(không đụng vào rule "range" mặc định đang dùng cho Score) và luôn so sánh
    //bằng định dạng ISO yyyy-MM-dd khớp với <input type="date">, tránh lỗi
    //so sánh sai định dạng của RangeAttribute mặc định.
    public class DateRangeAttribute : ValidationAttribute, IClientModelValidator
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

        public void AddValidation(ClientModelValidationContext context)
        {
            var message = ErrorMessage ?? $"Giá trị phải trong khoảng {_min:yyyy-MM-dd} - {_max:yyyy-MM-dd}";
            context.Attributes["data-val"] = "true";
            context.Attributes["data-val-daterange"] = message;
            context.Attributes["data-val-daterange-min"] = _min.ToString("yyyy-MM-dd");
            context.Attributes["data-val-daterange-max"] = _max.ToString("yyyy-MM-dd");
        }
    }
}
