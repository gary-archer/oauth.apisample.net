namespace FinalApi.Middleware.OAuth
{
    using System;
    using System.Security.Claims;
    using System.Security.Cryptography;
    using System.Text;
    using System.Threading.Tasks;
    using FinalApi.Middleware.Claims;
    using FinalApi.Middleware.Errors;
    using Microsoft.AspNetCore.Http;

    /*
     * A class to create the claims principal at the start of every API request
     */
    public sealed class OAuthFilter
    {
        private readonly AuthorizationCache cache;
        private readonly AccessTokenValidator accessTokenValidator;
        private readonly ExtraAuthorizationDataProvider authorizationDataProvider;

        public OAuthFilter(
            AuthorizationCache cache,
            AccessTokenValidator accessTokenValidator,
            ExtraAuthorizationDataProvider authorizationDataProvider)
        {
            this.cache = cache;
            this.accessTokenValidator = accessTokenValidator;
            this.authorizationDataProvider = authorizationDataProvider;
        }

        /*
         * Validate the OAuth access token and then look up other values
         */
        public async Task<CustomClaimsPrincipal> ExecuteAsync(HttpRequest request)
        {
            // First read the access token
            var accessToken = BearerToken.Read(request);
            if (string.IsNullOrWhiteSpace(accessToken))
            {
                throw ErrorFactory.CreateClient401Error("No access token was received in the bearer header");
            }

            // Validate the JWT access token on every API request, in a zero trust manner
            var jwtClaims = await this.accessTokenValidator.ValidateTokenAsync(accessToken);

            // Look up cached authorization values
            var accessTokenHash = this.Sha256(accessToken);
            var extraData = await this.cache.GetUserAttributesAsync(accessTokenHash);
            if (extraData != null)
            {
                return this.CreateClaimsPrincipal(jwtClaims, extraData);
            }

            // On the first request with a particular access token, look up extra authorization values
            extraData = await this.authorizationDataProvider.GetAsync(jwtClaims, request.HttpContext.RequestServices);
            var exp = ClaimsReader.GetIntegerClaim(jwtClaims, ClaimNames.Exp);
            await this.cache.SetUserAttributesAsync(accessTokenHash, extraData, exp);

            // Return a useful claims principal for the API's authorization logic
            return this.CreateClaimsPrincipal(jwtClaims, extraData);
        }

        /*
         * Get the hash of an input string
         */
        private string Sha256(string input)
        {
            using (var sha = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(input);
                var hash = sha.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }

        /*
         * This API uses an object based .NET claims principal instead of string claims
         */
        private CustomClaimsPrincipal CreateClaimsPrincipal(JwtClaims jwtClaims, ExtraAuthorizationData extraData)
        {
            var identity = new ClaimsIdentity("Bearer", ClaimNames.Subject, null);
            return new CustomClaimsPrincipal(jwtClaims, extraData, identity);
        }
    }
}
