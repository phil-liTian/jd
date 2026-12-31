package com.jd.mallcoo.tuan.api.core.repository.mysql;


import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.core.metadata.IPage;
import com.baomidou.mybatisplus.extension.plugins.pagination.Page;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.tuan.api.core.repository.mysql.mapper.OrderMapper;
import com.jd.mallcoo.tuan.common.enums.OrderStatus;
import com.jd.mallcoo.tuan.common.enums.TuanType;
import com.jd.mallcoo.tuan.pojo.mysql.entity.Order;
import org.springframework.stereotype.Repository;

import java.util.ArrayList;
import java.util.List;

@Repository
public class OrderRepository extends ServiceImpl<OrderMapper, Order> {

    public Order getOrder(String id) {
        return baseMapper.selectById(id);

    }

    public List<Order> getUserOrdersSortById(long mallId, long userId, int count, String cutId, List<Integer> orderstatus, int pageIndex, boolean isWxMin) {
        LambdaQueryWrapper<Order> queryWrapper = new LambdaQueryWrapper<>();
        if (isWxMin) {
            if (orderstatus != null && !orderstatus.isEmpty()) {
                queryWrapper.in(Order::getOrderStatus, orderstatus);
            }
            queryWrapper.eq(Order::getMallId, mallId)
                    .eq(Order::getUserId, userId);
            // 小程序里
            if (cutId == null || cutId.isEmpty()) {
                queryWrapper.orderByDesc(Order::getId);
            } else {

                queryWrapper.lt(Order::getId, cutId)
                        .orderByDesc(Order::getId);
            }
        } else {
            // 拼团仅在小程序内展示，添加团购状态筛选
            List<TuanType> tuanTypeList = new ArrayList<>();
            tuanTypeList.add(TuanType.Common);
            tuanTypeList.add(TuanType.Flash);

            queryWrapper.in(Order::getTuanType, tuanTypeList);
            queryWrapper.eq(Order::getMallId, mallId)
                    .eq(Order::getUserId, userId)
                    .eq(Order::getUsedScore, 0);

            if (cutId == null || cutId.isEmpty()) {
                queryWrapper.orderByDesc(Order::getId);
            } else {
                queryWrapper.lt(Order::getId, cutId)
                        .orderByDesc(Order::getId);
            }
        }

        Page<Order> page = new Page<>(pageIndex, count);
        IPage<Order> orderPage = this.page(page, queryWrapper);
        return orderPage.getRecords();
    }
}
