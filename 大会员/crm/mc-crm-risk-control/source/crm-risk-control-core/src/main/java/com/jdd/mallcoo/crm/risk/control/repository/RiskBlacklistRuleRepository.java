package com.jdd.mallcoo.crm.risk.control.repository;

import com.alibaba.fastjson.JSON;
import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jdd.mallcoo.crm.risk.control.entity.RiskBlacklistRule;
import com.jdd.mallcoo.crm.risk.control.enums.BizStatusEnum;
import com.jdd.mallcoo.crm.risk.control.repository.dao.RiskBlacklistRuleMapper;
import org.apache.commons.lang3.StringUtils;
import org.springframework.stereotype.Controller;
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
        LambdaQueryWrapper<RiskBlacklistRule> query = new LambdaQueryWrapper<>();
        query.eq(RiskBlacklistRule::getGroupId, groupId)
                .eq(RiskBlacklistRule::getBizStatus, BizStatusEnum.NORMAL.getCode());
        if (projectId != null && projectId > 0) {
            query.eq(RiskBlacklistRule::getProjectId, projectId);
        }
        return riskBlacklistRuleMapper.selectList(query);
    }

    public List<RiskBlacklistRule> getRiskBlacklistRuleByIds(Long groupId) {
        try {

            LocalDateTime now = LocalDateTime.now();
            LambdaQueryWrapper<RiskBlacklistRule> query = new LambdaQueryWrapper<>();
            query.eq(RiskBlacklistRule::getGroupId, groupId)
                    .le(RiskBlacklistRule::getStartTime, now)
                    .gt(RiskBlacklistRule::getEndTime, now)
                    .eq(RiskBlacklistRule::getBizStatus, BizStatusEnum.NORMAL.getCode())
                    .eq(RiskBlacklistRule::getProjectId, 0L);

            query.select(RiskBlacklistRule::getCreaterType,
                    RiskBlacklistRule::getId,
                    RiskBlacklistRule::getGroupId,
                    RiskBlacklistRule::getProjectId,
                    RiskBlacklistRule::getRuleName,
                    RiskBlacklistRule::getRuleType,
                    RiskBlacklistRule::getBlackRuleList,
                    RiskBlacklistRule::getStartTime,
                    RiskBlacklistRule::getEndTime,
                    RiskBlacklistRule::getLimitMark,
                    RiskBlacklistRule::getApplyShop,
                    RiskBlacklistRule::getCboList,
                    RiskBlacklistRule::getApplyRangeAddbonus,
                    RiskBlacklistRule::getApplyRangeUsebonus,
                    RiskBlacklistRule::getBonusSource);

            var list = riskBlacklistRuleMapper.selectList(query);
            if (!CollectionUtils.isEmpty(list)) {
                return list;
            } else {
                return new ArrayList<>();
            }
        } catch (Exception e) {
            return new ArrayList<>();
        }


    }

    public List<RiskBlacklistRule> getRiskBlacklistRuleByIds(Long groupId, Long projectId, String ids) {
        if (projectId == null) {
            projectId = 0L;
        }
        if (StringUtils.isBlank(ids)) {
            return new ArrayList<>();
        }
        List<Long> ruleIds = JSON.parseArray(ids, Long.class);
        if (CollectionUtils.isEmpty(ruleIds)) {
            return new ArrayList<>();
        }
        LocalDateTime now = LocalDateTime.now();
        LambdaQueryWrapper<RiskBlacklistRule> query = new LambdaQueryWrapper<>();
        query.eq(RiskBlacklistRule::getGroupId, groupId)
                .in(RiskBlacklistRule::getId, ruleIds)
                .le(RiskBlacklistRule::getStartTime, now)
                .gt(RiskBlacklistRule::getEndTime, now)
                .eq(RiskBlacklistRule::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .eq(RiskBlacklistRule::getProjectId, projectId);
        query.select(RiskBlacklistRule::getCreaterType,
                RiskBlacklistRule::getId,
                RiskBlacklistRule::getGroupId,
                RiskBlacklistRule::getProjectId,
                RiskBlacklistRule::getRuleName,
                RiskBlacklistRule::getRuleType,
                RiskBlacklistRule::getBlackRuleList,
                RiskBlacklistRule::getStartTime,
                RiskBlacklistRule::getEndTime,
                RiskBlacklistRule::getLimitMark,
                RiskBlacklistRule::getApplyShop,
                RiskBlacklistRule::getCboList,
                RiskBlacklistRule::getApplyRangeAddbonus,
                RiskBlacklistRule::getApplyRangeUsebonus,
                RiskBlacklistRule::getBonusSource);

        var list = riskBlacklistRuleMapper.selectList(query);
        if (!CollectionUtils.isEmpty(list)) {
            return list;
        } else {
            return new ArrayList<>();
        }
    }

    /**
     * 黑名单限制规则 0：未设置，1：禁止开卡，2：禁止增加积分（消费），3：禁止增加积分（其他），4：禁止使用积分，5：积分需要审核
     *
     * @param groupId
     * @param ruleIds
     * @param blackRuleList
     * @return
     */
    public List<RiskBlacklistRule> getRiskBlacklistRuleByIdsList(Long groupId, Long projectId, List<Long> ruleIds, Integer blackRuleList) {
        List<Long> projecIds = new ArrayList<>();
        projecIds.add(projectId);
        projecIds.add(0L);

        LambdaQueryWrapper<RiskBlacklistRule> query = new LambdaQueryWrapper<>();
        query.eq(RiskBlacklistRule::getGroupId, groupId)
                .in(RiskBlacklistRule::getId, ruleIds)
                .in(RiskBlacklistRule::getProjectId, projecIds)
                .eq(RiskBlacklistRule::getBlackRuleList, blackRuleList)
                .eq(RiskBlacklistRule::getBizStatus, BizStatusEnum.NORMAL.getCode());
        return riskBlacklistRuleMapper.selectList(query);
    }

    public RiskBlacklistRule selectById(long id) {
        return riskBlacklistRuleMapper.selectById(id);
    }
}
