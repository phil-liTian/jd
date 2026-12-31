package com.jd.paas.custom.service.core.repository.mongo.enterprise;

import com.jd.paas.custom.common.enums.DBConst;
import com.jd.paas.custom.pojo.mongo.enterprise.EnterpriseLevelChangeLog;
import com.jd.paas.custom.service.core.repository.mongo.GrandJoyBaseRepository;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * @Author Liu-Peng
 * @Date 2026/8/13
 * @Desc 企业等级变更记录同步仓储（service-core 外部同步专用）
 * 与 mp-core EnterpriseLevelChangeLogRepository 操作同一集合，仅提供同步所需的写入面：
 * 变更记录全程留痕、不可篡改、不可删除，故此处只暴露 insert。
 * service-core GrandJoyBaseRepository 未提供 saveEntity，新增走 getMongoTemplate().insert。
 */
@Repository
public class EnterpriseLevelChangeLogSyncRepository extends GrandJoyBaseRepository<EnterpriseLevelChangeLog, Long> {

    /**
     * 新增等级变更记录（外部同步专用：变更来源=接口、操作人=系统，creator/updator 由调用方传入合成操作人）
     */
    public EnterpriseLevelChangeLog insert(EnterpriseLevelChangeLog log, long operatorId, String operator) {
        log.setCreatorId(operatorId);
        log.setCreator(operator);
        log.setUpdatorId(operatorId);
        log.setUpdator(operator);
        log.setCreateTime(LocalDateTime.now());
        log.setUpdateTime(LocalDateTime.now());
        log.setDel(false);
        return this.getMongoTemplate().insert(log);
    }
}
