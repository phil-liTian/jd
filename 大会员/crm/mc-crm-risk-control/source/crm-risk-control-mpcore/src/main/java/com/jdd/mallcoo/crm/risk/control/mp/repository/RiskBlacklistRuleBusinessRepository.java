package com.jdd.mallcoo.crm.risk.control.mp.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.LambdaUpdateWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jdd.mallcoo.crm.risk.control.entity.RiskBlacklistRuleBusiness;
import com.jdd.mallcoo.crm.risk.control.enums.BizStatusEnum;
import com.jdd.mallcoo.crm.risk.control.mp.repository.dao.RiskBlacklistRuleBusinessMapper;
import com.jdd.mallcoo.risk.control.common.autofill.Autofill;
import com.jdd.mallcoo.risk.control.common.autofill.AutofillTypeEnum;
import org.springframework.stereotype.Repository;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.time.LocalDateTime;
import java.util.List;

@Repository
public class RiskBlacklistRuleBusinessRepository extends ServiceImpl<RiskBlacklistRuleBusinessMapper, RiskBlacklistRuleBusiness> {
    @Resource
    private RiskBlacklistRuleBusinessMapper riskBlacklistRuleBusinessMapper;

    public List<RiskBlacklistRuleBusiness> getRiskBlacklistRuleBusinessByList(Long projectId, Long ruleId) {
        QueryWrapper<RiskBlacklistRuleBusiness> query = new QueryWrapper<>();
        query.eq("project_id", projectId)
                //.eq("data_type", dateType)
                .eq("rule_id", ruleId)
                .eq("biz_status", BizStatusEnum.NORMAL.getCode());
        return riskBlacklistRuleBusinessMapper.selectList(query);
    }

    public boolean updateDelete(Long projectId, long ruleId, List<Long> noDeleteIds) {
        CMSUserDTO user = AuthContextUtil.getCurrentUser();
        LambdaUpdateWrapper<RiskBlacklistRuleBusiness> updateWrapper = new LambdaUpdateWrapper<RiskBlacklistRuleBusiness>()
                .eq(RiskBlacklistRuleBusiness::getProjectId, projectId)
                .eq(RiskBlacklistRuleBusiness::getRuleId, ruleId)
                .eq(RiskBlacklistRuleBusiness::getBizStatus, BizStatusEnum.NORMAL.getCode());
        if (!CollectionUtils.isEmpty(noDeleteIds)) {
            updateWrapper.notIn(RiskBlacklistRuleBusiness::getBizId, noDeleteIds);
        }

        updateWrapper.set(RiskBlacklistRuleBusiness::getBizStatus, BizStatusEnum.DELETED.getCode())
                .set(RiskBlacklistRuleBusiness::getUpdater, user.getName())
                .set(RiskBlacklistRuleBusiness::getUpdaterId, user.getId())
                .set(RiskBlacklistRuleBusiness::getUpdateTime, LocalDateTime.now());
        return riskBlacklistRuleBusinessMapper.update(null, updateWrapper) > 0;
    }

    public RiskBlacklistRuleBusiness getRiskBlacklistRuleBusiness(Long groupId, Long bizId, Long ruleId, Integer dataType) {
        LambdaQueryWrapper<RiskBlacklistRuleBusiness> query = new LambdaQueryWrapper<>();
        query.eq(RiskBlacklistRuleBusiness::getGroupId, groupId)
                .eq(RiskBlacklistRuleBusiness::getBizId, bizId)
                .eq(RiskBlacklistRuleBusiness::getDataType, dataType)
                .eq(RiskBlacklistRuleBusiness::getRuleId, ruleId)
                .orderByAsc(RiskBlacklistRuleBusiness::getBizStatus)
                .last("limit 1");

        return riskBlacklistRuleBusinessMapper.selectOne(query);
    }

    @Autofill(type = AutofillTypeEnum.INSERT)
    public boolean insert(RiskBlacklistRuleBusiness obj) {
        return riskBlacklistRuleBusinessMapper.insert(obj) > 0;
    }

    @Autofill(type = AutofillTypeEnum.UPDATE)
    public boolean update(RiskBlacklistRuleBusiness obj) {
        return riskBlacklistRuleBusinessMapper.updateById(obj) > 0;
    }
}
