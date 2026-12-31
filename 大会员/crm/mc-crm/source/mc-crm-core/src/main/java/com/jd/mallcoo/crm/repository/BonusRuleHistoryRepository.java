package com.jd.mallcoo.crm.repository;

import com.jd.mallcoo.crm.pojo.BonusRuleHistory;
import com.jd.mallcoo.crm.repository.dao.BonusRuleHistoryMapper;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;

@Repository
public class BonusRuleHistoryRepository {
    @Resource
    private BonusRuleHistoryMapper bonusRuleHistoryMapper;
    public boolean insert(BonusRuleHistory model)
    {
        return bonusRuleHistoryMapper.insert(model)==1;
    }
}
