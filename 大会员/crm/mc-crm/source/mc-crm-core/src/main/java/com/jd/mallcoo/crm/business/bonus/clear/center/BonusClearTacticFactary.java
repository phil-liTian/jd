package com.jd.mallcoo.crm.business.bonus.clear.center;

import com.jd.mallcoo.crm.business.bonus.clear.center.tactics.ActivityBonusClearTac;
import com.jd.mallcoo.crm.business.bonus.clear.center.tactics.BasicBonusClearTac;
import com.jd.mallcoo.crm.enums.BonusOrderTaskTypeEnum;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;

@Service
public class BonusClearTacticFactary {
    @Resource
    private ActivityBonusClearTac activityBonusClearTac;
    @Resource
    private BasicBonusClearTac basicBonusClearTac;

    public BonusClearTacticSuper handlerFactory(BonusOrderTaskTypeEnum taskType) {
        switch (taskType) {
            case BASICBONUSCLEAR: {
                return basicBonusClearTac;
            }
            case ACTIVITYBONUSCLEAR: {
                return activityBonusClearTac;
            }
            default: {
                return null;
            }
        }
    }
}
