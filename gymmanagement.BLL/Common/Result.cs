using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gymmanagement.BLL.Common
{
    public  sealed record Result(bool Success, string? Error = null, ResultKind Kind = ResultKind.Ok)
    {

        public static Result Ok() => new(true);
        public static Result Fail(string error, ResultKind kind = ResultKind.Conflict) => new(false, error, kind);
        public static Result NotFound(string error = "Not found") => new(false, error, ResultKind.NotFound);
        public static Result Validation(string error) => new(false, error, ResultKind.ValidationFailed);
    }
    public enum ResultKind
    {
        Ok,
        NotFound,
        Conflict,            // duplicate email, plan already active, etc.
        ValidationFailed,    // bad input that ModelState should normally have caught
        Forbidden,
    }
}
