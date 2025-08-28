using System.Text;
namespace StudyAbroad.Notifications.Slack
{
    public class SlackService
    {
        private readonly HttpClient _httpClient;
       
        public SlackService()
        {
            _httpClient = new HttpClient();
        }

        public async Task SendRegisterUserInfo(string message)
        {
            var uri = $"https://hooks.slack.com/services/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";

            var payload = new
            {
                text = message
            };

            var jsonPayload = Newtonsoft.Json.JsonConvert.SerializeObject(payload);
            var httpContent = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(uri, httpContent);
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Failed to send message to Slack. Status code: {response.StatusCode}");
            }
        }

    }
}
