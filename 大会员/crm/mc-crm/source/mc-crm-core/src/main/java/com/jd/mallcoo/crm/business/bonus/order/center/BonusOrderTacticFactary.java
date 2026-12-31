package com.jd.mallcoo.crm.business.bonus.order.center;

import com.jd.mallcoo.crm.business.bonus.order.center.tactics.ActivityBonusProductTac;
import com.jd.mallcoo.crm.business.bonus.order.center.tactics.BasicBonusClearUpdateTac;
import com.jd.mallcoo.crm.business.bonus.order.center.tactics.BasicBonusProductTac;
import com.jd.mallcoo.crm.business.bonus.order.center.tactics.BonusUseTac;
import com.jd.mallcoo.crm.enums.BonusOrderTaskTypeEnum;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;

@Service
public class BonusOrderTacticFactary {
    @Resource
    private ActivityBonusProductTac activityBonusProductTac;
    @Resource
    private BasicBonusProductTac basicBonusProductTac;
    @Resource
    private BasicBonusClearUpdateTac basicBonusClearUpdateTac;
    @Resource
    private BonusUseTac bonusUseTac;

    public AbstractBonusOrderTacticSuper handlerFactory(BonusOrderTaskTypeEnum taskType) {
        switch (taskType) {
            case BASICBONUSPRODUCT: {
                return basicBonusProductTac;
            }
            case ACTIVITYBONUSPRODUCT: {
                return activityBonusProductTac;
            }
            case BASICBONUSCLEAR:
            case ACTIVITYBONUSCLEAR:
            case BONUSUSE: {
                return bonusUseTac;
            }
            case BASICBONUSCLEARUPDATE: {
                return basicBonusClearUpdateTac;
            }
            default: {
                return null;
            }
        }

    }
}
