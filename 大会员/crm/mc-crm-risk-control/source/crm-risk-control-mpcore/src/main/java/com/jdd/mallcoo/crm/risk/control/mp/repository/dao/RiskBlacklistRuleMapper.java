package com.jdd.mallcoo.crm.risk.control.mp.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jdd.mallcoo.crm.risk.control.entity.RiskBlacklistRule;
import com.jdd.mallcoo.crm.risk.control.entity.RiskBonusRule;
import com.jdd.mallcoo.crm.risk.control.mp.domain.RiskBlacklistRulePageParam;
import com.jdd.mallcoo.crm.risk.control.mp.domain.RiskBonusRulePageParam;

import java.util.List;

public interface RiskBlacklistRuleMapper extends BaseMapper<RiskBlacklistRule> {
    long countRiskBlacklistRule(RiskBlacklistRulePageParam param);

    List<RiskBlacklistRule> listRiskBlacklistRule(RiskBlacklistRulePageParam param);
}
