using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 影院商户配置
    /// </summary>
    public class MovieConfigModel
    {
        /// <summary>
        /// 商家ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 是否开通售票
        /// </summary>
        public IsStateType IsStateType { get; set; }

        /// <summary>
        /// 外部链接
        /// </summary>
        public string OutLink { get; set; }

        /// <summary>
        /// 合作商影院编号
        /// </summary>
        public string PartnerMovieID { get; set; }

        /// <summary>
        /// 是否有会员卡等级限制
        /// </summary>
        public bool IsNeedCard { get; set; }

        /// <summary>
        /// 限制的会员卡等级集合（与IsNeedCard组合使用）
        /// </summary>
        public List<MallCardTypeModel> MallCardTypeList { get; set; }
    }

    public class GetMovieConfigRequest : RequestModel
    {
        /// <summary>
        /// 商家ID
        /// </summary>
        public long ShopID { get; set; }
    }
    public class GetMovieConfigResponse : ResponseModel<MovieConfigModel>
    {

    }

    /// <summary>
    /// 影院开通状态
    /// </summary>
    public enum IsStateType
    {
        /// <summary>
        /// 选择
        /// </summary>
        None = 0,
        /// <summary>
        /// 影讯
        /// </summary>
        Video = 1,
        /// <summary>
        /// 售票
        /// </summary>
        Ticket = 2
    }

    /// <summary>
    /// 会员卡等级限制实体
    /// </summary>
    public class MallCardTypeModel {
        /// <summary>
        /// 卡等级ID
        /// </summary>
        public int ID { get; set; }
        /// <summary>
        /// 卡等级名称
        /// </summary>
        public string Name { get; set; }
    }
}
