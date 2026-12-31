package com.jd.mallcoo.mp.common.enums.pagebuild;

import com.fasterxml.jackson.annotation.JsonCreator;
import com.fasterxml.jackson.annotation.JsonValue;
import com.jd.mallcoo.mp.common.enums.CommonEnum;

public enum PageAsse implements CommonEnum {
    FocusPhotos(1, "滚动屏"),
    Menu(2, "菜单"),
    PersonalMenu(50, "个人中心功能组件"),
    Navigator(5, "首页导航"),
    Row(9, "通用行组件"),
    BottomMenu(11, "固底菜单"),
    Article(12, "富文本"),
    Custom(13, "自定义组件"),
    Empty(14, "辅助空白组件"),
    Activity(15, "活动组件"),
    Discount(16, "优惠组件"),
    Integral(17, "积分组件"),
    LongGraph(18, "长图组件"),
    Member(19, "小程序首页会员条"),
    DyLongGraph(20, "动态长图"),
    GoodsFlow(21, "商品瀑布流"),
    UC_UserInfo(101, "会员信息"),
    UC_UserCard(102, "会员卡"),
    UC_UserCardPlus(103, "付费会员卡"),
    UC_ECommerce(108, "电商推广组件"),
    Tuan_Seckill(109, "电商团购秒杀"),
    Merchant_List(110, "电商商户列表"),
    Seckill(111, "限时秒杀"),
    General_Seckill(112, "普通秒杀"),
    Shop_Goods(113, "商品2.0"),
    Buoy(114, "浮标"),
    AlipayMember(115, "小程序会员卡【支付宝】"),
    VipMember(116, "付费会员会员卡"),
    VipMemberBottomMenu(117, "付费会员底栏"),
    VipMemberInterests(118, "付费会员权益"),
    WechatAd(119, "微信广告"),
    Medal(120, "勋章");

    private final int code;
    private final String desc;

    PageAsse(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    @JsonCreator
    public static PageAsse fromcode(Integer code) {
        if (code == null) {
            return null;
        }
        for (PageAsse type : values()) {
            if (type.getCode() == code) {
                return type;
            }
        }
        return null;
    }

    @JsonValue
    @Override
    public int getCode() {
        return code;
    }

    @Override
    public String getDesc() {
        return desc;
    }
}
