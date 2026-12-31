package com.jd.mallcoo.cardvoucher.coupon.api.repository.log;

import com.jd.mallcoo.cardvoucher.entity.log.OperatingLog;
import com.jd.mallcoo.cardvoucher.enums.Log.LogType;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

/**
 * 日志记录 - 仓储
 * 对应 C#: OperatingLogRepositoryAsync (Mc.Coupon.API.Repository.Log)
 */
@Repository
public class OperatingLogRepository extends ExtCardVoucherBaseRepository<OperatingLog, Long> {

    /**
     * 新增操作日志
     *
     * @param operatingLog 操作日志实体
     */
    void add(OperatingLog operatingLog) {
        insert(operatingLog);
    }

    /**
     * 新增操作日志（简化版）
     *
     * @param mallID    商场ID
     * @param userID    用户ID
     * @param userName  用户名
     * @param logType   日志类型
     * @param content   日志内容
     * @param errorMsg  错误消息
     * @param tableName 表名
     */
    public void addLog(long mallID, long userID, String userName, 
                       LogType logType,
                       String content, String errorMsg, String tableName) {
        OperatingLog log = new OperatingLog();
        log.setMallID(mallID);
        log.setOperatingID(userID);
        log.setOperatingName(userName);
        log.setType(logType.getCode());
        log.setContentAfter(content);
        log.setTableName(tableName);
        insert(log);
    }

    /**
     * 新增操作日志（带内容前后对比）
     *
     * @param mallID       商场ID
     * @param userID       用户ID
     * @param userName     用户名
     * @param logType      日志类型
     * @param contentAfter 修改后内容
     * @param errorMessage 错误消息
     * @param tableName    表名
     */
    public void addLogWithContent(long mallID, long userID, String userName,
                                  LogType logType,
                                  String contentAfter, String errorMessage,
                                  String tableName) {
        OperatingLog log = new OperatingLog();
        log.setMallID(mallID);
        log.setOperatingID(userID);
        log.setOperatingName(userName);
        log.setType(logType.getCode());
        log.setTableName(tableName);
        if (contentAfter != null) {
            log.setContentAfter(contentAfter);
        }
        insert(log);
    }
}
