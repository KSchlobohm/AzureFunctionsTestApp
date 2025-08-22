namespace MyFunctionApp.Services
{
    public class MyService : IMyService
    {
        public string GetGreeting(string name)
        {
            return $"Hello {name} how are you today?";
        }
    }
}