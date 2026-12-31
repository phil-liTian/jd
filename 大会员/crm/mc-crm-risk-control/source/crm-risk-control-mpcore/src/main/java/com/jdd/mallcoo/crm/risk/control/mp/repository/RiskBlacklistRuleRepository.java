package com.jdd.mallcoo.crm.risk.control.mp.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jdd.mallcoo.crm.risk.control.entity.RiskBlacklistRule;
import com.jdd.mallcoo.crm.risk.control.entity.RiskBlacklistRuleBusiness;
import com.jdd.mallcoo.crm.risk.control.enums.BizStatusEnum;
import com.jdd.mallcoo.crm.risk.control.mp.domain.RiskBlacklistRulePageParam;
import com.jdd.mallcoo.crm.risk.control.mp.repository.dao.RiskBlacklistRuleMapper;
import com.jdd.mallcoo.risk.control.common.autofill.Autofill;
import com.jdd.mallcoo.risk.control.common.autofill.AutofillTypeEnum;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

@Repository
public class RiskBlacklistRuleRepository extends ServiceImpl<RiskBlacklistRuleMapper, RiskBlacklistRule> {
    @Resource
    private RiskBlacklistRuleMapper riskBlacklistRuleMapper;

    public List<RiskBlacklistRule> getRiskBlacklistRuleList(Long groupId, Long projectId) {
        if (projectId == null) {
            projectId = 0L;
        }
        LocalDateTime now = LocalDateTime.now();
        LambdaQueryWrapper<RiskBlacklistRule> query = new LambdaQueryWrapper<>();
        query.eq(RiskBlacklistRule::getGroupId, groupId)
                //.le(RiskBlacklistRule::getStartTime, now)
                .gt(RiskBlacklistRule::getEndTime, now)
                .eq(RiskBlacklistRule::getBizStatus, BizStatusEnum.NORMAL.getCode());
        //if (projectId > 0) {
        //query.eq(RiskBlacklistRule::getProjectId, projectId);
        if (projectId > 0) {
            query.eq(RiskBlacklistRule::getProjectId, projectId);
        } else {
            query.gt(RiskBlacklistRule::getProjectId, 0);
        }
//        } else {
//            query.eq(RiskBlacklistRule::getProjectId, 0L);
//        }
        return riskBlacklistRuleMapper.selectList(query);
    }


    public List<Long> getRiskBlacklistRuleIds(Long groupId, Long projectId, List<Long> ids) {
        if (projectId == null) {
            projectId = 0L;
        }
//        List<Long> projectIds = new ArrayList<>();
//        projectIds.add(0L);
//        if (projectId > 0) {
//            projectIds.add(projectId);
//        }
        if (CollectionUtils.isEmpty(ids)) {
            return new ArrayList<>();
        }

        LocalDateTime now = LocalDateTime.now();
        LambdaQueryWrapper<RiskBlacklistRule> query = new LambdaQueryWrapper<>();
        query.eq(RiskBlacklistRule::getGroupId, groupId)
                .in(RiskBlacklistRule::getId, ids)
                //.le(RiskBlacklistRule::getStartTime, now)
                .gt(RiskBlacklistRule::getEndTime, now)
                .eq(RiskBlacklistRule::getBizStatus, BizStatusEnum.NORMAL.getCode())
        //.in(RiskBlacklistRule::getProjectId, projectIds)
        ;
        if (projectId > 0) {
            query.eq(RiskBlacklistRule::getProjectId, projectId);
        } else {
            query.gt(RiskBlacklistRule::getProjectId, 0);
        }
        query.select(RiskBlacklistRule::getId);

        List<RiskBlacklistRule> riskBlacklistRules = riskBlacklistRuleMapper.selectList(query);
        if (!CollectionUtils.isEmpty(riskBlacklistRules)) {
            return riskBlacklistRules.stream().map(m -> m.getId()).collect(Collectors.toList());
        }
        return new ArrayList<>();
    }

    public RiskBlacklistRule selectById(long id) {
        return riskBlacklistRuleMapper.selectById(id);
    }

    @Override
    @Autofill(type = AutofillTypeEnum.UPDATE)
    public boolean updateById(RiskBlacklistRule bonusRule) {
        return super.updateById(bonusRule);
    }

    @Autofill(type = AutofillTypeEnum.INSERT)
    public boolean insert(RiskBlacklistRule gradeCondition) {
        return riskBlacklistRuleMapper.insert(gradeCondition) == 1;
    }

    /**
     * 翻页查询总行
     *
     * @param param
     * @return
     */
    public long countRiskBlacklistRule(RiskBlacklistRulePageParam param) {
        return riskBlacklistRuleMapper.countRiskBlacklistRule(param);
    }

    /**
     * 翻页查询
     *
     * @param param
     * @return
     */
    public List<RiskBlacklistRule> listRiskBlacklistRule(RiskBlacklistRulePageParam param) {
        return riskBlacklistRuleMapper.listRiskBlacklistRule(param);
    }

}
