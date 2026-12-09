namespace WaxWizard.Helpers
{
    public class IpAddressFromContext
    {
        /*
        
        Return the IP Address from the context passed in. 
        
        */

        public string GetClientIpAddress(HttpContext? httpContext)
        {
            if (httpContext is null) return "UNKNOWN";

            // Try to get the IP address from the "X-Forwarded-For" header (if behind a proxy like NGINX)
            var forwardedHeader = httpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault();
           

            // If there is no "X-Forwarded-For" header, use the remote IP
            if (!string.IsNullOrEmpty(forwardedHeader))
            {
                return forwardedHeader;
            }

            if (httpContext.Connection.RemoteIpAddress?.ToString() == "::1")
            { return "LOCAL HOST"; }
            else
            {
                return httpContext.Connection.RemoteIpAddress?.ToString() ?? "UNKNOWN";
            }
        }

    }
}
