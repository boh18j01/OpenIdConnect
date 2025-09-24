using Newtonsoft.Json.Linq;

namespace uebungJWT
{
    public class JwtHelper
    {

        const string openIdConfigSuffix = ".well-known/openid-configuration";
        private readonly string authorityUrl;
        public JwtHelper(string authorityUrl)
        {
            this.authorityUrl = authorityUrl;
        }

        public async Task<string> GetKeysJson()
        {
            var client = new HttpClient();
            var openIdConfigJson = await (await client.GetAsync($"{authorityUrl}/{openIdConfigSuffix}")).Content.ReadAsStringAsync();
            JObject openIdConfig = JObject.Parse(openIdConfigJson);
            var jwksUri= openIdConfig["jwks_uri"]?.ToString();
            var response = await client.GetAsync(jwksUri);
            return await response.Content.ReadAsStringAsync();
        }
    }
}
