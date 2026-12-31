package com.jdd.mallcoo.crm.risk.control.repository;

import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.baomidou.mybatisplus.core.conditions.update.LambdaUpdateWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jdd.mallcoo.crm.risk.control.entity.RiskBlacklistRuleBusiness;
import com.jdd.mallcoo.crm.risk.control.enums.BizStatusEnum;
import com.jdd.mallcoo.crm.risk.control.repository.dao.RiskBlacklistRuleBusinessMapper;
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

    /**
     * 存储的数据类型：1代表项目，2代表业态，3代表商户，4代表积分类型
     *
     * @param groupId
     * @param bizId
     * @param ruleId
     * @param dataType
     * @return
     */
    public RiskBlacklistRuleBusiness getRiskBlacklistRuleBusiness(Long groupId, Long bizId, Long ruleId, Integer dataType) {
        LambdaQueryWrapper<RiskBlacklistRuleBusiness> query = new LambdaQueryWrapper<>();
        query.eq(RiskBlacklistRuleBusiness::getGroupId, groupId)
                .eq(RiskBlacklistRuleBusiness::getBizId, bizId)
                .eq(RiskBlacklistRuleBusiness::getDataType, dataType)
                .eq(RiskBlacklistRuleBusiness::getRuleId, ruleId)
                .eq(RiskBlacklistRuleBusiness::getBizStatus, BizStatusEnum.NORMAL.getCode())
                .last("limit 1");

        return riskBlacklistRuleBusinessMapper.selectOne(query);
    }
}
