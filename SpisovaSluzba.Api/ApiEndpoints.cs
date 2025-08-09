
namespace SpisovaSluzba.Api
{
    public static class ApiEndpoints
    {
        public static class Documents
        {
            private const string Base = "documents";

            public const string Create = Base;
            public const string Get = $"{Base}/{{id}}";
            public const string Update = $"{Base}/{{id}}";
        }
    }
}