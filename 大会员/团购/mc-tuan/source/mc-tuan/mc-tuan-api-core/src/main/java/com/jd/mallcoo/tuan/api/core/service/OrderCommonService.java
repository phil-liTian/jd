package com.jd.mallcoo.tuan.api.core.service;

import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.tuan.api.contract.request.ListRequest;
import com.jd.mallcoo.tuan.api.core.repository.mongo.GroupFoundRepository;
import com.jd.mallcoo.tuan.api.core.repository.mongo.OrderExtendRepository;
import com.jd.mallcoo.tuan.api.core.repository.mysql.OrderGoodsInfoRepository;
import com.jd.mallcoo.tuan.api.core.repository.mysql.OrderItemRepository;
import com.jd.mallcoo.tuan.api.core.repository.mysql.OrderRepository;
import com.jd.mallcoo.tuan.common.enums.*;
import com.jd.mallcoo.tuan.common.utils.ResultVOUtil;
import com.jd.mallcoo.tuan.pojo.mongo.GroupFound;
import com.jd.mallcoo.tuan.pojo.mongo.OrderExtend;
import com.jd.mallcoo.tuan.pojo.mysql.entity.*;
import org.apache.commons.lang3.StringUtils;
import org.redisson.api.RLock;
import org.redisson.api.RedissonClient;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.concurrent.TimeUnit;

@Service
public class OrderCommonService {

    private static final Logger log = LoggerFactory.getLogger(OrderCommonService.class);

    @Autowired
    private OrderExtendRepository orderExtendRepository;
    @Autowired
    private OrderTransService orderTransService;
    @Autowired
    private OrderRepository orderRepository;
    @Autowired
    private OrderItemRepository orderItemRepository;
    @Autowired
    private OrderGoodsInfoRepository orderGoodsInfoRepository;
    @Autowired
    private TuanService tuanService;
    @Autowired
    private GroupFoundRepository groupFoundRepository;
    @Autowired
    private RedissonClient redissonClient;

    /**
     * 获取订单扩展表
     *
     * @param orderId 订单ID
     * @return 订单扩展信息
     */
    public OrderExtend getOrderExtend(String orderId) {
        if (StringUtils.isEmpty(orderId))
            return null;
        return orderExtendRepository.getById(orderId);
    }

    /**
     * 查询订单
     *
     * @param orderId 订单号
     * @return 订单信息
     */
    public Order getOrder(String orderId) {
        if (orderId == null || orderId.isEmpty()) {
            return null;
        }
        return orderRepository.getOrder(orderId);
    }

    /**
     * 根据订单号查询订单详情
     *
     * @param orderId 订单号
     * @return 订单项列表
     */
    public List<OrderItem> getOrderItems(String orderId) {
        if (orderId == null || orderId.isEmpty()) {
            return null;
        }
        return orderItemRepository.getOrderItemsByOrderId(orderId);
    }

    public List<OrderItem> getOrderItemsByRefundOrderIds(String orderId, String refundOrderId) {
        if (StringUtils.isEmpty(orderId) || StringUtils.isEmpty(refundOrderId))
            return null;
        return orderItemRepository.getOrderItemsByRefundOrderId(orderId, refundOrderId);
    }

    public List<OrderGoodsInfo> getOrderGoodsInfosByOrderItemIds(List<String> orderItemIds) {
        return orderGoodsInfoRepository.GetGoodsInfosByOrderItemIds(orderItemIds);
    }

    /**
     * 订单列表分页查询
     */
    public List<Order> getUserOrders(long mallId, long userId, int count, String cutId, String orderStatuses, int pageIndex, boolean isWxMin) {
        if (mallId <= 0) {
            return null;
        }
        if (userId <= 0) {
            return null;
        }
        if (count <= 0) {
            return null;
        }

        //增加订单状态筛选 add by jiangzhiwei 2018年7月16日
        List<Integer> orderStatusList = new ArrayList<>();
        if (!StringUtils.isEmpty(orderStatuses)) {
            String[] statuses = orderStatuses.split("-");
            for (String item : statuses) {
                int status;
                try {
                    status = Integer.parseInt(item);
                    orderStatusList.add(status);
                } catch (IllegalArgumentException e) {
                    // 忽略无法解析的状态
                }
            }
        }
        return orderRepository.getUserOrdersSortById(mallId, userId, count, cutId, orderStatusList, pageIndex, isWxMin);
    }

    /**
     * 取消订单
     */
    public ResultVO<Boolean> cancelOrder(ListRequest request) {
        // 参数校验
        if (StringUtils.isEmpty(request.getOrderId())) {
            return ResultVOUtil.fail(CodeEnum.OrderIdEmpty);
        }
        if (request.getMallId() <= 0) {
            return ResultVOUtil.fail(CodeEnum.MallIdEmpty);
        }
        if (request.getUserId() <= 0) {
            return ResultVOUtil.fail(CodeEnum.UserIdEmpty);
        }

        // 订单校验
        Order order = orderRepository.getOrder(request.getOrderId());
        if (order == null) {
            return ResultVOUtil.fail(CodeEnum.OrderNotFound);
        }
        if (order.getMallId() != request.getMallId()) {
            return ResultVOUtil.fail(CodeEnum.ErrorMall);
        }
        if (order.getUserId() != request.getUserId()) {
            return ResultVOUtil.fail(CodeEnum.UserIdError);
        }
        if (order.getOrderStatus() == OrderStatus.UserCanceled.getCode()) {
            return ResultVOUtil.success(false);
        }
        if (order.getOrderStatus() != OrderStatus.Created.getCode()) {
            return ResultVOUtil.fail(CodeEnum.InvalidOrderStatus);
        }

        int deductStock = order.getBuyCount();
        boolean isGroupOrder = false;
        boolean isNeedRollBackOfferedNumber = false;
        String resourceId = String.format("cancelOrder_%s", order.getId());
        int lockExpire = 1000;

        RLock lock = redissonClient.getLock(resourceId);
        try {
            if (!lock.tryLock(lockExpire, TimeUnit.MILLISECONDS)) {
                return ResultVOUtil.fail(CodeEnum.ResourceBusy);
            }

            List<OrderItemLog> logs = new ArrayList<>();
            OrderItemLog orderLog = new OrderItemLog(order);
            orderLog.setOldOrderStatus(order.getOrderStatus());
            orderLog.setNewOrderStatus(OrderStatus.UserCanceled.getCode());
            orderLog.setContent("用户取消订单");
            logs.add(orderLog);
            order.setOrderStatus(OrderStatus.UserCanceled.getCode());
            order.setUserCancelTime(LocalDateTime.now());

            // 拼团业务
            // 拼团逻辑
            if (order.getTuanType() == TuanType.Group.getCode() && order.getGroupId() > 0) {
                // 获取拼团信息
                GroupFound groupInfo = groupFoundRepository.getGroupDetail(order.getMallId(), order.getTuanId(), order.getGroupId());
                if (groupInfo == null) {
                    return ResultVOUtil.fail(CodeEnum.GroupIsNotExist);
                }
                isGroupOrder = true;
                order.setGroupStatus(GroupStatus.None.getCode());
                // 拼团处于拼单中需回滚参团人数
                if (groupInfo.getGroupStatus() == GroupStatus.Spelling.getCode()) {
                    isNeedRollBackOfferedNumber = true;
                }
                // 拼主
                if (order.getUserId() == groupInfo.getUserId()) {
                    deductStock = deductStock + groupInfo.getGroupPeopleNumber() - 1;
                } else {
                    deductStock = deductStock - 1;
                }
            }

            List<OrderItem> orderItems = orderItemRepository.getOrderItemsByOrderId(order.getId());
            if (orderItems == null || orderItems.isEmpty()) {
                return ResultVOUtil.fail(CodeEnum.OrderItemNotFound);
            }

            for (OrderItem orderItem : orderItems) {
                OrderItemLog itemLog = new OrderItemLog(orderItem);
                itemLog.setOldOrderStatus(orderItem.getOrderStatus());
                itemLog.setNewOrderStatus(OrderStatus.UserCanceled.getCode());
                itemLog.setContent("用户取消订单");
                logs.add(itemLog);
                orderItem.setOrderStatus(OrderStatus.UserCanceled.getCode());
            }

            boolean success = orderTransService.updateOrder(order, orderItems, logs);
            if (success) {
                // 取消订单后续处理

                // 获取团购扩展表
                OrderExtend orderExtend = orderExtendRepository.getById(order.getId());

                if (deductStock > 0) {
                    tuanService.createRollbackStockTask(order.getTuanId(), deductStock, order.getId(), OrderStatus.UserCanceled);
                }

                // 团购用户购买数
                if (orderExtend != null && orderExtend.getBuyLimitExtend() != null) {
                    // 全局限购
                    if (orderExtend.getBuyLimitExtend().getGeneralDeducted()) {
                        tuanService.createRollbackUserBuyLimitTask(order.getTuanId(), order.getUserId(), order.getBuyCount(), order.getId(), OrderStatus.UserCanceled);
                    }
                    // 每月限购
                    if (orderExtend.getBuyLimitExtend().getMonthDeducted()) {
                        tuanService.createRollbackCyclicUserBuyLimitTask(order.getTuanId(), order.getUserId(), order.getBuyCount(), order.getId(), OrderStatus.UserCanceled, BuyLimitType.Month);
                    } else if (orderExtend.getBuyLimitExtend().getWeekDeducted()) {
                        tuanService.createRollbackCyclicUserBuyLimitTask(order.getTuanId(), order.getUserId(), order.getBuyCount(), order.getId(), OrderStatus.UserCanceled, BuyLimitType.Week);
                    } else if (orderExtend.getBuyLimitExtend().getDayDeducted()) {
                        tuanService.createRollbackCyclicUserBuyLimitTask(order.getTuanId(), order.getUserId(), order.getBuyCount(), order.getId(), OrderStatus.UserCanceled, BuyLimitType.Day);
                    }
                }

                // 拼团订单回滚参团人数(拼团已过期不需回滚参团人数)
                if (isNeedRollBackOfferedNumber) {
                    tuanService.createRollbackOfferedNumberTask(order.getGroupId(), order.getId(), OrderStatus.UserCanceled);
                }
                // 拼团失败处理
                if (isGroupOrder) {
                    tuanService.createOfferedGroupFailedTask(order.getGroupId(), order.getTuanId(), order.getId(), order.getMallId());
                }

                // 创建营销活动回滚订单任务
                if (orderExtend != null && orderExtend.getActivityRuleIds() != null && !orderExtend.getActivityRuleIds().isEmpty()) {
                    tuanService.createRollbackActivityOrder(order.getTuanId(), order.getUserId(), order.getMallId(), order.getId(), false);
                }
                return ResultVOUtil.success(true);
            }
            return ResultVOUtil.fail(CodeEnum.FAIL);
        } catch (Exception e) {
            log.error("取消订单失败", e);
            return ResultVOUtil.fail(CodeEnum.FAIL);
        } finally {
            if (lock.isHeldByCurrentThread()) {
                lock.unlock();
            }
        }
    }
}
