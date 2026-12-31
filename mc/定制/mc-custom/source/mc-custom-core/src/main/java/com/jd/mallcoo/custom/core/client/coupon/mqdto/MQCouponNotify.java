package com.jd.mallcoo.custom.core.client.coupon.mqdto;

import com.jd.mallcoo.custom.contract.base.ICustomValidate;

public class MQCouponNotify implements ICustomValidate {

    /**
     * 商场ID
     */
    public Long MallID;

    /**
     * 用户ID
     */
    public Long UserID;

    /**
     * 券码 - 发券时仅第三方券会有值且与券包展示逻辑一致；核销、过期、作废时都有值。
     */
    public String VCode;

    /**
     * 券投放渠道枚举
     * 无意义的，防止某些序列化工具在序列化时报错|0
     *  猫管家|1
     *  后台|2
     *  口令核销|3
     *  会员系统|4
     *  停车|5
     *  开放平台|6
     *  团购|7
     *  C端用户|8
     *  活动|9
     *  优惠|10
     *  抽奖|11
     *  签到|12
     *  打印发券|13
     *  后台发券|14
     *  积分换礼|15
     *  问卷调查|16
     *  兑换码|17
     *  满赠|18
     *  盒子|19
     *  收单|20
     *  礼品卡促销
     *  智能营销 | 22
     *  运动云勋章 | 23
     *  邀请 | 24
     *  电子印章 | 25
     *  电影院 | 26
     *  生日礼 | 27
     *  升级礼 | 28
     *  微信券系统 | 29
     *  开卡 | 30
     *  IMS主动 | 31
     *  IMS自动实时 | 32
     *  IMS自动定时 | 33
     *  电商 | 34
     *  青蛙券 | 35
     *  社群-圈子 | 36
     *  IMS主动(集团) | 37
     *  IMS自动实时(集团) | 38
     *  IMS自动定时(集团) | 39
     *  满赠(集团)|40
     *  套餐大礼包 | 41
     *  买单 | 42
     */
    public Integer ChannelEnumValue;


    /**
     * 第三方ID【一级渠道ID】
     */
    public String ThirdPartyID;

    /**
     * 第三方ID子项ID(比如优惠的奖励计划ID)【二级渠道ID】
     */
    public String ThirdPartyItemID;


    /**
     * 事务ID【三级渠道ID】
     */
    public String BussinessID;

    /**
     * 追踪ID【四级渠道ID】
     */
    public String TraceID;

    @Override
    public String validate() {
        return null;
    }
}
