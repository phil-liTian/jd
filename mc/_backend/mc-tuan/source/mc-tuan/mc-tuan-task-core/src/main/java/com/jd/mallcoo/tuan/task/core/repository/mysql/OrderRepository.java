package com.jd.mallcoo.tuan.task.core.repository.mysql;


import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.extension.plugins.pagination.Page;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.tuan.common.enums.CommonEnum;
import com.jd.mallcoo.tuan.common.enums.GroupStatus;
import com.jd.mallcoo.tuan.common.enums.OrderStatus;
import com.jd.mallcoo.tuan.pojo.mongo.TuanOffer;
import com.jd.mallcoo.tuan.pojo.mysql.entity.Order;
import com.jd.mallcoo.tuan.service.contract.dto.OrderQueryModel;
import com.jd.mallcoo.tuan.service.contract.dto.OrderViewModel;
import com.jd.mallcoo.tuan.task.core.repository.mysql.mapper.OrderMapper;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Repository;

import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;
import java.util.stream.Collectors;

@Repository
public class OrderRepository extends ServiceImpl<OrderMapper, Order> {

    @Autowired
    private OrderMapper orderMapper;

    public Page<Order> getList(long mallID, OrderQueryModel request, int page, int limit) {
        LambdaQueryWrapper<Order> wrapper = new LambdaQueryWrapper<>();

        // 商城ID
        wrapper.eq(Order::getMallId, mallID);

        // 创建时间范围
        if (request.getBeginCreateTime() != null) {
            wrapper.ge(Order::getCreateTime, request.getBeginCreateTime());
        }
        if (request.getEndCreateTime() != null) {
            wrapper.le(Order::getCreateTime, request.getEndCreateTime());
        }

        // 支付时间范围
        if (request.getBeginPayTime() != null) {
            wrapper.ge(Order::getPayTime, request.getBeginPayTime());
        }
        if (request.getEndPayTime() != null) {
            wrapper.le(Order::getPayTime, request.getEndPayTime());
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
        wrapper.orderByAsc(Order::getCreateTime);
        return baseMapper.selectPage(new Page<>(page, limit), wrapper);
    }

    public Order getOrder(String id) {
        return baseMapper.selectById(id);

    }

    /**
     * 获取拼团下所有支付订单
     */
    public List<Order> getGroupOrder(long mallId, long tuanId, long groupId, List<String> orderIdList) {
        List<Order> result = new ArrayList<>();

        if (mallId <= 0 || tuanId <= 0 || groupId <= 0) {
            return result;
        }

        LambdaQueryWrapper<Order> wrapper = new LambdaQueryWrapper<>();
        wrapper.eq(Order::getMallId, mallId);

        wrapper.eq(Order::getTuanId, tuanId);

        wrapper.eq(Order::getGroupId, groupId);

        List<Integer> oss = new ArrayList<>();
        oss.add(OrderStatus.Payed.getCode());
        oss.add(OrderStatus.Created.getCode());
        oss.add(OrderStatus.Paying.getCode());
        wrapper.in(Order::getOrderStatus, oss);

        wrapper.orderByAsc(Order::getId);

        result = baseMapper.selectList(wrapper);
        return result;
    }

    public List<OrderViewModel> getOrdersByQueryExportModel(OrderQueryModel request, int page, int limit) {
        return orderMapper.getOrdersByQueryExportModel(request, page, limit);
    }
}
