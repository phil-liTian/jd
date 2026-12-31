package com.jd.mallcoo.cardvoucher.dto.v1.putin.entity;

import lombok.Data;

import java.io.Serializable;

/**
 * 投放券实体
 */
@Data
public class PutInCouponEntity implements Serializable {
    private static final long serialVersionUID = 1L;

    /**
     * 投放ID
     */
    private Long id;

    /**
     * 卡券模板ID
     */
    private Long cardVoucherRuleID;

    /**
     * 卡券类型
     * @deprecated 务须传入，接口中会自动赋值
     */
    @Deprecated
    private Integer type;

    /**
     * 投放渠道ID 1：微信 2：活动 3：优惠 4：团购 5：抽奖 6：签到 7：猫管家发券 8：打印发券 9：后台发券、10：积分换礼、11：问卷调查、
     * 12：开放平台、13：兑换码、14：满赠、15：礼品卡促销、16：自动化营销、17：运动云勋章、18：邀请、19：生日礼、20：升级礼
     * 21：开卡、22：IMS主动、23：IMS自动实时、24：IMS自动定时、25：电商
     */
    private long putInChannelID;

    /**
     * 新增时传投放库存，修改的时候传修改库存量（+为加，-为减），删除的时候不需要传入
     */
    private Integer storeCount;

    /**
     * 每人最多领取数量（输入数字正整数）
     */
    private Integer ePMaxGet;

    /**
     * 是否开启每人无限领取
     */
    private Boolean isEPMaxGetInfinite;

    /**
     * 每日最多领取数量（输入数字正整数）
     */
    private Integer eDMaxGet;

    /**
     * 是否开启每日无限领取
     */
    private Boolean isEDMaxGetInfinite;

    /**
     * 每人每日最多领取数量（输入数字正整数）
     */
    private Integer ePEDMaxGet;

    /**
     * 是否开启每人每日无限领取
     */
    private Boolean isEPEDMaxGetInfinite;

    /**
     * 第三方ID【各个子系统唯一ID】
     */
    private Object thirdPartyID;

    /**
     * 第三方名称
     */
    private String thirdPartyName;

    /**
     * 第三方ID子项ID(比如优惠的奖励计划ID)
     */
    private Object thirdPartyItemID;

    /**
     * 默认构造函数
     */
    public PutInCouponEntity() {
        isEDMaxGetInfinite = false;
        isEPMaxGetInfinite = false;
    }
}