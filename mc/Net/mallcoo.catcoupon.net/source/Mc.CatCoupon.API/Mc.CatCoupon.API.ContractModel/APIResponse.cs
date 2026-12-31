using Mc.CatCoupon.API.ClientCode;
using Raven.Rpc.IContractModel;

namespace Mc.CatCoupon.API.ContractModel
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

        /// <summary>
        /// 成功方法
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static APIResponse<T> Success(T data)
        {
            APIResponse<T> response = new APIResponse<T>();
            response.Code = APIClientCode.Success;
            response.Message = APIClientCode.Success.GetDesc();
            response.Data = data;
            return response;
        }

        /// <summary>
        /// 成功方法
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static APIResponse<T> Error(APIClientCode code,string message)
        {
            APIResponse<T> response = new APIResponse<T>();
            response.Code = code;
            response.Message = message;
            return response;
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

        /// <summary>
        /// 成功方法
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static APIResponse Success()
        {
            APIResponse response = new APIResponse();
            response.Code = APIClientCode.Success;
            response.Message = APIClientCode.Success.GetDesc();
            return response;
        }

    }
}
