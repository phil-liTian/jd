package com.jd.mallcoo.cardvoucher.mp.repository.log;

import com.jd.mallcoo.cardvoucher.entity.log.OperatingLog;
import com.jd.mallcoo.cardvoucher.enums.Log.LogType;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

/**
 * 日志记录-异步仓储
 * 对应 C#: OperatingLogRepositoryAsync
 */
@Repository
public class OperatingLogRepository extends ExtCardVoucherBaseRepository<OperatingLog, Long> {

    /**
     * 新增操作日志
     *
     * @param ol 操作日志实体
     */
    public void add(OperatingLog ol) {
        insert(ol);
    }

    public void addLog(long mallID,Long groupID, long createID, String createName, LogType logType, String newRule, String contentAfter, String tableName) {
        OperatingLog log = new OperatingLog();
        log.setMallID(mallID);
        log.setGroupID(groupID);
        log.setType(logType.getCode());
        log.setTableName(tableName);
        log.setContentBefore(contentAfter);
        log.setContentAfter(newRule);
        log.setOperatingID(createID);
        log.setOperatingName(createName);
        insert(log);
    }
}
