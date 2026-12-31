package com.jd.mallcoo.tuan.mp.core.repository.mysql;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.tuan.mp.core.repository.mysql.mapper.OrderItemLogMapper;
import com.jd.mallcoo.tuan.pojo.mysql.entity.OrderItemLog;
import org.apache.commons.lang3.StringUtils;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;

@Repository
public class OrderItemLogRepository extends ServiceImpl<OrderItemLogMapper, OrderItemLog> {
    public boolean insert(OrderItemLog orderItemLog) {
        if (StringUtils.isEmpty(orderItemLog.getId())) {
            orderItemLog.generateId();
        }
        orderItemLog.setTime(LocalDateTime.now());
        return save(orderItemLog);
    }
}
