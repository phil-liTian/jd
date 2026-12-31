using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.MP.MPPutInCoupon
{
    #region 保存后台发券模板信息接口参数

    /// <summary>
    /// 保存后台发券模板信息接口参数
    /// </summary>
    public class SaveMPPutInCouponParam : BaseParam
    {
        /// <summary>
        /// 后台发券模板ID
        /// </summary>
        public long MPPICRID { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 投放信息集合
        /// </summary>
        public List<SaveMPPutInCouponParam_PutInInfo> PutInInfoList { get; set; }

        /// <summary>
        /// 投放对象
        /// </summary>
        public List<SaveMPPutInfoParam_PutInfo> InfoList { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public SaveMPPutInCouponParam()
        {
            InfoList = new List<SaveMPPutInfoParam_PutInfo>();
            PutInInfoList = new List<SaveMPPutInCouponParam_PutInInfo>();
        }
    } 

    #endregion

    #region 投放信息

    /// <summary>
    /// 投放信息
    /// </summary>
    public class SaveMPPutInCouponParam_PutInInfo
    {
        /// <summary>
        /// 投放ID
        /// </summary>
        public long PICMID { get; set; }

        /// <summary>
        /// 券模板ID
        /// </summary>
        public long CVRID { get; set; }

        /// <summary>
        /// 券模板名称
        /// </summary>
        public string CVRName { get; set; }

        /// <summary>
        /// 券模板编号
        /// </summary>
        public string CVRRuleNo { get; set; }

        /// <summary>
        /// 投放库存
        /// </summary>
        public int StoreCount { get; set; }

        /// <summary>
        /// 每人最多领取
        /// </summary>
        public int EPMaxGet { get; set; }
    }

    #endregion

    #region 投放对象
    /// <summary>
    /// 手动新增的投放对象
    /// </summary>
    public class SaveMPPutInfoParam_PutInfo
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long? UserID { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string PhoneNumber { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string MenberCard { get; set; }        

    }

    #endregion

}
