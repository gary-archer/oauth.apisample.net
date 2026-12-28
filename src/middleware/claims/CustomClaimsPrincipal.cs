namespace FinalApi.Middleware.Claims
{
    using System.Security.Claims;

    /*
     * Contains JWT claims from the access token and extra values from a secondary user record
     * Provides a convenient object to inject into business logic, to make all user attributes available
     */
    public class CustomClaimsPrincipal : ClaimsPrincipal
    {
        public CustomClaimsPrincipal(JwtClaims jwtClaims, ExtraAuthorizationData extraData, ClaimsIdentity identity)
            : base(identity)
        {
            this.Jwt = jwtClaims;
            this.ExtraData = extraData;
        }

        public JwtClaims Jwt { get; private set; }

        public ExtraAuthorizationData ExtraData { get; private set; }
    }
}
