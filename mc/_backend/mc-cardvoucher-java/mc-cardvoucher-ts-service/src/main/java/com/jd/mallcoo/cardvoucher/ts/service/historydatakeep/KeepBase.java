package com.jd.mallcoo.cardvoucher.ts.service.historydatakeep;

import com.jd.mallcoo.cardvoucher.entity.log.KeepLog;
import com.jd.mallcoo.cardvoucher.ts.service.logr.KeepLogRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

/**
 * 留存历史数据 基础
 */
@Component
public class KeepBase {

    @Autowired
    private KeepLogRepository keepLogRepository;

    /**
     * 每次获取的最大数据条数20000
     */
    protected final int maxCount = 20000;

    /**
     * 新增操作日志
     *
     * @param traceID         追踪ID
     * @param operationCount  本次操作的数据量
     * @param desc            本次操作描述
     */
    protected void log(String traceID, int operationCount, String desc, Class<?> entityClass) {
        KeepLog entity = new KeepLog();
        entity.setTraceID(traceID);
        entity.setTableName(entityClass.getSimpleName());
        entity.setOperationCount(operationCount);
        entity.setDesc(desc);
        keepLogRepository.insert(entity);
    }
}
