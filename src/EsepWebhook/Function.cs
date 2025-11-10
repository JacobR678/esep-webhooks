using System.Text;
using System.Net.Http;
using Amazon.Lambda.Core;
using Newtonsoft.Json;

[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

namespace EsepWebhook;

public class Function
{
    private static readonly HttpClient client = new HttpClient();
    
    public string FunctionHandler(object input, ILambdaContext context)
    {
        try
        {
            context.Logger.LogInformation($"FunctionHandler received: {input}");
            // parse the input JSON github webhook     
            dynamic json = JsonConvert.DeserializeObject<dynamic>(input.ToString());
            
            string issueUrl;
            if (json.body != null)
            {
                
                context.Logger.LogInformation($"Body: {json.body}");
                dynamic body = JsonConvert.DeserializeObject<dynamic>(json.body.ToString());
                issueUrl = body.issue.html_url;
            }
            else
            {
                
                issueUrl = json.issue.html_url;
            }
            
            string payload = $"{{'text':'Issue Created: {issueUrl}'}}";
            
            // pass environment variable avoid hardcoding the Slack URL
            var webRequest = new HttpRequestMessage(HttpMethod.Post, Environment.GetEnvironmentVariable("SLACK_URL"))
            {
                Content = new StringContent(payload, Encoding.UTF8, "application/json")
            };
        
            var response = client.Send(webRequest);
            return "Sent to Slack!";
        }
        catch (Exception ex)
        {
            context.Logger.LogError($"Error: {ex.Message}");
            return "Error: " + ex.Message;
        }
    }
}