package com.jd.mallcoo.cardvoucher.coupon.api.service.log;

import com.jd.mallcoo.cardvoucher.coupon.api.repository.log.ElapsedTimeLogRepository;
import com.jd.mallcoo.cardvoucher.entity.log.ElapsedTimeLog;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.List;

/**
 * 日志Service
 * 对应 C#: Mc.Coupon.API.Service.Log.LogService
 */
@Service
public class LogService {

    private static LogService instance;

    @Autowired
    private ElapsedTimeLogRepository elapsedTimeLogRepository;

    private LogService() {
    }



    /**
     * 耗时日志赋值给实体
     *
     * @param refID        关联的唯一ID（券ID、券模板ID等）
     * @param typeName     关联类别名（接口名、表名、Job名等）
     * @param time         耗时（单位：毫秒）
     * @param operatingMsg 操作描述
     * @return 耗时日志实体
     */
    public ElapsedTimeLog addToETLEntity(String refID, String typeName, long time, String operatingMsg) {
        ElapsedTimeLog entity = new ElapsedTimeLog();
        entity.setRefID(refID);
        entity.setTypeName(typeName);
        entity.setTime(time);
        entity.setOperatingMsg(operatingMsg);
        return entity;
    }

    /**
     * 增加单条耗时日志到数据库中
     *
     * @param entity 耗时日志实体
     */
    public void addETL(ElapsedTimeLog entity) {
        if (entity != null) {
            elapsedTimeLogRepository.save(entity);
        }
    }

    /**
     * 耗时日志批量新增到数据库中
     *
     * @param etlList 耗时日志实体集合
     */
    public void addBatchETL(List<ElapsedTimeLog> etlList) {
        if (etlList != null && !etlList.isEmpty()) {
            elapsedTimeLogRepository.addBatch(etlList);
        }
    }
}
