using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Invite.MP.WebSite.Models
{
    public class ResponseModel
    {
        public int Code { get; set; }
        public string Message { get; set; }
        public ResponseModel()
        {
            Code = 1;
        }
    }
    public class ResponseModel<TData> : ResponseModel
    {
        public TData Data { get; set; }
    }

    public class DownloadResponse : ResponseModel<string>
    {
        /// <summary>
        /// 文件名
        /// </summary>
        public string Name { get; set; }
    }
}