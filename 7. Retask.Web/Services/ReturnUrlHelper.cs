namespace Retask.Web.Services;

public static class ReturnUrlHelper
{
    public static string Normalize(string? returnUrl)
    {
        if (string.IsNullOrWhiteSpace(returnUrl) || !returnUrl.StartsWith('/'))
        {
            return "/";
        }

        if (returnUrl.StartsWith("//") || returnUrl.StartsWith("/\\"))
        {
            return "/";
        }

        return returnUrl;
    }
}
