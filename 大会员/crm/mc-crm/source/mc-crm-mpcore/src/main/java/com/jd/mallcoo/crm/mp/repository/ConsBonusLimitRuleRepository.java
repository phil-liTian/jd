package com.jd.mallcoo.crm.mp.repository;


import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.crm.enums.BizStatusEnum;
import com.jd.mallcoo.crm.enums.StatisticRuleTypeEnum;
import com.jd.mallcoo.crm.mp.aspect.AutoFill;
import com.jd.mallcoo.crm.mp.aspect.AutoFillTypeEnum;
import com.jd.mallcoo.crm.mp.domain.ConsBonusLimitRulePageQueryParam;
import com.jd.mallcoo.crm.mp.domain.ConsBonusLimitRuleWrapper;
import com.jd.mallcoo.crm.mp.repository.dao.ConsBonusLimitRuleMapper;
import com.jd.mallcoo.crm.pojo.ConsBonusLimitRule;
import org.springframework.stereotype.Repository;

import javax.annotation.Resource;
import java.util.List;

@Repository
public class ConsBonusLimitRuleRepository extends ServiceImpl<ConsBonusLimitRuleMapper, ConsBonusLimitRule> {
    @Resource
    private ConsBonusLimitRuleMapper consBonusLimitRuleMapper;

    public long selectWrapperCount(ConsBonusLimitRulePageQueryParam param) {
        return consBonusLimitRuleMapper.selectWrapperCount(param);
    }

    public List<ConsBonusLimitRuleWrapper> selectWrapperList(ConsBonusLimitRulePageQueryParam param) {
        return consBonusLimitRuleMapper.selectWrapperList(param);
    }

    public List<ConsBonusLimitRule> getConsBonusLimitRuleList(Long projectId, StatisticRuleTypeEnum ruleType) {
        LambdaQueryWrapper<ConsBonusLimitRule> query = new LambdaQueryWrapper<>();
        query.eq(ConsBonusLimitRule::getProjectId, projectId)
                .eq(ConsBonusLimitRule::getBizStatus, BizStatusEnum.NORMAL.getCode());
        if (ruleType != null) {
            query.eq(ConsBonusLimitRule::getRuleType, ruleType.getCode());
        }
        return consBonusLimitRuleMapper.selectList(query);
    }


    public ConsBonusLimitRule selectById(long id) {
        return consBonusLimitRuleMapper.selectById(id);
    }


    @Override
    @AutoFill(autoFillType = AutoFillTypeEnum.UPDATE)
    public boolean updateById(ConsBonusLimitRule bonusRule) {
        return super.updateById(bonusRule);
    }

    @AutoFill(autoFillType = AutoFillTypeEnum.INSERT)
    public boolean insert(ConsBonusLimitRule gradeCondition) {
        return consBonusLimitRuleMapper.insert(gradeCondition) == 1;
    }


}
