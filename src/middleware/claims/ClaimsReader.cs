namespace FinalApi.Middleware.Claims
{
    using FinalApi.Middleware.Errors;

    /*
     * A simple utility class to read claim values safely
     */
    public static class ClaimsReader
    {
        /*
         * Return a mandatory string claim
         */
        public static string GetStringClaim(JwtClaims claims, string name, bool required = true)
        {
            var claim = claims.Payload[name]?.GetValue<string>();
            if (claim == null)
            {
                if (required)
                {
                    throw ErrorUtils.FromMissingClaim(name);
                }
                else
                {
                    return string.Empty;
                }
            }

            return claim;
        }

        /*
         * All API requests after a user authenticates use written to API logs with the same session ID
         */
        public static string GetSessionId(JwtClaims claims)
        {
            string[] claimNames = ["delegation_id", "delegationId", "sid"];
            foreach (var claimName in claimNames)
            {
                var value = ClaimsReader.GetStringClaim(claims, claimName, false);
                if (!string.IsNullOrEmpty(value))
                {
                    return value;
                }
            }

            return string.Empty;
        }

        /*
         * Return a mandatory integer claim
         */
        public static int GetIntegerClaim(JwtClaims claims, string name, bool required = true)
        {
            var claim = claims.Payload[name]?.GetValue<int>();
            if (claim == null)
            {
                if (required)
                {
                    throw ErrorUtils.FromMissingClaim(name);
                }
                else
                {
                    return 0;
                }
            }

            return claim.Value;
        }
    }
}
