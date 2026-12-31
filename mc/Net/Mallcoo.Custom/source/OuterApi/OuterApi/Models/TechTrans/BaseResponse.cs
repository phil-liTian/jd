using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OuterApi.Models.TechTrans
{
    public class BaseResponse : ResponseModel
    {
        public BaseResponseHeader Header { get; set; }
        public bool success { get; set; } = false;
    }
    public class BaseResponse<T> : BaseResponse
    {
        public T Data { get; set; }
    }
    public class BaseResponseHeader
    {
        public string errcode { get; set; }
        public string exbox { get; set; }
        public int count { get; set; }
        public string errmsg { get; set; }
    }
}