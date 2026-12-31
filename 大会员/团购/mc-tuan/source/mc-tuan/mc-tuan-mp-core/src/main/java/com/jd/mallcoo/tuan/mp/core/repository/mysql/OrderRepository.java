package com.jd.mallcoo.tuan.mp.core.repository.mysql;


import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.extension.plugins.pagination.Page;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.tuan.common.enums.CommonEnum;
import com.jd.mallcoo.tuan.common.enums.GroupStatus;
import com.jd.mallcoo.tuan.common.enums.OrderStatus;
import com.jd.mallcoo.tuan.mp.contract.request.OrderListViewRequest;
import com.jd.mallcoo.tuan.mp.core.repository.mysql.mapper.OrderMapper;
import com.jd.mallcoo.tuan.pojo.mysql.entity.Order;
import io.micrometer.common.util.StringUtils;
import org.springframework.stereotype.Repository;

import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.util.Arrays;

@Repository
public class OrderRepository extends ServiceImpl<OrderMapper, Order> {

    public Page<Order> getList(long mallID, OrderListViewRequest request) {
        LambdaQueryWrapper<Order> wrapper = new LambdaQueryWrapper<>();

        // 商城ID
        wrapper.eq(Order::getMallId, mallID);

        // 创建时间范围
        if (StringUtils.isNotEmpty(request.getBeginCreateTime())) {
            LocalDateTime beginTime = LocalDate.parse(request.getBeginCreateTime())
                    .atTime(LocalTime.MIN);
            wrapper.ge(Order::getCreateTime, beginTime);
        }
        if (StringUtils.isNotEmpty(request.getEndCreateTime())) {
            LocalDateTime endTime = LocalDate.parse(request.getEndCreateTime())
                    .atTime(LocalTime.MAX);
            wrapper.le(Order::getCreateTime, endTime);
        }

        // 支付时间范围
        if (StringUtils.isNotEmpty(request.getBeginPayTime())) {
            LocalDateTime beginTime = LocalDate.parse(request.getBeginPayTime())
                    .atTime(LocalTime.MIN);
            wrapper.ge(Order::getPayTime, beginTime);
        }
        if (StringUtils.isNotEmpty(request.getEndPayTime())) {
            LocalDateTime endTime = LocalDate.parse(request.getEndPayTime())
                    .atTime(LocalTime.MAX);
            wrapper.le(Order::getPayTime, endTime);
        }

        // ID模糊查询
        if (StringUtils.isNotEmpty(request.getId())) {
            wrapper.like(Order::getId, request.getId());
        }

        // 团ID
        if (StringUtils.isNotEmpty(request.getTuanId())) {
            wrapper.eq(Order::getTuanId, Long.parseLong(request.getTuanId()));
        }

        // 订单状态
        if (StringUtils.isNotEmpty(request.getOrderStatus())) {
            int os = Integer.parseInt(request.getOrderStatus());
            OrderStatus anEnum = CommonEnum.getEnum(os, OrderStatus.class);
            switch (anEnum) {
                case Created:
                    wrapper.eq(Order::getOrderStatus, OrderStatus.Created.getCode());
                    break;
                case UserCanceled:
                    wrapper.in(Order::getOrderStatus, Arrays.asList(OrderStatus.UserCanceled.getCode(), OrderStatus.Expire.getCode(), OrderStatus.ScoreDeductFailed.getCode(), OrderStatus.GroupExpire.getCode()));
                    break;
                case Payed:
                    wrapper.in(Order::getOrderStatus, Arrays.asList(OrderStatus.Payed.getCode(), OrderStatus.WaitDelivery.getCode(), OrderStatus.Deliveried.getCode(), OrderStatus.DeliveryFailed.getCode()));
                    break;
                default:
                    break;
            }
        }

        // 支付类型
        if (StringUtils.isNotEmpty(request.getPayType())) {
            wrapper.eq(Order::getPayChannel, Integer.parseInt(request.getPayType()));
        }

        // 手机号
        if (StringUtils.isNotEmpty(request.getKeyword())) {
            wrapper.eq(Order::getUserMobile, request.getKeyword());
        }

        // 团购名称
        if (StringUtils.isNotEmpty(request.getOrderName())) {
            wrapper.like(Order::getTuanName, request.getOrderName());
        }

        // 团购类型
        if (StringUtils.isNotEmpty(request.getTuanType())) {
            wrapper.eq(Order::getTuanType, Integer.parseInt(request.getTuanType()));
        }

        // 组团状态
        if (StringUtils.isNotEmpty(request.getGroupStatus())) {
            int gs = Integer.parseInt(request.getGroupStatus());
            GroupStatus anEnum = CommonEnum.getEnum(gs, GroupStatus.class);
            switch (anEnum) {
                case SpellSuccess:
                    wrapper.eq(Order::getGroupStatus, GroupStatus.SpellSuccess.getCode());
                    break;
                case SpellFailed:
                    wrapper.eq(Order::getGroupStatus, GroupStatus.SpellFailed.getCode());
                    break;
                case Spelling:
                    wrapper.in(Order::getGroupStatus, Arrays.asList(GroupStatus.Spelling.getCode(), GroupStatus.WaitOpen.getCode()));
                    break;
                default:
                    break;
            }
        }

        // 积分状态
        if (StringUtils.isNotEmpty(request.getScoreStatus())) {
            wrapper.eq(Order::getScoreStatus, Integer.parseInt(request.getScoreStatus()));
        }

        // 活动ID
        if (StringUtils.isNotEmpty(request.getActivityId())) {
            wrapper.like(Order::getActivityInfo, "#" + request.getActivityId() + "#");
        }

        // 拼团ID
        if (StringUtils.isNotEmpty(request.getGId())) {
            wrapper.eq(Order::getGroupId, Long.parseLong(request.getGId()));
        }

        // 用户ID
        if (StringUtils.isNotEmpty(request.getUserId())) {
            wrapper.eq(Order::getUserId, Long.parseLong(request.getUserId()));
        }

        // 发券状态
        if (StringUtils.isNotEmpty(request.getSendCouponStatus())) {
            wrapper.eq(Order::getSendCouponStatus, Integer.parseInt(request.getSendCouponStatus()));
        }
        wrapper.orderByDesc(Order::getCreateTime);
        Page<Order> page = new Page<>(request.getPageIndex(), request.getPageSize());
        return baseMapper.selectPage(page, wrapper);
    }
}
