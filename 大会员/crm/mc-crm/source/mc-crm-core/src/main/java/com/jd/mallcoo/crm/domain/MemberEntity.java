package com.jd.mallcoo.crm.domain;

import com.jd.mallcoo.crm.pojo.Member;

import java.math.BigDecimal;

/**
 * @author zzc
 */
public class MemberEntity extends Member {
    /**
     * 会员卡Title
     */
    private String cardTitle;

    /**
     * 积分
     */
    private BigDecimal bonus;

    /**
     * 手机号码
     */
    private String mobile;

    /**
     * 积分池Id
     */
    private Long bonusPoolId;
    /**
     * 数据来源
     */
    private Long datasource;

    /**
     * 用户外部编号
     */
    private String refId;

//    public Long getMemberCardConfigId() {
//        return memberCardConfigId;
//    }
//
//    public void setMemberCardConfigId(Long memberCardConfigId) {
//        this.memberCardConfigId = memberCardConfigId;
//    }
//
//    /**
//     * 会员卡样ID
//     */
//    private Long memberCardConfigId;


    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
    }

    public BigDecimal getBonus() {
        return bonus;
    }

    public void setBonus(BigDecimal bonus) {
        this.bonus = bonus;
    }

    @Override
    public String getMobile() {
        return mobile;
    }

    @Override
    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Long getBonusPoolId() {
        return bonusPoolId;
    }

    public void setBonusPoolId(Long bonusPoolId) {
        this.bonusPoolId = bonusPoolId;
    }

    @Override
    public Long getDatasource() {
        return datasource;
    }

    @Override
    public void setDatasource(Long datasource) {
        this.datasource = datasource;
    }

    public String getRefId() {
        return refId;
    }

    public void setRefId(String refId) {
        this.refId = refId;
    }
}
