using Mallcoo.LiteApp.Code;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Service.ContractModel
{
    /// <summary>
    /// 接口结果返回
    /// </summary>
    public class APIResponse<T> : ResponseModel<T, ApiReponseCode>
    {
        /// <summary>
        /// 返回状态
        /// </summary>
        public override ApiReponseCode Code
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
            this.Code = ApiReponseCode.Success;
            this.Message = this.Code.GetDesc();
        }

        /// <summary>
        /// 错误响应
        /// </summary>
        /// <param name="code"></param>
        /// <param name="des"></param>
        /// <returns></returns>
        public static APIResponse<T> Error(ApiReponseCode code, string des)
        {
            return new APIResponse<T>
            {
                Code = code,
                Message = des,
            };
        }

        /// <summary>
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static APIResponse<T> Success(T data)
        {
            return new APIResponse<T>
            {
                Code = ApiReponseCode.Success,
                Message = "成功",
                Data = data
            };
        }
    }

    /// <summary>
    /// 接口结果返回
    /// </summary>
    public class APIResponse : ResponseModel<ApiReponseCode>
    {
        /// <summary>
        /// 返回状态
        /// </summary>
        public override ApiReponseCode Code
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
            this.Code = ApiReponseCode.Success;
            this.Message = this.Code.GetDesc();
        }
    }
}
