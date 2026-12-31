using Mc.Coupon.API.ClientCode;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel
{
    /// <summary>
    /// 接口结果返回
    /// </summary>
    public class APIResponse<T> : ResponseModel<T, ClientCode.APIClientCode>
    {
        /// <summary>
        /// 返回状态
        /// </summary>
        public override APIClientCode Code
        {
            get
            {
                return base.Code;
            }

            set
            {
                base.Code = value;
            }
        }

        /// <summary>
        /// 返回数据
        /// </summary>
        public override T Data
        {
            get
            {
                return base.Data;
            }

            set
            {
                base.Data = value;
            }
        }

        /// <summary>
        /// 返回状态描述
        /// </summary>
        public override string Message
        {
            get
            {
                return base.Message;
            }

            set
            {
                base.Message = value;
            }
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        public APIResponse()
        {
            this.Code = APIClientCode.Success;
            this.Message = this.Code.GetDesc();
        }
    }

    /// <summary>
    /// 接口结果返回
    /// </summary>
    public class APIResponse : ResponseModel<APIClientCode>
    {
        /// <summary>
        /// 返回状态
        /// </summary>
        public override APIClientCode Code
        {
            get
            {
                return base.Code;
            }

            set
            {
                base.Code = value;
            }
        }

        /// <summary>
        /// 返回状态描述
        /// </summary>
        public override string Message
        {
            get
            {
                return base.Message;
            }

            set
            {
                base.Message = value;
            }
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        public APIResponse()
        {
            this.Code = APIClientCode.Success;
            this.Message = this.Code.GetDesc();
        }
    }

    #region 封装接口返回值扩展方法
    /// <summary>
    /// 封装接口返回值扩展方法
    /// </summary>
    public static class APIResponseExtensions
    {
        /// <summary>
        /// 接口返回结果Code赋值
        /// </summary>
        /// <typeparam name="T">返回Data类型</typeparam>
        /// <param name="response">当前返回值</param>
        /// <param name="sResponse">需要赋值过来的返回值</param>
        /// <returns></returns>
        public static APIResponse<T> SetResponse<T>(this APIResponse<T> response, ResponseModel<APIClientCode> sResponse)
        {
            response.Code = sResponse.Code;
            response.Message = sResponse.Message;
            return response;
        }

        /// <summary>
        /// 接口返回结果Code赋值
        /// </summary>
        /// <param name="response">当前返回值</param>
        /// <param name="sResponse">需要赋值过来的返回值</param>
        /// <returns></returns>
        public static APIResponse SetResponse(this APIResponse response, ResponseModel<APIClientCode> sResponse)
        {
            response.Code = sResponse.Code;
            response.Message = sResponse.Message;
            return response;
        }

        /// <summary>
        /// 接口返回结果Code赋值
        /// </summary>
        /// <typeparam name="T">返回Data类型</typeparam>
        /// <param name="response">当前返回值</param>
        /// <param name="code">返回Code</param>
        /// <param name="msg">描述信息</param>
        /// <returns></returns>
        public static APIResponse<T> SetResponse<T>(this APIResponse<T> response, APIClientCode code, string msg = null)
        {
            response.Code = code;
            response.Message = msg != null ? msg : code.GetDesc();
            return response;
        }

        /// <summary>
        /// 接口返回结果Code赋值
        /// </summary>
        /// <param name="response">当前返回值</param>
        /// <param name="code">返回Code</param>
        /// <param name="msg">描述信息</param>
        /// <returns></returns>
        public static APIResponse SetResponse(this APIResponse response, APIClientCode code, string msg = null)
        {
            response.Code = code;
            response.Message = msg != null ? msg : code.GetDesc();
            return response;
        }
    }
    #endregion
}
