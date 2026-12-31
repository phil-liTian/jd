using Raven.Rpc.IContractModel;

namespace Mc.Custom.ClientApp.Service.ContractModel.CSJM
{
    /// <summary>
    /// 长沙金茂-会员升级信息Request
    /// </summary>
    public class GetUpConditionInfoRequest : BaseRequest, ISearchKey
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
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return "MallID:" + MallID + ",UserID:" + UserID;
        }
    }

    /// <summary>
    /// 长沙金茂-会员升级信息Response
    /// </summary>
    public class GetUpConditionInfoResponse : ResponseModel<UpConditionInfoEntity>
    {

    }
    /// <summary>
    /// 会员升级信息Entity
    /// </summary>
    public class UpConditionInfoEntity
    {
        /// <summary>
        /// 当前会员等级
        /// </summary>
        public string grade { get; set; }
        public string gradeTitle { get; set; }
        /// <summary>
        /// 下一个会员等级
        /// </summary>
        public string nextgrade { get; set; }
        public string nextgradeTitle { get; set; }
        /// <summary>
        /// 会员当天消费额
        /// </summary>
        public string dayamount { get; set; }
        /// <summary>
        /// 下一个会员等级的当天满额目标
        /// </summary>
        public string lastgradedayamount { get; set; }
        /// <summary>
        /// 会员一年内消费额
        /// </summary>
        public string yearamount { get; set; }
        /// <summary>
        /// 下一个会员等级的一年内满额目标
        /// </summary>
        public string lastgradeyearamount { get; set; }
    }
}
