package com.jd.mallcoo.crm.message.mq;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * @author zzc
 * 会员注册消息
 */
public class RegisterMemberMsg {
    /**
     * 用户ID
     */
    public long userId;
    /**
     * 集团ID
     */
    public long groupId;
    /**
     * 子集团ID
     */
    public long memberPoolId;
    /**
     * 商场ID
     */
    public long projectId;
    /**
     * 会员Id
     */
    public long memberId;

    /**
     * 手机号
     */
    public String mobile;
    /**
     * 昵称
     */
    public String nickName;
    /**
     * 会员卡名称
     */
    public String cardTitle;
    /**
     * 卡等级
     */
    public int cardLevel;
    /**
     * 卡号
     */
    public String cardNO;
    /**
     * 卡样类型ID
     */
    public long memberCardTypeID;
    /**
     * 卡样Code
     */
    public String code;
    /**
     * 用户资料
     */
    public String userInfo;
    /**
     * 会员积分
     */
    public BigDecimal bonus;
    /**
     * 开卡时间
     */
    public LocalDateTime applyTime;
    /**
     * 是否绑定到用户
     */
    public Boolean isBindUser;
    /**
     * 最后一次修改时间
     */
    public LocalDateTime updateTime;
    /**
     * 商场名称
     */
    public String projectName;
    /**
     * 商场地址
     */
    public String address;
    /**
     * 开卡来源-新加字段（DataSource） 安卓|1:Android=1 苹果|2:IOS=2 网站|3：Web=3 商家设备:ShopDevice=4 微信接口：Weixin=5  Portal:Portal=6 支付宝App：AliPay=7 车场成万定制：Park_ChenWan=8 平安付：PinganFU=9 新美大：MeiTuan=10 微信小程序：MiniWeixin=11 微信会员卡：WeixinCard=12 美味：Meiwei=13
     */
    public Long dataSource;
}
