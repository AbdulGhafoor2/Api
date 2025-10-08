namespace Api.Dtos
{
    public class GbcRequest
    {
      //  public string VocServerOpId { get; set; }
        public string UserCodeOrName { get; set; }
        public string LockNameOrSerialNumber { get; set; }
        public int LastCloseSeal { get; set; }
    }

    public class GbcResponse
    {
        public string BatteryCombo { get; set; }
        public string Status { get; set; }
        public string ErrorCode { get; set; }
        //public string UserId { get; set; }
        //public string UserName { get; set; }
        //public string UserCode { get; set; }
        //public string UserDescription { get; set; }
        //public string UserInformation { get; set; }
        //public int UserState { get; set; }

        //In case of error
        //public string Error { get; set; }
        //public string ErrorCode { get; set; }
        //public string ParameterName { get; set; }
        //public string ParameterValue { get; set; }
        //public string Reason { get; set; }
        //public string Message { get; set; }
    }
}