using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using Microsoft.AspNetCore.Mvc;



public static class UrlExtensions
{
    //URL Helper to return webresource.axd link to embedded resources in an assembly
    public static string WebResource(this IUrlHelper urlHelper, Type type, string resourcePath)
    {
        //Create page in order to use ClientScript. Razor Views do no have access to Page otherwise this could be done in the View itself.
        // Page and ClientScript are not available in ASP.NET Core (Web Forms is not supported).
        throw new NotSupportedException("WebResource is not supported in ASP.NET Core.");
    }
}
