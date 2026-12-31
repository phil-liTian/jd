package com.jd.mallcoo.service.core.repository.logz;

import com.jd.mallcoo.pojo.logz.OperatingLog;
import com.jd.mallcoo.service.core.repository.base.CouponExtBaseRepository;
import org.springframework.stereotype.Repository;

/**
 * 数据操作记录日志 - 仓储
 */
@Repository
public class OperatingLogRepository extends CouponExtBaseRepository<OperatingLog, String> {

    /**
     * 新增操作日志
     *
     * @param operatingLog 操作日志实体
     */
    public void add(OperatingLog operatingLog) {
        this.insert(operatingLog);
    }
}
