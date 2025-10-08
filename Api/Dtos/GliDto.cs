using Microsoft.AspNetCore.Mvc;

namespace Api.Dtos
{
    public class GliRequest
    {
        // public string VocServerOpId { get; set; }
        public string UserCodeOrName { get; set; }
        public string LockNameOrSerialNumber { get; set; }
    }

    // Response DTO
    public class GliResponse
    {
        public string LockCode { get; set; }
        public string LockDescription1 { get; set; }
        public string LockDescription2 { get; set; }
        public string LockLocation { get; set; }
        public string LockMode { get; set; }
        public string LockState { get; set; }
        public string LockGroupName { get; set; }
        public string LockGroupState { get; set; }
        public string Command { get; set; }
        public string Status { get; set; }
        public string ErrorCode { get; set; }

        // Error fields
        //public string ErrorCode { get; set; }
        //public string ParameterName { get; set; }
        //public string ParameterValue { get; set; }
        //public string Reason { get; set; }
        //public string Error { get; set; }
        //public string Message { get; set; }
        //public string StatusCode { get; set; }



    }
}
