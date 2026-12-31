using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.MP.Core;
using Mallcoo.LiteApp.MP.Filters;
using Mallcoo.LiteApp.MP.Models;
using Mallcoo.LiteApp.Service;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Mvc;

namespace Mallcoo.LiteApp.MP.Controllers
{

    public class LiveRoomGoodsController : BaseController
    {
        [CheckPermission(LiteAppPermissionList.LiteAppList)]
        public ActionResult List()
        {
            return View();
        }
    }
}