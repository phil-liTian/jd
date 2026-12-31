package com.jd.mallcoo.crm.repository;

import com.jd.mallcoo.crm.pojo.BonusActivityRuleHistory;
import com.jd.mallcoo.crm.repository.dao.BonusActivityRuleHistoryMapper;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;

@Repository
public class BonusActivityRuleHistoryRepository {
    @Resource
    private BonusActivityRuleHistoryMapper bonusActivityRuleHistoryMapper;
    public boolean insert(BonusActivityRuleHistory model)
    {
        return bonusActivityRuleHistoryMapper.insert(model)==1;
    }
}
