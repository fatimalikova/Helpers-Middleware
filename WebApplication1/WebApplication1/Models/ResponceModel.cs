namespace WebApplication1.Models
{
    public class ResponceModel<T>
    {
        public bool Success { get; set; }
        public List<string> Errors { get; set; }
        public T Data { get; set; }
    }
}
