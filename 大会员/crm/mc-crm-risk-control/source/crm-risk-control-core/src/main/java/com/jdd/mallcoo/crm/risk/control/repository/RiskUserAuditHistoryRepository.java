package com.jdd.mallcoo.crm.risk.control.repository;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jdd.mallcoo.crm.risk.control.entity.RiskUserAuditHistory;
import com.jdd.mallcoo.crm.risk.control.repository.dao.RiskUserAuditHistoryMapper;
import com.jdd.mallcoo.risk.control.common.autofill.Autofill;
import com.jdd.mallcoo.risk.control.common.autofill.AutofillTypeEnum;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Repository;

import javax.validation.constraints.NotNull;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-02
 */
@Repository
public class RiskUserAuditHistoryRepository extends ServiceImpl<RiskUserAuditHistoryMapper, RiskUserAuditHistory> {
    @Autowired
    private RiskUserAuditHistoryMapper mapper;

    @Autofill
    public boolean insert(@NotNull RiskUserAuditHistory entity) {
        return super.save(entity);
    }

    @Autofill(type = AutofillTypeEnum.UPDATE)
    @Override
    public boolean updateById(@NotNull RiskUserAuditHistory entity) {
        return super.updateById(entity);
    }
}
