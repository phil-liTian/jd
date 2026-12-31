using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models
{
    public class GetAppSecrectIsValidateRequest
    {
        public string AppId { get; set; }

        public string AppSecrect { get; set; }
    }
}