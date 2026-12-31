package com.jdd.mallcoo.crm.risk.control.mp.repository;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jdd.mallcoo.crm.risk.control.mp.domain.RiskBonusRulePageParam;
import com.jdd.mallcoo.crm.risk.control.entity.RiskBonusRule;
import com.jdd.mallcoo.crm.risk.control.mp.repository.dao.RiskBonusRuleMapper;
import com.jdd.mallcoo.risk.control.common.autofill.Autofill;
import com.jdd.mallcoo.risk.control.common.autofill.AutofillTypeEnum;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Repository;

import javax.validation.constraints.NotNull;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-02
 */
@Repository
public class RiskBonusRuleRepository extends ServiceImpl<RiskBonusRuleMapper, RiskBonusRule> {
    @Autowired
    private RiskBonusRuleMapper mapper;

    @Autofill
    public boolean insert(@NotNull RiskBonusRule entity){
        return super.save(entity);
    }

    @Autofill(type = AutofillTypeEnum.UPDATE)
    @Override
    public boolean updateById(@NotNull RiskBonusRule entity){
        return super.updateById(entity);
    }

    public long countRiskBonusRule(RiskBonusRulePageParam param) {
        return mapper.countRiskBonusRule(param);
    }

    public List<RiskBonusRule> listRiskBonusRule(RiskBonusRulePageParam param) {
        return mapper.listRiskBonusRule(param);
    }
}
