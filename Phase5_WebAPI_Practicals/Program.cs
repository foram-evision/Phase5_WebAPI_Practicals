using System;

namespace Phase5_WebAPI_Practicals
{
    internal class Program
    {
        static void Main(string[] args)
        {
            RestVsSoap.Run();
            HttpVerbsPractice.Run();
            ApiVersioning.Run();
            AuthenticationAuthorization.Run();
            JwtTokenDemo.Run();
            OpenIdOAuthDemo.Run();
            CachingLocalization.Run();
            HealthCheckDemo.Run();
            SwaggerPostmanDemo.Run();

            Console.ReadLine();
        }
    }
}