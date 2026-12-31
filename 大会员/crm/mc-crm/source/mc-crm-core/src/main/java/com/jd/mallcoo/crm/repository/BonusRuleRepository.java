package com.jd.mallcoo.crm.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.pojo.BonusRule;
import com.jd.mallcoo.crm.repository.dao.BonusRuleMapper;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.time.LocalDateTime;
import java.util.List;

@Repository
public class BonusRuleRepository {
    @Resource
    private BonusRuleMapper bonusRuleMapper;

    public List<BonusRule> GetListByEffectTime(long projectID, LocalDateTime tradeTime) {
        LambdaQueryWrapper<BonusRule> queryWrapper = new QueryWrapper<BonusRule>().lambda();
        queryWrapper.eq(BonusRule::getProjectId, projectID)
                .lt(BonusRule::getEffectiveTime, tradeTime)
                .eq(BonusRule::getBizStatus, BizStatusEnum.NORMAL.getCode());
        return bonusRuleMapper.selectList(queryWrapper);
    }
}
