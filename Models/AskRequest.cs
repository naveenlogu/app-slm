namespace app_slm.Models
{
    public class AskRequest
    {
        public string Prompt { get; set; } = string.Empty;
    }

    public class AskResponse
    {
        public string Answer { get; set; } = string.Empty;
    }
}
