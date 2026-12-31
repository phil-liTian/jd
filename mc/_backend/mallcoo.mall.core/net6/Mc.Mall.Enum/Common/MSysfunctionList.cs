using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum
{
    /// <summary>
    /// 轻应用系统功能枚举
    /// 10个为一组，10的倍数是组头，如电影Movie = 10、团购MallGroupon = 20
    /// 只支持100组（其中第一组即0-9暂不使用）
    /// >=1000之后的都是组员，属于前面100组里面的某一组的扩展，约定为组头乘100，也是10元为一组，比如电影组超过了10个组员，可以用1011（1010保留）
    /// </summary>
    public enum MSysfunctionList
    {
        /// <summary>
        /// 电影
        /// </summary>
        [Description("电影")]
        Movie = 10,
        /// <summary>
        /// 影院列表
        /// </summary>
        [Description("影院列表")]
        CinemaList = 11,
        /// <summary>
        /// 影院详情
        /// </summary>
        [Description("影院详情")]
        CinemaDetail = 12,
        ///// <summary>
        ///// 影片详情
        ///// </summary>
        //[Description("影片详情")]
        //MovieDetail = 13,
        /// <summary>
        /// 电影订单列表
        /// </summary>
        [Description("电影订单列表")]
        MovieOrderList = 14,



        /// <summary>
        /// 团购
        /// </summary>
        [Description("团购")]
        MallGroupon = 20,
        /// <summary>
        /// 团购列表
        /// </summary>
        [Description("团购列表")]
        MallGrouponList = 21,
        /// <summary>
        /// 团购分类
        /// </summary>
        [Description("团购分类")]
        MallGrouponCategory = 22,
        /// <summary>
        /// 团购详情
        /// </summary>
        [Description("团购详情")]
        MallGrouponDetail = 23,
        /// <summary>
        /// 团购订单列表
        /// </summary>
        [Description("团购订单列表")]
        MallGrouponOrderList = 24,



        /// <summary>
        /// 优惠
        /// </summary>
        [Description("优惠")]
        Promotion = 30,
        /// <summary>
        /// 优惠列表
        /// </summary>
        [Description("优惠列表")]
        PromotionList = 31,
        /// <summary>
        /// 优惠分类
        /// </summary>
        [Description("优惠分类")]
        PromotionCategory = 32,
        /// <summary>
        /// 优惠详情
        /// </summary>
        [Description("优惠详情")]
        PromotionDetail = 33,


        /// <summary>
        /// 活动
        /// </summary>
        [Description("活动")]
        Activity = 40,
        /// <summary>
        /// 活动列表
        /// </summary>
        [Description("活动列表")]
        ActivityList = 41,
        /// <summary>
        /// 活动分类
        /// </summary>
        [Description("活动分类")]
        ActivityCategory = 42,
        /// <summary>
        /// 活动详情
        /// </summary>
        [Description("活动详情")]
        ActivityDetail = 43,
        /// <summary>
        /// 我的活动
        /// </summary>
        [Description("我的活动")]
        MyAtivity = 44,
        /// <summary>
        /// 我的报名记录
        /// </summary>
        [Description("我的报名记录")]
        SignUpRecord = 45,

        /// <summary>
        /// 商户
        /// </summary>
        [Description("商户")]
        Shop = 50,
        /// <summary>
        /// 商户列表
        /// </summary>
        [Description("商户列表")]
        ShopList = 51,
        /// <summary>
        /// 商户详情
        /// </summary>
        [Description("商户详情")]
        ShopDetail = 52,


        /// <summary>
        /// 美食
        /// </summary>
        [Description("美食")]
        Food = 60,
        /// <summary>
        /// 美食列表
        /// </summary>
        [Description("美食列表")]
        FoodList = 61,
        /// <summary>
        /// 我的订座
        /// </summary>
        [Description("我的订座")]
        MyBook = 62,


        /// <summary>
        /// 积分
        /// </summary>
        [Description("积分")]
        Integral = 70,
        /// <summary>
        /// 自动积分
        /// </summary>
        [Description("自动积分")]
        SelfIntegral = 71,
        /// <summary>
        /// 拍照积分
        /// </summary>
        [Description("拍照积分")]
        PhotoIntegral = 72,
        /// <summary>
        /// 扫码积分
        /// </summary>
        [Description("扫码积分")]
        ScanQRCodeIntegral = 73,
        /// <summary>
        /// 积分查询
        /// </summary>
        [Description("积分查询")]
        BonusSearch = 74,

        /// <summary>
        /// 小程序自助积分
        /// </summary>
        [Description("小程序自助积分")]
        AppletIntegral = 75,


        /// <summary>
        /// 抽奖
        /// </summary>
        [Description("抽奖")]
        Lottery = 80,
        /// <summary>
        /// 刮刮乐
        /// </summary>
        [Description("刮刮乐")]
        LotteryGGL = 81,
        /// <summary>
        /// 摇一摇
        /// </summary>
        [Description("摇一摇")]
        LotteryYYY = 82,
        /// <summary>
        /// 老虎机
        /// </summary>
        [Description("滚滚乐")]
        LotteryLHJ = 83,
        /// <summary>
        /// 大转盘
        /// </summary>
        [Description("大转盘")]
        LotteryDZP = 84,



        /// <summary>
        /// 地图
        /// </summary>
        [Description("地图")]
        Map = 90,
        /// <summary>
        /// 商户位置
        /// </summary>
        [Description("商户位置")]
        ShopLocation = 91,
        /// <summary>
        /// 楼层地图
        /// </summary>
        [Description("楼层地图")]
        FloorMap = 92,



        /// <summary>
        /// 停车场
        /// </summary>
        [Description("停车场")]
        Park = 100,
        /// <summary>
        /// 停车场首页
        /// </summary>
        [Description("停车场首页")]
        ParkList = 101,
        /// <summary>
        /// 停车缴费记录
        /// </summary>
        [Description("停车缴费记录")]
        ParkOrderList = 102,
        /// <summary>
        /// 车辆绑定
        /// </summary>
        [Description("车辆绑定")]
        ParkBindCarManage =103,


        /// <summary>
        /// 内容管理
        /// </summary>
        [Description("内容管理")]
        Content = 110,
        /// <summary>
        /// 分类列表
        /// </summary>
        [Description("分类列表")]
        ContentCategoryList = 111,
        /// <summary>
        /// 内容列表
        /// </summary>
        [Description("内容列表")]
        ContentList = 112,
        /// <summary>
        /// 内容详情
        /// </summary>
        [Description("内容详情")]
        ContentDetail = 113,



        /// <summary>
        /// 应用功能
        /// </summary>
        [Description("应用功能")]
        Application = 120,
        /// <summary>
        /// 扫一扫
        /// </summary>
        [Description("扫一扫")]
        ScanQRCode = 121,
        /// <summary>
        /// 签到
        /// </summary>
        [Description("签到")]
        Checkin = 122,
        /// <summary>
        /// 敬请期待
        /// </summary>
        [Description("敬请期待")]
        Wait = 123,

        /// <summary>
        /// 意见反馈|124
        /// </summary>
        [Description("意见反馈")]
        Feedback = 124,
        /// <summary>
        /// 商场简介|125
        /// </summary>
        [Description("商场简介")]
        MallIntro = 125,


        /// <summary>
        /// 注册首页
        /// </summary>
        [Description("注册首页")]
        Register = 130,



        /// <summary>
        /// 消息中心
        /// </summary>
        [Description("消息中心")]
        Notice = 131,



        /// <summary>
        /// 个人中心
        /// </summary>
        [Description("个人中心")]
        UserCenter = 140,
        /// <summary>
        /// 会员首页
        /// </summary>
        [Description("会员首页")]
        UserCenterIndex = 141,
        /// <summary>
        /// 我的券包
        /// </summary>
        [Description("我的券包")]
        CouponIndex = 142,
        /// <summary>
        /// 会员权益
        /// </summary>
        [Description("会员权益")]
        MemberBenefits = 143,


        /// <summary>
        /// 我的排号
        /// </summary>
        [Description("我的排号")]
        MyQueue = 151,


        /// <summary>
        /// 服务
        /// </summary>
        [Description("服务")]
        Service = 160,
        /// <summary>
        /// 服务列表
        /// </summary>
        [Description("服务列表")]
        ServiceList = 161,

        #region 礼品
        /// <summary>
        /// 礼品
        /// </summary>
        [Description("积分换礼")]
        Gift = 170,
        /// <summary>
        /// 礼品列表
        /// </summary>
        [Description("礼品列表")]
        GiftList = 171,
        /// <summary>
        /// 兑换记录
        /// </summary>
        [Description("兑换记录")]
        GiftRecord = 172,
        /// <summary>
        /// 礼品分类
        /// </summary>
        [Description("礼品分类")]
        GiftCategory = 173,
        /// <summary>
        /// 礼品详情
        /// </summary>
        [Description("礼品详情")]
        GiftDetail = 174,
        #endregion

        #region 电商
        /// <summary>
        /// 电商
        /// </summary>
        [Description("电商")]
        Shopping = 180,
        /// <summary>
        /// 商品详情
        /// </summary>
        [Description("商品详情")]
        ProductDetail = 184,
        /// <summary>
        /// 精选分类
        /// </summary>
        [Description("精选分类")]
        ProductChoiseCategory = 185,
        /// <summary>
        /// 分类
        /// </summary>
        [Description("分类")]
        ProductCategory = 186,
        /// <summary>
        /// 购物车
        /// </summary>
        [Description("购物车")]
        ProductShoppingCar = 187,
        /// <summary>
        /// 我的订单
        /// </summary>
        [Description("我的订单")]
        ProductOrder = 188,

        #endregion


        #region 买单
        /// <summary>
        /// 电商
        /// </summary>
        [Description("买单")]
        MallcooPay = 190,
        /// <summary>
        /// 买单详情
        /// </summary>
        [Description("买单详情")]
        MallcooPayDetail = 194,

        #endregion

        #region 勋章

        /// <summary>
        /// 勋章
        /// </summary>
        [Description("勋章")]
        Medal =210,
        /// <summary>
        /// 任务中心
        /// </summary>
        [Description("任务中心")]
        MedalMissionList = 211,
        /// <summary>
        /// 勋章列表
        /// </summary>
        [Description("勋章列表")]
        MedalList = 212,

        #endregion

        #region 金币乐园
        /// <summary>
        /// 金币乐园
        /// </summary>
        [Description("金币乐园")]
        GoldCoinParadise = 220,
        /// <summary>
        /// 金币乐园首页
        /// </summary>
        [Description("首页")]
        GoldCoinParadiseIndex = 221,

        #endregion

        #region 企微客服
        /// <summary>
        /// 企微客服
        /// </summary>
        [Description("企微客服")]
        WeChatCustomer = 230,
        /// <summary>
        /// 客服地址
        /// </summary>
        [Description("客服地址")]
        WeChatCustomerIndex = 231,

        #endregion

        #region 营销插件
        /// <summary>
        /// 营销插件
        /// </summary>
        [Description("营销插件")]
        MarketingPlugin = 260,
        /// <summary>
        /// 幸运大转盘
        /// </summary>
        [Description("幸运大转盘")]
        Marketing_Rotary = 261,
        /// <summary>
        /// 幸运摇一摇
        /// </summary>
        [Description("幸运摇一摇")]
        Marketing_Shake = 262,
        /// <summary>
        /// 幸运滚滚乐
        /// </summary>
        [Description("幸运滚滚乐")]
        Marketing_Scroll = 263,
        /// <summary>
        /// 幸运刮刮乐
        /// </summary>
        [Description("幸运刮刮乐")]
        Marketing_Scratch = 264,

        #endregion

    }
}
