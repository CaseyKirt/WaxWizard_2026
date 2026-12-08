using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using WaxWizard.Models;
 
namespace WaxWizard.Repository
{
    public class MailChimpRepository
    {
   

            // The key comes from configuration (user secrets in development, host settings in production), never from code.
            private readonly string? apiKey;
            private static readonly string listId = "d4aff06129"; // Faster than fast newsletter

            public MailChimpRepository(IConfiguration configuration) => apiKey = configuration["MailChimp:ApiKey"];


            public async Task<Boolean> MailChimpAdd(MailChimpNewsletterModel signUpRequest)
            {
                bool retval = false;

                // No key configured: the sign-up cannot work, so fail instead of calling Mailchimp.
                if (string.IsNullOrWhiteSpace(apiKey)) return retval;

                var client = new HttpClient();

                // Set the request URL
                var url = $"https://us17.api.mailchimp.com/3.0/lists/{listId}/members";

                // Enable TLS 1.2
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                // Set up authentication (API key in basic auth format)
                var authenticationString = $"anystring:{apiKey}";
                var base64EncodedAuthenticationString = Convert.ToBase64String(Encoding.ASCII.GetBytes(authenticationString));

                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", base64EncodedAuthenticationString);

                // Create the new member data (email address and status)
                var memberData = new
                {
                    email_address = signUpRequest.EmailAddress,
                    status = "subscribed",

                    merge_fields = new
                    {
                        FNAME = signUpRequest.FirstName,
                        LNAME = signUpRequest.LastName
                    }

                };

                // Convert member data to JSON
                var jsonContent = new StringContent(JsonSerializer.Serialize(memberData), Encoding.UTF8, "application/json");

                // Send the POST request to add the member
                var response = await client.PostAsync(url, jsonContent);

                // Check response and output result
                if (response.IsSuccessStatusCode)
                {
                    retval = true;
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();

                    retval = false;
                }
                return retval;
            }
      



    }
}
