package com.jd.mallcoo.cardvoucher.mp.service.log.oplog;

import com.jd.mallcoo.cardvoucher.entity.log.OperatingLog;
import com.jd.mallcoo.cardvoucher.enums.Log.LogType;
import com.jd.mallcoo.cardvoucher.mp.repository.log.OperatingLogRepository;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Component;

@Component
public class OpLogWriter {

    private static final Logger LOGGER = LoggerFactory.getLogger(OpLogWriter.class);

    private final OperatingLogRepository operatingLogRepository;

    public OpLogWriter(OperatingLogRepository operatingLogRepository) {
        this.operatingLogRepository = operatingLogRepository;
    }

    public void write(String table, LogType type, String contentBefore, String contentAfter,
                      long operatingId, String operatingName) {
        try {
            OperatingLog log = new OperatingLog();
            log.setTableName(table);
            log.setType(type.getCode());
            log.setContentBefore(contentBefore);
            log.setContentAfter(contentAfter);
            log.setOperatingID(operatingId);
            log.setOperatingName(operatingName == null ? "" : operatingName);
            operatingLogRepository.insert(log);
        } catch (Exception e) {
            LOGGER.error("Failed to write operating log for table {}", table, e);
        }
    }
}
