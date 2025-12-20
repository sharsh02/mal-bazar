using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace malBazarLib.Dtos
{
    public class BaseResponseDto
    {
        public BaseResponseDto()
        {
            Code = 0;
            Message = "Success";
        }
        public BaseResponseDto(int code, string message)
        {
            Code = code;
            Message = message;
        }
        public int Code { get; set; }
        public string Message { get; set; }
    }
    public class BaseResponseDto<T> : BaseResponseDto
    {
        public BaseResponseDto() : base() { }

        public BaseResponseDto(T? data) : base()
        {
            Data = data;
        }

        public BaseResponseDto(int code, string message, T? data) : base(code, message)
        {
            Data = data;
        }

        /// <summary>
        /// Response data
        /// </summary>
        public T? Data { get; set; }
    }
}
