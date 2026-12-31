using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Open.Business.Model.Customs
{
    /// <summary>
    /// 海关通知返回结果
    /// </summary>
    [DataContract]
    public class CustomsResult
    {
        /// <summary>
        /// 状态代号。10000为正常调用值。
        /// </summary>
        [DataMember(Name = "code")]
        public string Code { get; set; }

        /// <summary>
        /// 异常信息，正常时为空值
        /// </summary>
        [DataMember(Name = "message")]
        public string Message { get; set; }

        /// <summary>
        /// 系统响应时间
        /// </summary>
        [DataMember(Name = "serviceTime")]
        public long ServiceTime { get; set; }

        public CustomsResult()
        {
        }

        public CustomsResult(string code, string message)
        {
            Code = code;
            Message = message;
            ServiceTime = TimeStampHelper.GetNowTimeStamp();
        }

        /// <summary>
        /// 成功
        /// </summary>
        /// <returns></returns>
        public static CustomsResult Success(string msg="") {
            return new CustomsResult("10000", msg);
        }

        /// <summary>
        /// 失败
        /// </summary>
        /// <param name="msg"></param>
        /// <returns></returns>
        public static CustomsResult Fail(string code= "20000", string msg="") {
            return new CustomsResult(code, msg);
        }
    }
}
