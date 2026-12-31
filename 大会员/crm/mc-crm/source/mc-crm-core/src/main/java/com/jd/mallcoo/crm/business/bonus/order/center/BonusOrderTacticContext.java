package com.jd.mallcoo.crm.business.bonus.order.center;

import com.jd.mallcoo.crm.enums.BonusOrderTaskTypeEnum;
import com.jd.mallcoo.crm.pojo.BonusClearRule;
import com.jd.mallcoo.crm.pojo.BonusOrderTask;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.util.List;

@Service
public class BonusOrderTacticContext {
    @Resource
    private BonusOrderTacticFactary bonusOrderTacticFactary;

    public BizResult execBonusOrder(BonusOrderTask obj, long myHistoryMaxBonusHistoryUserId, List<BonusClearRule> listbonusClearRule) {
        var myTacticFactary = bonusOrderTacticFactary.handlerFactory(BonusOrderTaskTypeEnum.getEnum(obj.getTaskType()));
        var res = myTacticFactary.handling(obj, myHistoryMaxBonusHistoryUserId,listbonusClearRule);

        return res;
    }
}
