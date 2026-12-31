using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum

{
    /// <summary>
    /// 页面组件类型
    /// </summary>
    public enum PageAsse
    {
        /// <summary>
        /// 滚动屏
        /// </summary>
        FocusPhotos=1,

        /// <summary>
        /// 菜单
        /// </summary>
        Menu=2,

        /// <summary>
        /// 个人中心功能组件
        /// </summary>
        PersonalMenu=50,

        /// <summary>
        /// 菜单-小
        /// </summary>
        [Obsolete]
        MenuSamll = 4,

        /// <summary>
        /// 模板活动
        /// </summary>
        [Obsolete]
        TempleteActivity=3,

        /// <summary>
        /// 首页导航
        /// </summary>
        Navigator = 5,

        /// <summary>
        /// 通用行组件
        /// </summary>
        Row = 9,

        /// <summary>
        /// 固底菜单
        /// </summary>
        BottomMenu = 11,
        /// <summary>
        /// 富文本
        /// </summary>
        Article = 12,
        /// <summary>
        /// 自定义组件
        /// </summary>
        Custom = 13,

        /// <summary>
        /// 辅助空白组件
        /// </summary>
        Empty = 14,
        /// <summary>
        /// 活动组件
        /// </summary>
        Activity=15,
        /// <summary>
        /// 优惠组件
        /// </summary>
        Discount=16,
        /// <summary>
        /// 积分组件
        /// </summary>
        Integral=17,
        /// <summary>
        /// 长图组件
        /// </summary>
        LongGraph=18,
        /// <summary>
        /// 小程序首页会员条
        /// </summary>
        Member=19,
        /// <summary>
        /// 动态长图
        /// </summary>
        DyLongGraph=20,
        /// <summary>
        /// 商品瀑布流
        /// </summary>
        GoodsFlow=21,

        #region 会员页面独有
        /// <summary>
        /// 会员信息
        /// </summary>
        UC_UserInfo = 101,
        /// <summary>
        /// 会员卡
        /// </summary>
        UC_UserCard = 102,
        /// <summary>
        /// 付费会员卡
        /// </summary>
        UC_UserCardPlus = 103,
        #endregion

        /// <summary>
        /// 电商推广组件
        /// </summary>
        UC_ECommerce = 108,

        /// <summary>
        /// 电商团购秒杀
        /// </summary>
        Tuan_Seckill = 109,

        /// <summary>
        /// 电商商户列表
        /// </summary>
        Merchant_List = 110,

        /// <summary>
        /// 限时秒杀
        /// </summary>
        Seckill = 111,

        /// <summary>
        /// 普通秒杀
        /// </summary>
        General_Seckill = 112,

        /// <summary>
        /// 商品2.0
        /// </summary>
        Shop_Goods = 113,

        /// <summary>
        /// 浮标
        /// </summary>
        Buoy = 114,

        /// <summary>
        /// 小程序会员卡【支付宝】
        /// </summary>
        AlipayMember=115,

        /// <summary>
        /// 付费会员会员卡
        /// </summary>
        VipMember = 116,

        /// <summary>
        /// 付费会员底栏
        /// </summary>
        VipMemberBottomMenu = 117,

        /// <summary>
        /// 付费会员权益
        /// </summary>
        VipMemberInterests = 118,

        /// <summary>
        /// 微信广告
        /// </summary>
        WechatAd = 119,

        /// <summary>
        /// 勋章
        /// </summary>
        Medal = 120,
    }
}
