package com.jd.mallcoo.tuan.task.core.repository.mysql;

import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.tuan.pojo.mysql.entity.OrderGoodsInfo;
import com.jd.mallcoo.tuan.task.core.repository.mysql.mapper.OrderGoodsInfoMapper;
import org.springframework.stereotype.Repository;

import java.util.List;

@Repository
public class OrderGoodsInfoRepository extends ServiceImpl<OrderGoodsInfoMapper, OrderGoodsInfo> {

    public List<OrderGoodsInfo> getGoodsInfosByOrderItemIds(List<String> orderItemIds) {
        if (orderItemIds == null || orderItemIds.isEmpty()) {
            return null;
        }
        return lambdaQuery().in(OrderGoodsInfo::getOrderItemId, orderItemIds).list();
    }

    /**
     * 根据ids获取订单商品信息列表
     * @param ids ID列表
     * @return 订单商品信息列表
     */
    public List<OrderGoodsInfo> getGoodsInfosByIds(List<Long> ids) {
        if (ids == null || ids.isEmpty())
            return null;

        return lambdaQuery().in(OrderGoodsInfo::getId, ids).list();

    }
}
