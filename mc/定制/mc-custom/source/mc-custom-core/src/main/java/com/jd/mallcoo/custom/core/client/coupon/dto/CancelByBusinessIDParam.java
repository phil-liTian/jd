package com.jd.mallcoo.custom.core.client.coupon.dto;

import java.util.List;

public class CancelByBusinessIDParam {
    /**
     * 商场ID【必填】
     */
    public long MallID;

    //
    // 摘要:
    //     选填（填则查询此用户下的，不填则不分用户）
    public long UID;

    //
    // 摘要:
    //     券码集合【必填】
    public String BussinessID;

    /**
     * 变更渠道【必填】
     *无意义的，防止某些序列化工具在序列化时报错|0
     *猫管家|1
     *后台|2
     *口令核销|3
     *会员系统|4
     *停车|5
     *开放平台|6
     *团购|7
     *C端用户|8
     *活动|9
     *优惠|10
     *抽奖|11
     *签到|12
     *打印发券|13
     *后台发券|14
     *积分换礼|15
     *问卷调查|16
     *兑换码|17
     *满赠|18
     *盒子|19
     *收单|20
     *礼品卡促销|21
     *智能营销 | 22
     *运动云勋章 | 23
     *邀请 | 24
     *电子印章 | 25
     *电影院 | 26
     *生日礼 | 27
     *升级礼 | 28
     *微信券系统 | 29
     *开卡 | 30
     *IMS主动 | 31
     *IMS自动实时 | 32
     *IMS自动定时 | 33
     *电商 | 34
     *青蛙券 | 35
     *社群-圈子 | 36
     *IMS主动(集团) | 37
     *IMS自动实时(集团) | 38
     *IMS自动定时(集团) | 39
     *满赠(集团)|40
     *套餐大礼包 | 41
     *买单 | 42
     *定制扫码积分 | 43
     *营销游戏 | 44
     *白得 | 45
     *领券中心 | 46
     *定制任务机制系统 | 47
     *天环广场试用商品券 | 48
     *天环广场试用奖励 | 48
     *勋章 | 50
     *音乐喷泉 | 51 注：只核销，不发券
     *IFS定制消费积分换券 | 52
     *park1903储值卡券核销 | 53 注：只核销，不发券
     *前滩太古里-智能跑道 | 54
     */
    public Integer ChangeChannel;

    //
    // 摘要:
    //     变更人ID【必填】
    public long ChangePeopleID;

    //
    // 摘要:
    //     变更人【必填】
    public String ChangePeople;

    /**
     *     变更平台【必填】
     *     无意义的，防止某些序列化工具在序列化时报错|0
     *     Web端|2
     *     微信|3
     *     IOS APP|4
     *     Android APP|5
     *     桌面程序|6
     *     其它|7
     *     支付宝 | 8
     *     微信小程序 | 9
     *     微信券系统 | 10
     */
    public Integer ChangePlatform;

    /**
     * 是否需要全部成功
     */
    public Boolean IsAllSuccess = false;
}
