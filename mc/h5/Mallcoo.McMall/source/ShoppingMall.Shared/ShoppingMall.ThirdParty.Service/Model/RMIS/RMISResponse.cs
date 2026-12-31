using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using ShoppingMall.ThirdParty.Service.Model.RMIS.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Model.RMIS
{
    /// <summary>
    /// 返回DTO基类
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    public class RMISResponse<TData> : RMIS_BaseResponseModel
    {
        /// <summary>
        /// 构造函数，默认成功
        /// </summary>
        public RMISResponse()
        {
            //默认为成功
            Code = "1";
        }
        /// <summary>
        /// 设置异常
        /// </summary>
        /// <param name="ex"></param>
        public void SetException(Exception ex)
        {
            this.Code = "-1";
            this.Message = ex.Message;
        }
        /// <summary>
        /// 状态码
        /// </summary>
        public string Code
        {
            get { return code; }
            set
            {
                code = value;
            }
        }
        private string code;

        /// <summary>
        /// 泛型Data
        /// </summary>
        public TData ObjectData { get; set; }

        /// <summary>
        /// 状态描述
        /// </summary>
        public string Message { get; set; }


        private const string REPETITION_KEY = "存在重复数据";
        public bool IsSuccess
        {
            get
            {
                if (this.code == "1")
                {
                    return true;
                }
                //因为昂捷对重复提交没有单独判断，只能根据Message中的中文描述来处理（跟昂捷确认过）
                if (this.Message.Contains(REPETITION_KEY))
                {
                    return true;
                }
                return false;
            }
        }

        /// <summary>
        /// 设置response基础返回信息
        /// </summary>
        /// <param name="code">状态码</param>
        /// <param name="msg">状态码描述</param>
        /// <returns></returns>
        public static RMISResponse<TData> SetBase(string code, string msg)
        {
            return new RMISResponse<TData>
            {
                Code = code,
                Message = msg
            };
        }
    }
}
