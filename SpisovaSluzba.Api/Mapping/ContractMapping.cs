using SpisovaSluzba.Application.Models;
using SpisovaSluzba.Contract.Responses;

namespace SpisovaSluzba.Api.Mapping
{
    /// <summary>
    /// Class to map objects like Document request/response
    /// </summary>
    public static class ContractMapping
    {
        private const string Some = "some";
        private const string Optional = "optional";

        /// <summary>
        /// Extension method of <see cref="DocumentResponse"/>.
        /// Maps <see cref="Document"/> to <see cref="DocumentResponse"/>.
        /// </summary>
        /// <param name="document">Document object used for maping.</param>
        /// <returns>Remapped DocumentReponse object.</returns>
        public static DocumentResponse MapToResponse(this Document document)
        {
            return new()
            {
                Id = document.Id,
                Tags = document.Tags,
                Data = new Dictionary<string, string>
                {
                    { Some, document.Data.Some },
                    { Optional, document.Data.Optional }
                },
                Format = document.Format.Name
            };
        }
    }
}