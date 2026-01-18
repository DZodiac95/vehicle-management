namespace VehiclesManagement.Contract.Responses
{
    public class AuthResponse
    {
        public string AccessToken { get; set; }
        public DateTime ExpiresAt { get; set; }

        public AuthResponse() { }

        public AuthResponse(string accessToken, DateTime expires) {
            AccessToken = accessToken;
            ExpiresAt = expires;
        }
    }
}
