package com.jd.mallcoo.crm.mp.contract.response.dto.BonusPool;

import io.swagger.annotations.ApiModel;

/**
 * 获取积分清零提醒规则配置信息接口DTO
 *
 * @author gelian
 * @date 2020/9/4 15:31
 */
@ApiModel(value = "获取积分清零提醒规则配置信息接口DTO")
public class GetBonusClearRemindDetailDTO {

    /**
     * 积分清零提醒
     */
    private BonusClearRemindDTO bonusClearRemind;

    /**
     * 积分清零提醒(积分池层)
     */
    private BonusClearRemindDTO bonusClearBonusPoolRemind;

    /**
     * 积分清零通知
     */
    private BonusClearRemindDTO bonusClearInform;


    public BonusClearRemindDTO getBonusClearBonusPoolRemind() {
        return bonusClearBonusPoolRemind;
    }

    public void setBonusClearBonusPoolRemind(BonusClearRemindDTO bonusClearBonusPoolRemind) {
        this.bonusClearBonusPoolRemind = bonusClearBonusPoolRemind;
    }


    public BonusClearRemindDTO getBonusClearRemind() {
        return bonusClearRemind;
    }

    public void setBonusClearRemind(BonusClearRemindDTO bonusClearRemind) {
        this.bonusClearRemind = bonusClearRemind;
    }

    public BonusClearRemindDTO getBonusClearInform() {
        return bonusClearInform;
    }

    public void setBonusClearInform(BonusClearRemindDTO bonusClearInform) {
        this.bonusClearInform = bonusClearInform;
    }
}
