package com.jd.mallcoo.tuan.service.core.repository.mysql;


import com.baomidou.mybatisplus.core.conditions.query.LambdaQueryWrapper;
import com.baomidou.mybatisplus.extension.service.impl.ServiceImpl;
import com.jd.mallcoo.tuan.service.contract.dto.MallOrderListViewModel;
import com.jd.mallcoo.tuan.service.core.repository.mysql.mapper.OrderMapper;
import com.jd.mallcoo.tuan.pojo.mongo.TuanOffer;
import com.jd.mallcoo.tuan.pojo.mysql.entity.Order;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Repository;

import java.time.LocalDateTime;
import java.util.List;
import java.util.stream.Collectors;

@Repository
public class OrderRepository extends ServiceImpl<OrderMapper, Order> {

    @Autowired
    private OrderMapper orderMapper;

    public Order getOrder(String id) {
        return baseMapper.selectById(id);

    }

    /**
     * 通过条件查询用户订单信息
     *
     * @param mallId      商城ID
     * @param userId      用户ID
     * @param cutId       分页ID
     * @param tuans       团购列表
     * @param orderstatus 订单状态列表
     * @param count       查询数量，默认10
     * @return 订单列表
     */
    public List<Order> getUserOrders(long mallId, long userId, String cutId, List<TuanOffer> tuans, List<Integer> orderstatus, int count) {
        LambdaQueryWrapper<Order> queryWrapper = new LambdaQueryWrapper<>();
        queryWrapper.eq(Order::getMallId, mallId)
                .eq(Order::getUserId, userId);

        if (!StringUtils.isEmpty(cutId)) {
            queryWrapper.lt(Order::getId, cutId);
        }

        if (tuans != null && !tuans.isEmpty()) {
            List<Long> tuanIds = tuans.stream().map(TuanOffer::getId).collect(Collectors.toList());
            queryWrapper.in(Order::getTuanId, tuanIds);
        }

        if (orderstatus != null && !orderstatus.isEmpty()) {
            queryWrapper.in(Order::getOrderStatus, orderstatus);
        }

        queryWrapper.orderByDesc(Order::getId)
                .last("limit " + count);

        return baseMapper.selectList(queryWrapper);
    }

    /**
     * 查询商场订单列表
     *
     * @param mallIdList  商场ID列表
     * @param startTime   支付开始时间
     * @param endTime     支付结束时间
     * @param pageingID   倒序-分页ID最小值
     * @param tuanID      团购ID
     * @param orderId     订单ID
     * @param orderItemId 订单项ID
     * @param pageSize    每页查询数量
     * @return 商场订单列表
     */
    public List<MallOrderListViewModel> getMallOrderList(List<Long> mallIdList, LocalDateTime startTime, LocalDateTime endTime, String pageingID, Long tuanID, String orderId, String orderItemId, Integer pageSize) {
        return orderMapper.getMallOrderList(mallIdList, startTime, endTime, pageingID, tuanID, orderId, orderItemId, pageSize);
    }
}
