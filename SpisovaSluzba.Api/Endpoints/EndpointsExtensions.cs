using SpisovaSluzba.Api.Endpoints.Documents;

namespace SpisovaSluzba.Api.Endpoints
{
    /// <summary>
    /// Class to extend endpoint of this application.
    /// </summary>
    public static class EndpointsExtensions
    {
        /// <summary>
        /// Adds enpoints to Get, Post and Put Documents.
        /// </summary>
        /// <param name="app">Endpoint route builder.</param>
        /// <returns>Enhanced endpoint route builder.</returns>
        public static IEndpointRouteBuilder MapApiEndpoints(this IEndpointRouteBuilder app)
        {
            app.MapCreateDocument();
            app.MapGetDocument();
            app.MapUpdateDocument();

            return app;
        }
    }
}
