package com.jd.mallcoo.cardvoucher.coupon.api.repository.log;

import com.jd.mallcoo.cardvoucher.entity.log.ElapsedTimeLog;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * 耗时日志记录 - 仓储
 * 对应 C#: ElapsedTimeLogRepositoryAsync (Mc.Coupon.API.Repository.Log)
 */
@Repository
public class ElapsedTimeLogRepository extends ExtCardVoucherBaseRepository<ElapsedTimeLog, String> {

    /**
     * 批量新增日志
     *
     * @param etlList 实体集合
     */
    public void addBatch(List<ElapsedTimeLog> etlList) {
        insertBatch(etlList);
    }

    public void save(ElapsedTimeLog entity) {
        insert(entity);
    }
}
