using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Routing;

namespace Mc.Mall.ClientApp.WebSite.Handler
{
    public class Mp_Verify_Route_Handler : IRouteHandler
    {
        IHttpHandler IRouteHandler.GetHttpHandler(RequestContext requestContext)
        {
            return new Mp_Verify_Handler(requestContext);
        }
    }


    internal class Mp_Verify_Handler : IHttpHandler
    {
        protected RequestContext RequestContext { get; set; }
        public Mp_Verify_Handler(RequestContext context)
        {
            this.RequestContext = context;
        }

        public void ProcessRequest(HttpContext context)
        {
            var id = RequestContext.RouteData.Values["id"].ToString();
            context.Response.ContentType = "html/text";
            context.Response.Write(id);
        }
        public bool IsReusable
        {
            get { return true; }
        }
    }
}