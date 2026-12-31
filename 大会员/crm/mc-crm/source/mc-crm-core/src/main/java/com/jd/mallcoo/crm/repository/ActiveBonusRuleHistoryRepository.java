package com.jd.mallcoo.crm.repository;

import com.jd.mallcoo.crm.pojo.ActiveBonusRuleHistory;
import com.jd.mallcoo.crm.pojo.BonusHistoryUser;
import com.jd.mallcoo.crm.repository.dao.ActiveBonusRuleHistoryMapper;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;

@Repository
public class ActiveBonusRuleHistoryRepository {
    @Resource
    private ActiveBonusRuleHistoryMapper activeBonusRuleHistoryMapper;
    public boolean insert(ActiveBonusRuleHistory model)
    {
        return activeBonusRuleHistoryMapper.insert(model)==1;
    }
}
