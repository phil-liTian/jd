package com.jd.mallcoo.cardvoucher.ts.service.logr;

import com.jd.mallcoo.cardvoucher.entity.log.KeepLog;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

/**
 * 卡券大数据表切割留存日志-仓储
 * 对应 C#: KeepLogRepositoryAsync
 */
@Repository
public class KeepLogRepository extends ExtCardVoucherBaseRepository<KeepLog, Long> {
}
