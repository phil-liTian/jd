using Raven.Rpc.IContractModel;

namespace Mc.Custom.ClientApp.Service.ContractModel.YouFang
{
    /// <summary>
    /// 悠方-查询会员成长值
    /// </summary>
    public class QueryMemberGrowthRequest : BaseRequest, ISearchKey
    {
        /// <summary>
        /// 
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 查询信息
        /// </summary>
        public string Query { get; set; }
        /// <summary>
        /// 查询类别
        /// </summary>
        public string QueryType { get; set; } = "PHONE";
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string GetSearchKey()
        {
            return "MallID:" + MallID + ",UserID:" + UserID;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public class MemberGrowthResponse : ResponseModel<GrowthInfoModel>
    {

    }

    /// <summary>
    /// 成长值信息
    /// </summary>
    public class GrowthInfoModel
    {
        /// <summary>
        /// 下一级所需成长值
        /// </summary>
        public long next_level_growth { get; set; }
        /// <summary>
        /// 当前成长值
        /// </summary>
        public long current_growth { get; set; }
        /// <summary>
        /// 保级所需成长值
        /// </summary>
        public long keep_level_growth { get; set; }
        /// <summary>
        /// 等级码
        /// </summary>
        public string code { get; set; }
        /// <summary>
        /// 等级名称
        /// </summary>
        public string name { get; set; }

    }
}
