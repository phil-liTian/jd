package com.jd.mallcoo.cardvoucher.ts.repository.log;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.cardvoucher.entity.log.OperatingLog;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

/**
 * 操作日志仓储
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

    public void deleteByOperatingTimeBefore(LocalDateTime sixMonthsAgo) {
        QueryWrapper<OperatingLog> qw = new QueryWrapper<>();
        qw.le("OperatingTime", sixMonthsAgo);
        delete(qw);
    }
}
