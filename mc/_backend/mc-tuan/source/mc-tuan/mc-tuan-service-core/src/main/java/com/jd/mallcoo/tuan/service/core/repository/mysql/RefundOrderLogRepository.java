package com.jd.mallcoo.tuan.service.core.repository.mysql;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.tuan.service.core.repository.mysql.mapper.RefundOrderLogMapper;
import com.jd.mallcoo.tuan.pojo.mysql.entity.RefundOrderLog;
import org.apache.commons.lang3.StringUtils;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

@Repository
public class RefundOrderLogRepository extends ServiceImpl<RefundOrderLogMapper, RefundOrderLog> {
    public boolean insertRefundOrderLog(RefundOrderLog refundOrderLog) {
        if (StringUtils.isEmpty(refundOrderLog.getId())) {
            refundOrderLog.generateId();
        }
        refundOrderLog.setCreateTime(LocalDateTime.now());
        return save(refundOrderLog);
    }
}
