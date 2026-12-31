using Raven.Rpc.IContractModel;
using System.Collections.Generic;

namespace Mc.Custom.ClientApp.Service.ContractModel.WS
{
    /// <summary>
    /// 积点明细信息列表返回
    /// </summary>
    public class WSConvertGetValueListResponse : ResponseModel<ConvertGetValueListModel>
    {

    }
    /// <summary>
    /// 
    /// </summary>
    public class ConvertGetValueListModel
    {
        /// <summary>
        /// 
        /// </summary>
        public ConvertGetValueListModel()
        {
            allvaluelist = new List<AllValueList>();
        }
        /// <summary>
        /// 返回编码 0成功 1失败 2未签约
        /// </summary>
        public int errcode { get; set; }
        /// <summary>
        /// 文字信息
        /// </summary>
        public string errtext { get; set; }
        /// <summary>
        /// 会员ID
        /// </summary>
        public string memberid { get; set; }
        /// <summary>
        /// 兑换使用积分
        /// </summary>
        public string totalusepoint { get; set; }
        /// <summary>
        /// 兑换产生积分
        /// </summary>
        public string totalconvert { get; set; }
        /// <summary>
        /// 积点余额
        /// </summary>
        public string remainconvert { get; set; }
        /// <summary>
        /// 信息列表
        /// </summary>
        public List<AllValueList> allvaluelist { get; set; }
        /// <summary>
        /// 总条数
        /// </summary>
        public int totalcount { get; set; }
    }
    /// <summary>
    /// 信息列表
    /// </summary>
    public class AllValueList
    {
        /// <summary>
        /// 机构编码
        /// </summary>
        public string branchcode { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public string createtime { get; set; }
        /// <summary>
        /// 积点额度（曾正减负）
        /// </summary>
        public string amount { get; set; }
        /// <summary>
        /// 类型说明
        /// </summary>
        public string typename { get; set; }

    }

    /// <summary>
    /// 积点明细信息列表请求
    /// </summary>
    public class WSConvertGetValueListRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public long UID { get; set; }
        public string GetSearchKey()
        {
            return $"mid:{MallID},uid:{UID}";
        }
        public string Memberid { get; set; }
        public string Starttime { get; set; }
        public string Endtime { get; set; }
        public string Pageindex { get; set; }
        public string Pagesize { get; set; }

    }
}
