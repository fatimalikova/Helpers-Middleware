using WebApplication1.Models;

namespace WebApplication1.Helpers
{
    public class ResponseModelHelper
    {
        //400, 404, 409, success, error
        public static ResponceModel<T> SuccessStatic<T>(T data)
        {
            return new ResponceModel<T>
            {
                Success = true,
                Data = data,
                Errors = new List<string>()
            };
        }

        public static ResponceModel<T> BadRequestStatic<T>(string error)
        {
            return new ResponceModel<T>
            {
                Success = false,
                Data = default,
                Errors = new List<string>
                {
                    error
                }
            };
        }

        public static ResponceModel<T> NotFoundStatic<T>(string error)
        {
            return new ResponceModel<T>
            {
                Success = false,
                Data = default,
                Errors = new List<string>
                {
                    error
                }
            };
        }

        public static ResponceModel<T> ConflictStatic<T>(string error)
        {
            return new ResponceModel<T>
            {
                Success = false,
                Data = default,
                Errors = new List<string>
                {
                    error
                }
            };
        }

        public static ResponceModel<T> ErrorStatic<T>(string error)
        {
            return new ResponceModel<T>
            {
                Success = false,
                Data = default,
                Errors = new List<string>
                {
                    error
                }
            };
        }
    }
}