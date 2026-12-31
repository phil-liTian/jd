package com.jd.mallcoo.invitelease.service.core.client.game.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 添加用户抽奖机会参数
 * //
 * // 摘要:
 * //     机会类型
 * public enum ChanceType
 * {
 *     //
 *     // 摘要:
 *     //     登录
 *     [Description("登录")]
 *     Login = 0,
 *     //
 *     // 摘要:
 *     //     分享查看
 *     [Description("分享查看")]
 *     ShareView = 1,
 *     //
 *     // 摘要:
 *     //     二维码
 *     [Description("二维码")]
 *     ExchangeCode = 2,
 *     //
 *     // 摘要:
 *     //     初始规则
 *     [Description("初始规则")]
 *     InitCode = 3,
 *     //
 *     // 摘要:
 *     //     积分兑换
 *     [Description("积分兑换")]
 *     IntegralConvert = 4,
 *     //
 *     // 摘要:
 *     //     机会清零
 *     [Description("机会清零")]
 *     ClearChance = 5,
 *     //
 *     // 摘要:
 *     //     赠送
 *     [Description("赠送")]
 *     Largess = 6,
 *     //
 *     // 摘要:
 *     //     玩抽奖
 *     [Description("玩抽奖")]
 *     PalyLottery = 7,
 *     //
 *     // 摘要:
 *     //     接口调用赠送
 *     [Description("接口调用赠送")]
 *     LargessByAPI = 8,
 *     //
 *     // 摘要:
 *     //     用户手动赠送
 *     [Description("用户手动赠送")]
 *     LargessByUser = 9,
 *     //
 *     // 摘要:
 *     //     签到2.0
 *     [Description("签到2.0")]
 *     SignIn = 10,
 *     //
 *     // 摘要:
 *     //     1.0送游戏机会
 *     [Description("1.0送游戏机会")]
 *     GameGet = 11,
 *     //
 *     // 摘要:
 *     //     注册用户
 *     [Description("注册用户")]
 *     Register = 12,
 *     //
 *     // 摘要:
 *     //     开通或绑定会员卡
 *     [Description("开通或绑定会员卡")]
 *     ConnectCard = 13,
 *     //
 *     // 摘要:
 *     //     1.0问卷网
 *     [Description("1.0问卷网")]
 *     Questionnaire = 14,
 *     //
 *     // 摘要:
 *     //     满赠
 *     [Description("满赠")]
 *     Inventive = 15,
 *     //
 *     // 摘要:
 *     //     智能营销赠与
 *     [Description("智能营销")]
 *     LargessByIms = 16,
 *     //
 *     // 摘要:
 *     //     接口调用扣减
 *     [Description("接口调用扣减")]
 *     ReduceByAPI = 17,
 *     //
 *     // 摘要:
 *     //     白得调用
 *     [Description("白得调用")]
 *     LargessByBaiDe = 18,
 *     //
 *     // 摘要:
 *     //     勋章调用
 *     [Description("勋章调用")]
 *     LargessByMedal = 22,
 *     //
 *     // 摘要:
 *     //     拍照一体机
 *     [Description("拍照一体机")]
 *     LargessByAim = 23,
 *     //
 *     // 摘要:
 *     //     拍照一体机
 *     [Description("邀请有礼")]
 *     LargessByInvite = 25
 * }
 */
public class AddUserChanceParam {
    @JsonProperty("TracID")
    private String tracId;
    
    @JsonProperty("MallID")
    private long mallId;
    
    @JsonProperty("BiID")
    private long biId;
    
    @JsonProperty("UserID")
    private long userId;
    
    @JsonProperty("Count")
    private int count;
    
    @JsonProperty("ChanceType")
    private int chanceType;

    public String getTracId() {
        return tracId;
    }

    public void setTracId(String tracId) {
        this.tracId = tracId;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public long getBiId() {
        return biId;
    }

    public void setBiId(long biId) {
        this.biId = biId;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public int getCount() {
        return count;
    }

    public void setCount(int count) {
        this.count = count;
    }

    public int getChanceType() {
        return chanceType;
    }

    public void setChanceType(int chanceType) {
        this.chanceType = chanceType;
    }
}