using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OuterApi.Models.OpenAPI
{
    public class OpenAPIAppConfig
    {
        public string AppID { get; set; }
        public string PublicKey { get; set; }
        public string PrivateKey { get; set; }
    }
}