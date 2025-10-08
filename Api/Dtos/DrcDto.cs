namespace Api.Dtos
{
    public class DrcRequest
    {
        //public string VocServerOpId { get; set; }
        public string UserCodeOrName { get; set; }
        public string LockNameOrSerialNumber { get; set; }
        public int RequestComb { get; set; }
    }
    public class DrcResponse
    {

        public string Command { get; set; }
        public string Status { get; set; }
        public string ErrorCode { get; set; }
        // public string ConfLockClosed { get; set; }
        // public string InfoStatus { get; set; }
        // public string InfoDuress { get; set; }
        // public string InfoBattery { get; set; }
        public string ParameterName { get; set; }
        public string Reason { get; set; }
        public string ParameterValue { get; set; }
        public string Message { get; set; }
    }

}
