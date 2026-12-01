namespace Ordemix.Web.Http;

public sealed record ResponseEnvelope<T>(bool Success, string Message, T? Data);
