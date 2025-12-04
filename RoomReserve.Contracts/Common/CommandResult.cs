namespace RoomReserve.Contracts.Common
{
    public class CommandResult
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public bool IsForbidden { get; set; } = false; // To indicate if the operation was forbidden due to permissions

        public CommandResult(bool isSuccess, string message)
        {
            IsSuccess = isSuccess;
            Message = message;
        }

        public static CommandResult Success(string message = "Operation successful.")
        {
            return new CommandResult(true, message);
        }

        public static CommandResult Failure(string message = "Operation failed.")
        {
            return new CommandResult(false, message);
        }

        public static CommandResult Forbidden(string message = "You do not have permission to perform this action.")
        {
            return new CommandResult(false, message) { IsForbidden = true };
        }
    }
}
