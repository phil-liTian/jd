package com.jdd.mallcoo.crm.risk.control.service;

import com.jdd.mallcoo.crm.risk.control.contract.request.RiskUserAuditHistoryInsertRequest;
import com.jdd.mallcoo.crm.risk.control.entity.RiskUserAuditHistory;
import com.jdd.mallcoo.crm.risk.control.entity.json.RiskConsume;
import com.jdd.mallcoo.crm.risk.control.objmapping.RiskUserAuditHistoryMapping;
import com.jdd.mallcoo.crm.risk.control.repository.RiskUserAuditHistoryRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import javax.validation.constraints.NotNull;

/**
 * 异常用户待审核
 *
 * @author YUANCHENGMAN
 * @date 2020-12-02
 */
@Service
public class RiskUserAuditHistoryService {
    @Autowired
    private RiskUserAuditHistoryRepository riskUserAuditHistoryRepository;

    public boolean insert(@NotNull RiskUserAuditHistoryInsertRequest request) {
        // 产品说不判重，同一项目同一用户同一种异常原因，标记两次就生成两条记录
        RiskUserAuditHistory entity = RiskUserAuditHistoryMapping.INSTANCE.toEntity(request);
        if (!CollectionUtils.isEmpty(entity.getRiskConsumeList())) {
            for (RiskConsume riskConsume : entity.getRiskConsumeList()) {
                riskConsume.setProjectId(entity.getProjectId());
            }
        }

        return riskUserAuditHistoryRepository.insert(entity);
    }
}
