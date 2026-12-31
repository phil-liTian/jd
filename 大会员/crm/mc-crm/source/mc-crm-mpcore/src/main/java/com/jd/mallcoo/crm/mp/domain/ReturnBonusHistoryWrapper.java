package com.jd.mallcoo.crm.mp.domain;

import com.jd.mallcoo.crm.pojo.ReturnBonusHistory;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-18
 */
public class ReturnBonusHistoryWrapper extends ReturnBonusHistory {
    /**
     * 会员池名称
     */
    private String memberPoolName;

    /**
     * 项目名称
     */
    private String projectName;

    /**
     * 积分池名称
     */
    private String bonusPoolName;

    /**
     * 卡名称
     */
    private String cardTypeTitle;

    public String getCardTypeTitle() {
        return cardTypeTitle;
    }

    public void setCardTypeTitle(String cardTypeTitle) {
        this.cardTypeTitle = cardTypeTitle;
    }

    public String getMemberPoolName() {
        return memberPoolName;
    }

    public void setMemberPoolName(String memberPoolName) {
        this.memberPoolName = memberPoolName;
    }

    public String getProjectName() {
        return projectName;
    }

    public void setProjectName(String projectName) {
        this.projectName = projectName;
    }

    public String getBonusPoolName() {
        return bonusPoolName;
    }

    public void setBonusPoolName(String bonusPoolName) {
        this.bonusPoolName = bonusPoolName;
    }
}
