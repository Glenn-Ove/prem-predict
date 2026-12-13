namespace PremPredict.Api.Common
{
    public class ServiceResult<T>
    {
        public bool Success { get; set; }
        public string? ErrorCode { get; set; }
        public T? Data { get; set; }
    }
}