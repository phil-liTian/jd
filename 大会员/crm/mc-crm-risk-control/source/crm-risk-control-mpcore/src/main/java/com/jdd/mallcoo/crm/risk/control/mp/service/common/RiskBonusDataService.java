package com.jdd.mallcoo.crm.risk.control.mp.service.common;

/**
 * 异常积分
 *
 * @author yuanchengman
 * @date 2020-12-09
 */
public interface RiskBonusDataService {
    /**
     * 查询异常积分待审核数量
     *
     * @param groupId   集团id
     * @param projectId 项目id
     * @return
     */
    long getRiskBonusAuditCount(Long groupId, Long projectId);
}
