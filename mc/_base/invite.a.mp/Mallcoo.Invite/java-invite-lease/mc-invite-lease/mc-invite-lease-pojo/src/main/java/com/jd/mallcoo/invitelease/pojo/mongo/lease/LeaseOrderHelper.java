package com.jd.mallcoo.invitelease.pojo.mongo.lease;

import java.time.LocalDateTime;

/**
 * 租借订单扩展工具类
 * @author mallcoo
 */
public class LeaseOrderHelper {

    /**
     * 记录日志
     *
     * @param entity 租借订单实体
     * @param operator 操作人
     * @param operationInfo 操作信息
     * @param updatorId 修改人ID
     * @param updator 修改人
     */
    public static void log(LeaseOrder entity, String operator, String operationInfo, long updatorId, String updator) {
        if (entity.getLogs() == null) {
            // 在实际使用中，需要确保 logs 列表被初始化
            // 这里不能直接设置，因为可能需要其他初始化逻辑
            return;
        }

        LeaseOrderRecordLog log = new LeaseOrderRecordLog();
        log.setOperation(operator + " ---> " + operationInfo);
        log.setUpdatorId(updatorId);
        log.setUpdator(updator);
        log.setUpdateTime(LocalDateTime.now());

        entity.getLogs().add(log);
    }
}
