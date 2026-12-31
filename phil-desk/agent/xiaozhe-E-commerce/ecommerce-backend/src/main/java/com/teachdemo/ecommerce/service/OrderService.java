package com.teachdemo.ecommerce.service;

import com.teachdemo.ecommerce.dto.LogisticsEventResponse;
import com.teachdemo.ecommerce.dto.LogisticsResponse;
import com.teachdemo.ecommerce.dto.OrderItemResponse;
import com.teachdemo.ecommerce.dto.OrderResponse;
import com.teachdemo.ecommerce.entity.LogisticsInfo;
import com.teachdemo.ecommerce.entity.OrderEntity;
import com.teachdemo.ecommerce.entity.OrderItem;
import com.teachdemo.ecommerce.repository.LogisticsEventRepository;
import com.teachdemo.ecommerce.repository.LogisticsInfoRepository;
import com.teachdemo.ecommerce.repository.OrderItemRepository;
import com.teachdemo.ecommerce.repository.OrderRepository;
import java.util.List;
import java.util.stream.Collectors;
import org.springframework.stereotype.Service;

@Service
public class OrderService {

    private final OrderRepository orderRepository;
    private final OrderItemRepository orderItemRepository;
    private final LogisticsInfoRepository logisticsInfoRepository;
    private final LogisticsEventRepository logisticsEventRepository;

    public OrderService(OrderRepository orderRepository,
                        OrderItemRepository orderItemRepository,
                        LogisticsInfoRepository logisticsInfoRepository,
                        LogisticsEventRepository logisticsEventRepository) {
        this.orderRepository = orderRepository;
        this.orderItemRepository = orderItemRepository;
        this.logisticsInfoRepository = logisticsInfoRepository;
        this.logisticsEventRepository = logisticsEventRepository;
    }

    public OrderResponse getOrder(String orderNo) {
        OrderEntity order = findOrder(orderNo);
        List<OrderItemResponse> items = orderItemRepository.findByOrderEntity(order).stream()
            .map(item -> new OrderItemResponse(item.getProductId(), item.getProductName(), item.getQuantity(), item.getUnitPrice()))
            .collect(Collectors.toList());
        return new OrderResponse(order.getOrderNo(), order.getCustomerName(), order.getStatus(), order.getPaymentStatus(),
            order.getTotalAmount(), order.getCreatedAt(), order.getUserId(), order.getShippedAt(),
            order.getDeliveredAt(), order.getHasAfterSaleRequest(), order.getCancelAllowed(), items);
    }

    public LogisticsResponse getLogistics(String orderNo) {
        OrderEntity order = findOrder(orderNo);
        LogisticsInfo info = logisticsInfoRepository.findByOrderEntity(order)
            .orElseThrow(() -> new IllegalArgumentException("Logistics not found for order: " + orderNo));
        List<LogisticsEventResponse> events = logisticsEventRepository.findByLogisticsInfoOrderByOccurredAtDesc(info).stream()
            .map(event -> new LogisticsEventResponse(event.getOccurredAt(), event.getContent()))
            .collect(Collectors.toList());
        return new LogisticsResponse(info.getCompany(), info.getTrackingNo(), info.getStatus(), info.getEstimatedDelivery(),
            info.getLatestUpdate(), info.getDeliveredAt(), info.getExceptionReason(), events);
    }

    private OrderEntity findOrder(String orderNo) {
        return orderRepository.findByOrderNo(orderNo)
            .orElseThrow(() -> new IllegalArgumentException("Order not found: " + orderNo));
    }
}
