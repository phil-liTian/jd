using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Code
{
    public enum CodeEnum
    {
        /// <summary>
        /// 系统繁忙
        /// </summary>
        SystemBusy = -99,

        /// <summary>
        /// 配置不正确、数据不正确
        /// </summary>
        ConfigOrDataError = -4,
        /// <summary>
        /// 参数异常
        /// </summary>
        ParameterError = -2,

        /// <summary>
        /// 未知异常
        /// </summary>
        Error = -1,

        /// <summary>
        /// 成功
        /// </summary>
        Success = 1,

        /// <summary>
        /// 请检查数据是否为空
        /// </summary>
        SomeIsNull = 2,

        /// <summary>
        /// 重复提交
        /// </summary>
        RepeatSubmit = 3,



        #region Mall

        /// <summary>
        /// 商场不存在
        /// </summary>
        MallNotExist = 100,
        MallNotNormal = 101,

        #endregion

        #region 用户

        UserNotExist = 200,

        UserDisable = 201,

        #endregion


        /// <summary>
        /// 用户Token错误 与拦截器返回统一代码
        /// </summary>
        UserTokenError = 320,

        #region 品牌

        /// <summary>
        /// 品牌不存在
        /// </summary>
        BrandNotExist = 500,
        /// <summary>
        /// 品牌不存在
        /// </summary>
        BrandNotNormal = 501,

        #endregion

        #region 商户

        /// <summary>
        /// 商户不存在
        /// </summary>
        ShopNotExist = 600,

        #endregion

        #region 商品

        /// <summary>
        /// 商品规格不存在
        /// </summary>
        ItemSkuNotExist = 700,

        /// <summary>
        /// 商品不存在
        /// </summary>
        ItemNotExist = 800,

        /// <summary>
        /// 商品售价异常
        /// </summary>
        ItemPriceIsWrong = 801,

        /// <summary>
        /// 商品兑换积分异常
        /// </summary>
        ItemBonusIsWrong = 802,

        /// <summary>
        /// 用户超过商品限购数量
        /// </summary>
        QtyProductIsWrong = 803,

        /// <summary>
        /// 商品库存不足
        /// </summary>
        ProductNoStock = 804,

        #endregion

        /// <summary>
        /// 手机号码不正确
        /// </summary>
        MobileIsWrong = 3000,

        /// <summary>
        /// 用户名为空
        /// </summary>
        UserNameIsNull = 3001,

        #region 订单

        /// <summary>
        /// 不支持多个扣除库存配置
        /// </summary>
        NoSupportManyDeductInventoryConfig = 4000,
        /// <summary>
        /// 第三方扣除库存接口异常
        /// </summary>
        ThirdPartyDeductInventoryError = 4001,

        /// <summary>
        /// 订单集合不存在
        /// </summary>
        OrderCollectIsNotExists = 4100,

        /// <summary>
        /// 订单集合的支付状态不正确
        /// </summary>
        OrderCollectOrderPayStatusError = 4101,

        /// <summary>
        /// 订单集合不存在
        /// </summary>
        OrderIsNotExists = 4200,

        /// <summary>
        /// 订单物流方式不正确
        /// </summary>
        OrderTransportFormTypeIsWrong = 4201,

        /// <summary>
        /// 地址因物流影响不能发货
        /// </summary>
        OrderReceiveAddressAffected = 4202,

        /// <summary>
        /// 订单明细不存在
        /// </summary>
        OrderDetailNotExist = 4300,

        #endregion

        #region 会员

        /// <summary>
        /// 获取用户会员积分信息异常
        /// </summary>
        UserMemberPointError = 5001,

        /// <summary>
        /// 会员积分不足
        /// </summary>
        UserMemberPointIsNotEnough = 5002,

        /// <summary>
        /// 没有获取到会员信息（未开通会员卡）
        /// </summary>
        UserMemberNull = 5003,

        /// <summary>
        /// 用户没有权限(用户所属会员卡等级不符合商品会员权限配置)
        /// </summary>
        UserNoPermission = 50004,

        #endregion

        #region 用户Token

        /// <summary>
        /// 用户Token错误
        /// </summary>
        UserTokenIsError = 6001,

        #endregion

        #region 评分
        /// <summary>
        /// 评分不能为空
        /// </summary>
        ScoreIsNull = 7001,
        #endregion

        #region 京东速配

        /// <summary>
        /// 商户未配置京东速配信息，请告知管理员
        /// </summary>
        JDSendConfigNull = 8001,

        /// <summary>
        /// 运费预估接口-调用失败
        /// </summary>
        ComputerExpectAmountFail = 8002,

        /// <summary>
        /// 用户地址解析失败，一般是用户填写的地址非真实地址
        /// </summary>
        UserAddressError = 8003,

        /// <summary>
        /// 运力校验接口-无可用京东速配承运商,一般是京东那边为配置配送能力，比如达达，美团
        /// </summary>
        CheckPushWaybillFail3 = 8004,

        /// <summary>
        /// 运力校验接口-参数错误，和CheckPushWaybillFail3情况类似，需要联系京东那边开通
        /// </summary>
        CheckPushWaybillFail1 = 8005,

        /// <summary>
        /// 运力校验接口-其它类型错误
        /// </summary>
        CheckPushWaybillFailOther = 8006,

        /// <summary>
        /// 公里数校验失败，比如超过10公里
        /// </summary>
        OutScope = 8007,

        #endregion

        #region 京东自营商品
        /// <summary>
        /// 获取京东商品运费失败
        /// </summary>
        JDProductPostFee = 8008,

        /// <summary>
        /// 京东商品地址转换失败
        /// </summary>
        JDProductAddressFail = 8009,

        /// <summary>
        /// 京东商品库存不足
        /// </summary>
        JDProductNoStock = 8010,

        /// <summary>
        /// 京东商品税费获取失败
        /// </summary>
        JDProductGetTaxFail = 8011,

        #endregion

        #region 拼团 8020 - 8050

        /// <summary>
        /// 该拼团订单已经结束
        /// </summary>
        GroupOrderIsEnd = 8020,

        /// <summary>
        /// 该拼团活动不存在
        /// </summary>
        GANoExsit = 8021,

        /// <summary>
        /// 该拼团活动已经结束
        /// </summary>
        GAExpired = 8022,

        /// <summary>
        /// 拼团阶梯不存在
        /// </summary>
        GLadderNotExsit = 8023,

        /// <summary>
        /// 拼团内容不存在
        /// </summary>
        GItemNotExsit = 8024,

        /// <summary>
        /// 拼团阶梯内容不存在
        /// </summary>
        GLadderItemNotExsit = 8025,

        /// <summary>
        /// 该用户已经参团
        /// </summary>
        AlreadyJoined = 8026,

        /// <summary>
        /// 库存不足，无法拼团
        /// </summary>
        StoreCountEmpty = 8027,

        /// <summary>
        /// 拼团订单信息无法匹配
        /// </summary>
        GOrderInfoUnMapped = 8028,

        #endregion

        #region 勋章 拼团 8051 - 8100
        /// <summary>
        /// 用户购买商品没有勋章 
        /// </summary>
        UserNoMedal = 8051,
        #endregion

        #region 私定码活动 9001

        /// <summary>
        /// 私定码活动 友好提示
        /// </summary>
        QRActvityTips = 9001,
        #endregion

        #region 酉无忌 三五好友组局 9201 - 9299
        /// <summary>
        /// 您已经点亮过酒杯，无法再次点亮
        /// </summary>
        Already_LightenWineGlass = 9201,

        /// <summary>
        /// 酒局活动不可用
        /// </summary>
        WineActivity_IsUnEnable = 9202,

        /// <summary>
        /// 已达到用户最大创建酒局数量
        /// </summary>
        WineActivity_UserLimit = 9203,
        #endregion

        #region 敬酒送祝福活动 9301 - 9399
        ActConfig_NotExist = 9301,
        DrpUser_NotExist = 9302,
        ActDetail_NotExist = 9303,
        ActDetail_UID_NOT_SAME = 9304,
        ActDetail_Repeat_Accept = 9305,
        ActDetail_ALREADY_Accept = 9306,
        ActConfig_NotStart = 9307,
        ActConfig_Finished = 9308,
        #endregion

        #region 京东VOP 9100

        /// <summary>
        /// VOP商品可采校验失败
        /// </summary>
        VOP_SaleStateCheckFail = 9100,

        /// <summary>
        /// VOP商品库存校验失败
        /// </summary>
        VOP_StoreCheckFail = 9101,

        /// <summary>
        /// VOP运费获取失败
        /// </summary>
        VOP_FreightQuertFail = 9102,
        #endregion

        #region Redis 9400 - 9450
        /// <summary>
        /// key值已失效
        /// </summary>
        Invalid_Key = 9400,

        #endregion

        #region 私定主题相关 9451 - 9500

        TitleOffLine = 9451,

        /// <summary>
        /// 未加入企微
        /// </summary>
        NoCorpCustomer = 9461,
        #endregion

        /// <summary>
        /// 积分抵现预算不足
        /// </summary>
        PointsCashIsNotEnough = 9999,
    }
}
