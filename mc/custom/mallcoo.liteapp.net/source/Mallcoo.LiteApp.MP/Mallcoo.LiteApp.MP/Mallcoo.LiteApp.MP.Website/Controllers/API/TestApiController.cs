using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.MP.Controllers
{
    public class TestApiController : BasicApiController
    {
        // GET: Api/TestApi
        public object GetInfo()
        {
            return new { info = "liteapp mpwebsite data api ver1.0" };
        }

    }
}