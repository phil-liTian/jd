using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.MP.MPPutInCoupon
{
    #region 查询后台发券模板接口返回结果

    /// <summary>
    /// 查询后台发券模板接口返回结果
    /// </summary>
    public class GetMPPutInCouponRuleModel
    {
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 券模板投放信息集合
        /// </summary>
        public List<GetMPPutInCouponRuleModel_PutInCouponInfo> PutInCouponInfoList { get; set; }

        /// <summary>
        /// 是否允许修改
        /// </summary>
        public bool IsUpdate { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public GetMPPutInCouponRuleModel()
        {
            PutInCouponInfoList = new List<GetMPPutInCouponRuleModel_PutInCouponInfo>();
        }
    } 

    #endregion

    #region 券模板投放信息

    /// <summary>
    /// 券模板投放信息
    /// </summary>
    public class GetMPPutInCouponRuleModel_PutInCouponInfo
    {
        /// <summary>
        /// 券类型名称
        /// </summary>
        public string TypeName { get; set; }

        /// <summary>
        /// 卡券模板编号
        /// </summary>
        public string RuleNo { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 每人最多领取数量
        /// </summary>
        public int EPMaxGet { get; set; }

        /// <summary>
        /// 库存总数(大于等于0)
        /// </summary>
        public int StoreCount { get; set; }

        /// <summary>
        /// 剩余库存
        /// </summary>
        public int StoreOverCount { get; set; }

        /// <summary>
        /// 投放库存
        /// </summary>
        public int PutInStoreCount { get; set; }

        /// <summary>
        /// 核销方（1:不用核销 2：商场 3：商家）
        /// </summary>
        public VerificationType Verification { get; set; }

        /// <summary>
        /// 是否开启口令验证[如果启用了微信券体系，没有此选项]
        /// </summary>
        public bool IsPwdForVerify { get; set; }

        /// <summary>
        /// 投放ID
        /// </summary>
        public long PICMID { get; set; }

        /// <summary>
        /// 券模板ID
        /// </summary>
        public long CVRID { get; set; }

        /// <summary>
        /// 投放对象名称
        /// </summary>
        public string JoinShopList { get; set; }
    } 

    #endregion
}
