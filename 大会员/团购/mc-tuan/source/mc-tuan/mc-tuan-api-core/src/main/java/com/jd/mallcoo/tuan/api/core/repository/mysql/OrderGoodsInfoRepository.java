package com.jd.mallcoo.tuan.api.core.repository.mysql;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.tuan.api.core.repository.mysql.mapper.OrderGoodsInfoMapper;
import com.jd.mallcoo.tuan.pojo.mysql.entity.OrderGoodsInfo;
import org.springframework.stereotype.Repository;

import java.util.List;

@Repository
public class OrderGoodsInfoRepository extends ServiceImpl<OrderGoodsInfoMapper, OrderGoodsInfo> {
    public List<OrderGoodsInfo> GetGoodsInfosByOrderItemIds(List<String> orderItemIds) {
        if (orderItemIds == null || orderItemIds.isEmpty()) {
            return null;
        }
        return lambdaQuery().in(OrderGoodsInfo::getOrderItemId, orderItemIds).list();
    }
}
