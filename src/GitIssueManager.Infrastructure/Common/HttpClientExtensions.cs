using System.Net.Http.Headers;

namespace GitIssueManager.Infrastructure.Common;

public static class HttpClientExtensions
{
    public static void SetAuthorizationHeader(this HttpClient client, string scheme, string token)
    {
        if (string.IsNullOrWhiteSpace(scheme))
            throw new ArgumentException("Scheme cannot be null or empty", nameof(scheme));
        if (string.IsNullOrWhiteSpace(token))
            throw new ArgumentException("Token cannot be null or empty", nameof(token));

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(scheme, token);
    }

    public static void SetAcceptHeader(this HttpClient client, string mediaType)
    {
        if (string.IsNullOrWhiteSpace(mediaType))
            throw new ArgumentException("Media type cannot be null or empty", nameof(mediaType));

        client.DefaultRequestHeaders.Accept.Clear();
        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(mediaType));
    }
}