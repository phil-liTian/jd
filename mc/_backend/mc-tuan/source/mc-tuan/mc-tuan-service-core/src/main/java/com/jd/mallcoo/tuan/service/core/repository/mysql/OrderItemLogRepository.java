package com.jd.mallcoo.tuan.service.core.repository.mysql;


import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.tuan.service.core.repository.mysql.mapper.OrderItemLogMapper;
import com.jd.mallcoo.tuan.pojo.mysql.entity.OrderItemLog;
import org.springframework.stereotype.Repository;

@Repository
public class OrderItemLogRepository extends ServiceImpl<OrderItemLogMapper, OrderItemLog> {
}
