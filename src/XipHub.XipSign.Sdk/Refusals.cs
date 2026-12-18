using XipHub.XipSign.Sdk.Client;
using XipHub.XipSign.Sdk.Model;

namespace XipHub.XipSign.Sdk
{
    /// <summary>What the API said when it refused a call.</summary>
    public static class Refusals
    {
        /// <summary>
        /// Reads what the API said when it refused a call: its code, message and details, or null
        /// where the error is not a refusal of the API's.
        /// </summary>
        /// <param name="thrown">What a call threw.</param>
        public static ApiErrorObject Refusal(this ApiException thrown)
        {
            return thrown.ErrorContent is string body ? Read(body) : null;
        }

        // What an answer that wasn't a success is thrown as. An error keeps a refusal of the API's
        // and nothing of any other answer, which may hold an address or a key, whoever sent it, and
        // no message quotes a body.
        internal static ApiException Thrown(string method, IApiResponse response)
        {
            var status = (int)response.StatusCode;
            return Read(response.RawContent) == null
                ? new ApiException(status, Messages.AnswerUnreadable)
                : new ApiException(
                    status, "Error calling " + method + ": " + status, response.RawContent, response.Headers);
        }

        // The refusal a body holds, by the model of the document's schema of one, or null: a body of
        // another shape, or one without a member the model can't be without, is no refusal.
        private static ApiErrorObject Read(string body)
        {
            return Json.Read<ApiError>(body)?.Error;
        }
    }
}
