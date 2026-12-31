package com.jd.mallcoo.cardvoucher.mp.repository.keep;

import com.jd.mallcoo.cardvoucher.entity.keep.OperatingLogKeep;
import com.jd.mallcoo.cardvoucher.repository.mongo.ExtCardVoucherBaseRepository;
import org.springframework.stereotype.Repository;

/**
 * 日志记录-存档-异步仓储
 * 对应 C#: OperatingLog_KeepRepositoryAsync
 */
@Repository
public class OperatingLogKeepRepository extends ExtCardVoucherBaseRepository<OperatingLogKeep, Long> {
}
