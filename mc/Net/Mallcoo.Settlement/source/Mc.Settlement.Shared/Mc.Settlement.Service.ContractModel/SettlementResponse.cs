using Raven.Rpc.IContractModel;

namespace Mc.Settlement.Service.ContractModel
{
    /// <summary>
    /// 结算中心响应类
    /// </summary>
    public class SettlementResponse : ResponseModel<int>
    {
        /// <summary>
        /// 错误内容
        /// </summary>
        public override string Message { get; set; }


        /// <summary>
        /// 成功构造函数
        /// </summary>
        /// <param name="code"></param>
        /// <param name="des"></param>
        public SettlementResponse(int code = 1, string des = "")
        {
            this.Code = code;
            Message = des;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="msg"></param>
        /// <returns></returns>
        public static SettlementResponse Error(string msg)
        {
            return new SettlementResponse(-1, msg);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="code"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public static SettlementResponse Error(int code, string msg)
        {
            return new SettlementResponse(code, msg);
        }

    }


    /// <summary>
    /// 结算中心接口响应
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class SettlementResponse<T> : ResponseModel<T, int>
    {

        /// <summary>
        /// 无参构造
        /// </summary>
        public SettlementResponse() : base()
        {
        }

        /// <summary>
        /// 成功响应
        /// </summary>
        /// <param name="t"></param>
        /// <param name="code"></param>
        /// <param name="des"></param>
        public SettlementResponse(T t, int code = 1, string des = "")
        {
            Data = t;
            Code = code;
            Message = des;
        }

        /// <summary>
        /// 错误响应
        /// </summary>
        /// <param name="code"></param>
        /// <param name="des"></param>
        /// <returns></returns>
        public static SettlementResponse<T> Error(int code, string des)
        {
            return new SettlementResponse<T>
            {
                Code = code,
                Message = des,
            };
        }

        /// <summary>
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static SettlementResponse<T> Success(T data)
        {
            return new SettlementResponse<T>
            {
                Code = 1,
                Message = "成功",
                Data = data
            };
        }
    }
}
