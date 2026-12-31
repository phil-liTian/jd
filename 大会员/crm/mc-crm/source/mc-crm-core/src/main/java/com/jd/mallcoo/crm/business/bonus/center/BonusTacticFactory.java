package com.jd.mallcoo.crm.business.bonus.center;

import com.jd.mallcoo.crm.business.bonus.center.tactic.ActiveTac;
import com.jd.mallcoo.crm.business.bonus.center.tactic.BasicTac;
import com.jd.mallcoo.crm.business.bonus.center.tactic.ConsumeTac;
import com.jd.mallcoo.crm.business.bonus.center.tactic.RollBackTac;
import com.jd.mallcoo.crm.enums.BonusActionEnum;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

@Component
public class BonusTacticFactory {

    @Autowired
    private ActiveTac activeTac;
    @Autowired
    private BasicTac basicTac;
//    @Autowired
//    private ClearTac clearTac;
    @Autowired
    private ConsumeTac consumeTac;
    @Autowired
    private RollBackTac rollBackTac;


    public BonusTacticSuper handlerFactory(long projectId, BonusActionEnum action, Boolean isOnlyCheck,Boolean isRollBack) {
       if (isRollBack){
           return rollBackTac;
       }
        switch (action) {
            case ACTIVITY:
            case GROUPON:
            case NEW_USER:
            case MOBILE_VERY_CODE:
            case PERSON_INFO:
                return activeTac;
            case COST:
                return consumeTac;
//            case BONUS_CLEAR_REDU:
//                return clearTac;
            default:
                return basicTac;
        }

    }
}
