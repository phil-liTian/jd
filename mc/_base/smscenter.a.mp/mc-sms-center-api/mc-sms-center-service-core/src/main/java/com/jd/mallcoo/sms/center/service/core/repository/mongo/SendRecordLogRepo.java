package com.jd.mallcoo.sms.center.service.core.repository.mongo;

import com.jd.mallcoo.sms.center.common.enums.sendRecord.SendRecordLogStatusEnum;
import com.jd.mallcoo.sms.center.pojo.mongo.SendRecord.SendRecordLog;
import org.springframework.stereotype.Repository;

/**
 * @author liuxiaoqing45
 * @date 2024-07-25
 */
@Repository
public class SendRecordLogRepo extends SMSCenterBaseRepo<SendRecordLog, Long> {
    /**
     * 添加日志
     * @param mallId 项目ID
     * @param recordId 记录id
     * @param status 操作枚举
     */
    public void addLog(long mallId, long recordId, String thirdMsgId, SendRecordLogStatusEnum status, String operationDesc, String thirdLog) {
        SendRecordLog log=new SendRecordLog();
        log.setMallId(mallId);
        log.setRecordId(recordId);
        log.setThirdMsgId(thirdMsgId);
        log.setStatus(status);
        log.setOperationDesc(operationDesc);
        log.setThirdLog(thirdLog);
        save(log);
    }
}
