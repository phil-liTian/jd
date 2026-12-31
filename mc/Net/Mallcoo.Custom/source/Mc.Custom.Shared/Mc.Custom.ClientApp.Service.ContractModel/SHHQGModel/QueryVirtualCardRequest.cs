using Raven.Rpc.IContractModel;
using System.Collections.Generic;

namespace Mc.Custom.ClientApp.Service.ContractModel.SHHQGModel
{
    /// <summary>
    /// 查询银联储值卡Request
    /// </summary>
    public class QueryVirtualCardRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 猫ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 银联储值卡卡号
        /// </summary>
        public string CardCode { get; set; }
        /// <summary>
        /// 请求流水号
        /// </summary>
        public string TransNum { get; set; }
        /// <summary>
        /// 储值卡密码
        /// </summary>
        public string CardPwd { get; set; }
        /// <summary>
        /// GetSearchKey
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"mid:{MallID},CardCode:{CardCode}";
        }
    }

    /// <summary>
    /// 查询银联储值卡Respose
    /// </summary>
    public class QueryVirtualCardRespose : ResponseModel<VirtualCardInfo>
    {

    }

    /// <summary>
    /// 银联储值卡信息
    /// </summary>
    public class VirtualCardInfo
    {
        /// <summary>
        /// 卡号
        /// </summary>
        public string CardCode { get; set; }
        /// <summary>
        /// 金额
        /// </summary>
        public string Balance { get; set; }
        /// <summary>
        /// 到期时间
        /// </summary>
        public string ExpiryDate { get; set; }
        /// <summary>
        /// Status
        /// </summary>
        public string Status { get; set; }

        public string GetInitBalance()
        {
            string sub = CardCode.Substring(7, 2);
            switch (sub)
            {
                case "00":
                    return "0";
                case "01":
                    return "100";
                case "02":
                    return "200";
                case "03":
                    return "300";
                case "04":
                    return "400";
                case "05":
                    return "500";
                case "06":
                    return "600";
                case "08":
                    return "800";
                case "10":
                    return "1000";
                case "11":
                    return "1100";
                case "20":
                    return "2000";
                case "30":
                    return "3000";
                case "50":
                    return "5000";
                case "65":
                    return "50";
                default:
                    return "0";
            }
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public class VirtualCardPwd
    {
        public string retCode { get; set; }
        public string retMsg { get; set; }
    }

    /// <summary>
    /// 银联储值卡卡交易消费明细查询Request
    /// </summary>
    public class QueryConsumeLogRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 猫ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 银联储值卡卡号
        /// </summary>
        public string CardCode { get; set; }
        /// <summary>
        /// 页码
        /// </summary>
        public string PageIndex { get; set; }
        /// <summary>
        /// 条数
        /// </summary>
        public string PageSize { get; set; }
        /// <summary>
        /// GetSearchKey
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"mid:{MallID},CardCode:{CardCode}";
        }
    }

    /// <summary>
    /// 银联储值卡卡交易消费明细查询Response
    /// </summary>
    public class QueryConsumeLogResponse : ResponseModel<List<VirtualCardConsumeDetail>>
    {

    }

    /// <summary>
    /// 卡交易消费明细信息
    /// </summary>
    public class VirtualCardConsumeDetail
    {
        /// <summary>
        /// 交易金额
        /// </summary>
        public string amount { get; set; }
        /// <summary>
        /// 交易流水号
        /// </summary>
        public string transNumCenter { get; set; }
        /// <summary>
        /// 卡号
        /// </summary>
        public string cardCode { get; set; }
        /// <summary>
        /// 交易状态
        /// </summary>
        public string tranResult { get; set; }
        /// <summary>
        /// 交易日期（yyyy-MM-dd）
        /// </summary>
        public string transDate { get; set; }
        /// <summary>
        /// 交易时间（HH24:mi:ss）
        /// </summary>
        public string transTime { get; set; }
        /// <summary>
        /// 批次号
        /// </summary>
        public string batchNo { get; set; }
        /// <summary>
        /// 凭证号
        /// </summary>
        public string transNoPos { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string terminalCode { get; set; }
        /// <summary>
        /// 商户号
        /// </summary>
        public string merchantCode { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string cName { get; set; }
        /// <summary>
        /// 调用流水号
        /// </summary>
        public string transNumReq { get; set; }
    }

    /// <summary>
    /// 银联储值卡卡交易退货明细查询Response
    /// </summary>
    public class QueryReturnLogResponse : ResponseModel<List<VirtualCardReturnDetail>>
    {

    }

    /// <summary>
    /// 卡交易退货明细信息
    /// </summary>
    public class VirtualCardReturnDetail
    {
        /// <summary>
        /// 交易金额
        /// </summary>
        public string amount { get; set; }
        /// <summary>
        /// 交易流水号
        /// </summary>
        public string transNumCenter { get; set; }
        /// <summary>
        /// 卡号
        /// </summary>
        public string cardCode { get; set; }
        /// <summary>
        /// 交易状态
        /// </summary>
        public string tranResult { get; set; }
        /// <summary>
        /// 交易日期（yyyy-MM-dd）
        /// </summary>
        public string transDate { get; set; }
        /// <summary>
        /// 交易时间（HH24:mi:ss）
        /// </summary>
        public string transTime { get; set; }
        /// <summary>
        /// 批次号
        /// </summary>
        public string batchNo { get; set; }
        /// <summary>
        /// 凭证号
        /// </summary>
        public string transNoPos { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string terminalCode { get; set; }
        /// <summary>
        /// 商户号
        /// </summary>
        public string merchantCode { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string cName { get; set; }
        /// <summary>
        /// 调用流水号
        /// </summary>
        public string transNumReq { get; set; }
    }

    /// <summary>
    /// 查询客户绑定储值卡
    /// </summary>
    public class QueryBindVirtualCardRespose : ResponseModel<BindVirtualCard>
    {

    }

    /// <summary>
    /// 是否绑定储值卡
    /// </summary>
    public class BindVirtualCard
    {
        /// <summary>
        /// 是否绑定储值卡
        /// </summary>
        public bool IsBind { get; set; }
        /// <summary>
        /// 已绑定的储值卡
        /// </summary>
        public List<VirtualCard> VirtualCards { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public BindVirtualCard()
        {
            VirtualCards = new List<VirtualCard>();
        }
    }

    /// <summary>
    /// 已绑定储值卡信息
    /// </summary>
    public class VirtualCard
    {
        /// <summary>
        /// 卡号
        /// </summary>
        public string CardCode { get; set; }
        /// <summary>
        /// 账户金额
        /// </summary>
        public string Balance { get; set; }
        /// <summary>
        /// 卡有效期
        /// </summary>
        public string ExpiryDate { get; set; }
        /// <summary>
        /// 状态0正常1注销
        /// </summary>
        public int Status { get; set; }
        /// <summary>
        /// 卡类型
        /// </summary>
        public int VirtualCardType { get; set; }
        /// <summary>
        /// 卡类型名称
        /// </summary>
        public string VirtualCardTypeTitle { get; set; }

    }

    /// <summary>
    /// 储值卡支付Respose
    /// </summary>
    public class QueryVirtualCardPayRespose : ResponseModel<VirtualCardPay>
    {

    }
    /// <summary>
    /// 
    /// </summary>
    public class VirtualCardPay
    {
        /// <summary>
        /// token
        /// </summary>
        public string tokenInfo { get; set; }
        /// <summary>
        /// 有效期（秒）
        /// </summary>
        public int duration { get; set; }

    }

    /// <summary>
    /// 支付结果查询
    /// </summary>
    public class QueryVConsumeResultRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// UserID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 支付token
        /// </summary>
        public string VirtualCardPayToken { get; set; }
        /// <summary>
        /// 卡号
        /// </summary>
        public string CardCode { get; set; }
        /// <summary>
        /// GetSearchKey
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"mid:{MallID},VirtualCardPayToken:{VirtualCardPayToken}";
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public class QueryVConsumeResultRespose : ResponseModel<QueryVConsumeResult>
    {

    }

    /// <summary>
    /// 支付状态返回
    /// </summary>
    public class QueryVConsumeResult
    {
        /// <summary>
        /// 返回码
        /// </summary>
        public string retCode { get; set; }
        /// <summary>
        /// 返回信息
        /// </summary>
        public string retMsg { get; set; }
        /// <summary>
        /// 交易流水号
        /// </summary>
        public string tranStatus { get; set; }
    }

    /// <summary>
    /// 储值卡类型区分
    /// </summary>
    public class VirtualCardTypeConfig
    {
        /// <summary>
        /// 环球通卡
        /// </summary>
        public List<string> GlobeLink { get; set; }
        /// <summary>
        /// 控股
        /// </summary>
        public List<string> Holding { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public VirtualCardTypeConfig()
        {
            GlobeLink = new List<string>();
            Holding = new List<string>();
        }
    }
}
