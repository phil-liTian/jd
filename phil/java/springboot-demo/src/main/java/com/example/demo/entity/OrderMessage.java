package com.example.demo.entity;

import java.math.BigDecimal;
import java.time.LocalDateTime;

public class OrderMessage {
    private String orderId;
    private BigDecimal amount;
    private String routingKey;
    private LocalDateTime createdAt;

    public OrderMessage() {}

    public OrderMessage(String orderId, BigDecimal amount) {
        this.orderId = orderId;
        this.amount = amount;
        this.createdAt = LocalDateTime.now();
    }

    public String getOrderId() { return orderId; }
    public void setOrderId(String orderId) { this.orderId = orderId; }
    public BigDecimal getAmount() { return amount; }
    public void setAmount(BigDecimal amount) { this.amount = amount; }
    public String getRoutingKey() { return routingKey; }
    public void setRoutingKey(String routingKey) { this.routingKey = routingKey; }
    public LocalDateTime getCreatedAt() { return createdAt; }
    public void setCreatedAt(LocalDateTime createdAt) { this.createdAt = createdAt; }

    @Override
    public String toString() {
        return "OrderMessage{orderId='" + orderId + "', amount=" + amount + ", createdAt=" + createdAt + "}";
    }
}
