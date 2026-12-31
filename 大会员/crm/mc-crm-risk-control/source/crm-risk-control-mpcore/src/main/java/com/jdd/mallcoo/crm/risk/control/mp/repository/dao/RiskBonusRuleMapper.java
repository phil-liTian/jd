package com.jdd.mallcoo.crm.risk.control.mp.repository.dao;

import com.baomidou.mybatisplus.core.mapper.BaseMapper;
import com.jdd.mallcoo.crm.risk.control.mp.domain.RiskBonusRulePageParam;
import com.jdd.mallcoo.crm.risk.control.entity.RiskBonusRule;

import java.util.List;

/**
 * <p>
 * 异常积分规则  Mapper 接口
 * </p>
 *
 * @author zzc
 * @since 2020-12-01
 */
public interface RiskBonusRuleMapper extends BaseMapper<RiskBonusRule> {

    long countRiskBonusRule(RiskBonusRulePageParam param);

    List<RiskBonusRule> listRiskBonusRule(RiskBonusRulePageParam param);
}
