using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.MP.Rule
{
    #region 获取按照子集团分组的商场集合【核销商场 适用】
    /// <summary>
    /// 获取按照子集团分组的商场集合
    /// </summary>
    public class GetMallListByGroupIDModel
    {
        /// <summary>
        /// 商场集合
        /// </summary>
        public List<MallBaseInfoModel> data { get; set; }

        /// <summary>
        /// 集团集合
        /// </summary>
        public List<SubGroupBaseInfoModel> data2 { get; set; }
    }
    #endregion

    #region 商场基础信息DTO
    /// <summary>
    /// 商场基础信息DTO
    /// </summary>
    public class MallBaseInfoModel
    {
        /// <summary>
        /// 子集团ID
        /// </summary>
        public long SubGroupID { get; set; }

        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 商场Logo
        /// </summary>
        public string Logo { get; set; }
    }
    #endregion

    #region 集团基础信息DTO
    /// <summary>
    /// 子集团基础信息DTO
    /// </summary>
    public class SubGroupBaseInfoModel
    {
        /// <summary>
        /// 子集团ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 子集团名称
        /// </summary>
        public string Name { get; set; }
    }
    #endregion

    #region 带核销口令开关的商户信息DTO
    /// <summary>
    /// 带核销口令开关的商户信息DTO
    /// </summary>
    public class ShopHasPwdInfoModel
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 所属商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户名
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 商户Logo
        /// </summary>
        public string Logo { get; set; }

        /// <summary>
        /// 核销口令开关
        /// </summary>
        public bool HasPasswordForVerify { get; set; }
    }
    #endregion
}
