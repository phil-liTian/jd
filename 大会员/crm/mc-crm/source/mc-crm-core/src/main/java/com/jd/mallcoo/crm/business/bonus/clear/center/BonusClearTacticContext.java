package com.jd.mallcoo.crm.business.bonus.clear.center;

import com.jd.mallcoo.crm.enums.BonusOrderTaskTypeEnum;
import com.jd.mallcoo.crm.pojo.BonusClearRemindInform;
import com.jd.mallcoo.crm.pojo.BonusOrderTask;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;

@Service
public class BonusClearTacticContext {

    @Resource
    private BonusClearTacticFactary bonusClearTacticFactary;

    //region 积分订单调用

    /**
     * 积分订单调用
     *
     * @param obj
     * @param bonusClearInform
     * @return
     */
    public BizResult execBonusOrder(BonusOrderTask obj, BonusClearRemindInform bonusClearInform) {
        var myTacticFactary = bonusClearTacticFactary.handlerFactory(BonusOrderTaskTypeEnum.getEnum(obj.getTaskType()));

        var res = myTacticFactary.handling(obj, bonusClearInform);
        return res;
    }

    //endregion
}
