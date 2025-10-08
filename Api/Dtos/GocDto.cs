namespace Api.Dtos
{
    public class GocRequest
    {
      //  public string VocServerOpId { get; set; }
        public string UserCodeOrName { get; set; }
        public string LockNameOrSerialNumber { get; set; }
        public int OpeningMode { get; set; }
        public int RequestComb { get; set; }

        // Optional parameters
      
        //public string RandomUserCode { get; set; }
        //public string UserCodeOrName2 { get; set; }
        //public string RandomUserCode2 { get; set; }
    }

    public class GocResponse
    {
        public string OpeningCode { get; set; }
        public string Command { get; set; }
        public string Status { get; set; }
        // Error details
        public string ErrorCode { get; set; }
        //public string ParameterName { get; set; }
        //public string Reason { get; set; }
        //public string ParameterValue { get; set; }
        
        //public string Message { get; set; }
      //  public string Error { get; set; }
       // public string StatusCode { get; set; }
    }
}
