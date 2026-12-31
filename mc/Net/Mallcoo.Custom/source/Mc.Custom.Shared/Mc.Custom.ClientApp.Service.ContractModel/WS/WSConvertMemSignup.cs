using Raven.Rpc.IContractModel;

namespace Mc.Custom.ClientApp.Service.ContractModel.WS
{
    /// <summary>
    /// 武商积点快兑签约返回
    /// </summary>
    public class WSConvertMemSignupResponse : ResponseModel<ConvertMemSignupModel>
    {

    }
    /// <summary>
    /// 返回参数
    /// </summary>
    public class ConvertMemSignupModel
    {
        /// <summary>
        /// 返回编码 0成功
        /// </summary>
        public int errcode { get; set; }
        /// <summary>
        /// 返回文字信息
        /// </summary>
        public string errtext { get; set; }
    }

    /// <summary>
    /// 武商积点快兑签约请求
    /// </summary>
    public class WSConvertMemSignupRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public long UID { get; set; }
        public string GetSearchKey()
        {
            return $"mid:{MallID},uid:{UID}";
        }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string Memberid { get; set; }
    }

}
