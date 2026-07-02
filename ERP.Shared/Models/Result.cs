using System;
using System.Collections.Generic;

namespace ERP.Shared.Models
{
    public class Result
    {
        public bool Succeeded { get; set; }
        public string Message { get; set; }
        public List<string> Errors { get; set; } = new List<string>();

        public static Result Success(string message = "") => new Result { Succeeded = true, Message = message };
        public static Result Failure(string error, string message = "") => new Result { Succeeded = false, Message = message, Errors = new List<string> { error } };
        public static Result Failure(List<string> errors, string message = "") => new Result { Succeeded = false, Message = message, Errors = errors };
    }

    public class Result<T> : Result
    {
        public T Data { get; set; }

        public static Result<T> Success(T data, string message = "") => new Result<T> { Succeeded = true, Message = message, Data = data };
        public new static Result<T> Failure(string error, string message = "") => new Result<T> { Succeeded = false, Message = message, Errors = new List<string> { error } };
        public new static Result<T> Failure(List<string> errors, string message = "") => new Result<T> { Succeeded = false, Message = message, Errors = errors };
    }
}
