package com.jdd.mallcoo.crm.risk.control.mp.service;

import com.jdd.mallcoo.crm.risk.control.mp.service.common.RiskBonusDataService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

/**
 * @author yuanchengman
 * @date 2020-12-16
 */
@Service
public class RiskBonusService {

    @Autowired
    private RiskBonusDataService riskBonusDataService;

    /**
     * 查询异常积分待审核数量
     *
     * @param groupId   集团id
     * @param projectId 项目id
     * @return
     */
    public long getRiskBonusAuditCount(Long groupId, Long projectId) {
        return riskBonusDataService.getRiskBonusAuditCount(groupId, projectId);
    }
}
