package com.jdd.mallcoo.crm.risk.control.repository;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jdd.mallcoo.crm.risk.control.entity.RiskBonusRule;
import com.jdd.mallcoo.crm.risk.control.repository.dao.RiskBonusRuleMapper;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-02
 */
@Repository
public class RiskBonusRuleRepository extends ServiceImpl<RiskBonusRuleMapper, RiskBonusRule> {
    @Autowired
    private RiskBonusRuleMapper mapper;

    public List<RiskBonusRule> listByGroupIdProjectId(Long groupId, Long projectId, LocalDateTime actionTime) {
        return mapper.selectListByGroupIdProjectId(groupId, projectId, actionTime);
    }
}
