using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Mc.Custom.MP.WebSite.Models
{
    public class ResponseModel
    {
        private int _Code;
        public int Code { get { return _Code; } set { _Code = value; _Success = value == 1; } }
        private bool _Success;
        public bool Success { get { return _Success; } set { _Success = value; _Code = value ? 1 : 0; } }
        public string Message { get; set; }
        public ResponseModel()
        {
            Code = 1;
        }

        public static ResponseModel SuccessResponse
        {
            get
            {
                return new ResponseModel() { Code = 1 };
            }
        }
        public static ResponseModel FailResponse(string message, int code = 0)
        {
            return new ResponseModel()
            {
                Code = code,
                Message = message,
            };
        }

        /// <summary>
        /// 参数错误
        /// </summary>
        public static ResponseModel ParamErrorResponse
        {
            get
            {
                return new ResponseModel() { Code = 2, Message = "参数错误" };
            }
        }

        /// <summary>
        /// 无操作权限
        /// </summary>
        public static ResponseModel PermissionErrorResponse
        {
            get
            {
                return new ResponseModel() { Code = 3, Message = "无操作权限" };
            }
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