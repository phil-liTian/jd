using Mc.Park.Enum.QualificationDiscount;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.DiscountService.ContractModel.DiscountCore
{
    #region 查询

    /// <summary>
    /// 查询
    /// </summary>
    public class QueryRequest : DiscountRuleModel, ISearchKey
    {
        #region 商场信息

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 类型
        /// </summary>
        public BusiType BusiType { get; set; }

        /// <summary>
        /// 业务场景ID
        /// </summary>
        public SceneType SceneID { get; set; }

        /// <summary>
        /// 业务内容ID
        /// </summary>
        public string BusinessID { get; set; }

        /// <summary>
        /// 唯一标识
        /// </summary>
        public string SerialNo { get; set; }

        #endregion

        #region 用户信息 会员信息传这么详细的原因是不用再去第三方查会员，减少查询时间

        /// <summary>
        /// 游客身份
        /// </summary>
        public string UUID { get; set; }

        /// <summary>
        /// 猫酷会员ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }
        public string Mobile { get; set; }

        /// <summary>
        /// 第三方会员ID
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 会员等级 下次优化去掉，使用CardTypeID
        /// </summary>
        public string CardTitle { get; set; }

        /// <summary>
        /// 会员等级ID
        /// </summary>
        public long? CardTypeID { get; set; }

        /// <summary>
        /// 积分（当前可用的）只有积分权益使用，需要传入
        /// </summary>
        public double Bonus { get; set; }

        #endregion

        /// <summary>
        /// 扩展字段 {"PlateNo":"","FeeId":""}
        /// </summary>
        public string ExtendFields { get; set; }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"{MallID}_{BusiType}_{UID}";
        }
    }
    /// <summary>
    /// 
    /// </summary>
    public class QueryResponse : ResponseModel<QueryModel>
    {

    }

    #region QueryModel
    /// <summary>
    /// 
    /// </summary>
    public class QueryModel
    {
        /// <summary>
        /// 配置开关是否开启
        /// </summary>
        public bool IsEnabled { get; set; }

        /// <summary>
        /// 是否可用
        /// </summary>
        public bool CanUse { get; set; }

        /// <summary>
        /// 可用次数,可用的时候为null表示不限
        /// </summary>
        public long? Count { get; set; }

        /// <summary>
        /// 可用次数,可用的时候为null表示不限
        /// </summary>
        public long? CanUseCount { get; set; }

        /// <summary>
        /// 已用次数
        /// </summary>
        public long? HasUsedCount { get; set; }
    }

    #endregion

    #endregion

    #region 核销

    public class DeductRequest : DiscountRuleModel, ISearchKey
    {
        #region 基本信息
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 类型
        /// </summary>
        public BusiType BusiType { get; set; }

        /// <summary>
        /// 业务场景ID
        /// </summary>
        public SceneType SceneID { get; set; }

        /// <summary>
        /// 业务内容ID
        /// </summary>
        public string BusinessID { get; set; }

        /// <summary>
        /// 唯一标识
        /// </summary>
        public string SerialNo { get; set; }

        /// <summary>
        /// 业务核销扩展字段
        /// </summary>
        public string ExtendFields { get; set; }

        #endregion

        #region 用户信息 会员信息传这么详细的原因是不用再去第三方查会员，减少查询时间

        /// <summary>
        /// 游客身份
        /// </summary>
        public string UUID { get; set; }

        /// <summary>
        /// 猫酷会员ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }
        public string Mobile { get; set; }

        /// <summary>
        /// 第三方会员ID
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 会员等级
        /// </summary>
        public string CardTitle { get; set; }

        /// <summary>
        /// 会员等级ID
        /// </summary>
        public long CardTypeID { get; set; }
        #endregion

        /// <summary>
        /// 优惠ID 核销必传
        /// </summary>
        public string RightID { get; set; }


        public string GetSearchKey()
        {
            return $"{MallID}_{SceneID}_{BusinessID}_{SerialNo}_{UID}";
        }
    }


    public class DeductResponse : ResponseModel<DeductModel>
    {

    }

    public class DeductModel
    {
        /// <summary>
        /// 核销结果
        /// </summary>
        public bool IsSuc { get; set; }

        /// <summary>
        /// 核销信息，比如出错信息
        /// </summary>
        public string Msg { get; set; }

        /// <summary>
        /// 核销编号 非必填 规则提供核销编号，用以回滚
        /// </summary>
        public string RightsID { get; set; }

        /// <summary>
        /// 扩展字段
        /// </summary>
        public string ExtendFields { get; set; }

        /// <summary>
        /// 核销结果(状态码,比IsSuc有效) 0:失败 1:成功 2:超时
        /// </summary>
        public int DeductStates { get; set; }

        public DeductModel()
        {
            IsSuc = false;
            DeductStates = 0;
        }
    }


    #endregion

    #region 回滚


    public class RollbackRequest : DiscountRuleModel, ISearchKey
    {
        #region 基本信息
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 类型
        /// </summary>
        public BusiType BusiType { get; set; }

        /// <summary>
        /// 业务场景ID
        /// </summary>
        public SceneType SceneID { get; set; }

        /// <summary>
        /// 业务内容ID
        /// </summary>
        public string BusinessID { get; set; }

        /// <summary>
        /// 唯一标识
        /// </summary>
        public string SerialNo { get; set; }

        #endregion


        #region 用户信息 会员信息传这么详细的原因是不用再去第三方查会员，减少查询时间

        /// <summary>
        /// 游客身份
        /// </summary>
        public string UUID { get; set; }

        /// <summary>
        /// 猫酷会员ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }
        public string Mobile { get; set; }

        /// <summary>
        /// 第三方会员ID
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 会员等级
        /// </summary>
        public string CardTitle { get; set; }
        #endregion

        /// <summary>
        /// 订单记录字段
        /// </summary>
        public string OrderRecord { get; set; }

        /// <summary>
        /// 核销ID
        /// </summary>
        public string RightsID { get; set; }

        /// <summary>
        /// 核销状态（0:失败 1:成功 2:超时）
        /// </summary>
        public int DeductStates { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}_{SceneID}_{BusinessID}_{SerialNo}_{UID}";
        }
    }

    public class RollbackResponse : ResponseModel<RollbackModel>
    {

    }

    public class RollbackModel
    {
        /// <summary>
        /// 回滚结果
        /// </summary>
        public bool IsSuc { get; set; }

        /// <summary>
        /// 回滚信息，比如出错信息
        /// </summary>
        public string Msg { get; set; }

        /// <summary>
        /// 优惠字段
        /// </summary>
        public string RightsID { get; set; }

        /// <summary>
        /// 回滚编号
        /// </summary>
        public string OrderRecord { get; set; }

        public RollbackModel()
        {
            IsSuc = false;
        }
    }
    #endregion


    #region 基本信息
    /// <summary>
    /// 
    /// </summary>
    public class BaseConfigInfoRequest: RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 草稿ID
        /// </summary>
        public string BaseConfigInfoID { get; set; }

        /// <summary>
        /// 业务内容ID
        /// </summary>
        public string BusinessID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"{MallID}_{BaseConfigInfoID}_{BusinessID}";
        }
    }
    /// <summary>
    /// 
    /// </summary>
    public class BaseConfigInfoResponse : ResponseModel<string>
    {

    }
    #endregion
}
