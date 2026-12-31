package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.BonusActionEnum;
import com.jd.mallcoo.crm.pojo.ActiveBonusRule;
import com.jd.mallcoo.crm.pojo.ActiveProduceBonus;
import com.jd.mallcoo.crm.repository.dao.ActiveBonusRuleMapper;
import com.jd.mallcoo.crm.repository.dao.ActiveProduceBonusMapper;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.time.LocalDateTime;
import java.util.List;

@Repository
public class ActiveBonusRuleRepository {
    @Resource
    private ActiveBonusRuleMapper activeBonusRuleMapper;

    public List<ActiveBonusRule> getListByProjectIDAndBonusAction(long projectID, BonusActionEnum bonusAction, LocalDateTime now) {
        LambdaQueryWrapper<ActiveBonusRule> queryWrapper = new QueryWrapper<ActiveBonusRule>().lambda();
        queryWrapper.eq(ActiveBonusRule::getProjectId, projectID)
                .eq(ActiveBonusRule::getBonusAction, bonusAction)
                .gt(ActiveBonusRule::getStartTime, now)
                .ge(ActiveBonusRule::getEndTime, now)
                .eq(ActiveBonusRule::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .orderByDesc(ActiveBonusRule::getWeight);
        return activeBonusRuleMapper.selectList(queryWrapper);
    }
}
