package com.jd.mallcoo.tuan.pojo.mysql.entity;

import com.baomidou.mybatisplus.annotation.IdType;
import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableId;
import com.baomidou.mybatisplus.annotation.TableName;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 订单退款日志
 */
@Data
@TableName(value = "refundorderlog", autoResultMap = true)
public class RefundOrderLog {

    public RefundOrderLog() {
    }

    public RefundOrderLog(RefundOrder refundOrder) {
        this.refundOrderId = refundOrder.getId();
        this.version = refundOrder.getVersion() + 1;
        generateId();
        this.createTime = LocalDateTime.now();
    }

    @TableId(value = "ID", type = IdType.INPUT)
    private String id;

    /**
     * 退款单号
     */
    @TableField(value = "RefundOrderId")
    private String refundOrderId;

    /**
     * 修改前订单退款状态
     */
    @TableField(value = "OldOrderRefundStatus")
    private Integer oldOrderRefundStatus = 0;

    /**
     * 修改后订单退款状态
     */
    @TableField(value = "NewOrderRefundStatus")
    private Integer newOrderRefundStatus = 0;

    /**
     * 修改前订单内部退款状态
     */
    @TableField(value = "OldOrderInternalRefundStatus")
    private Integer oldOrderInternalRefundStatus = 0;

    /**
     * 修改后订单内部退款状态
     */
    @TableField(value = "NewOrderInternalRefundStatus")
    private Integer newOrderInternalRefundStatus = 0;

    /**
     * 修改前资金退款状态
     */
    @TableField(value = "OldCashRefundStatus")
    private Integer oldCashRefundStatus = 0;

    /**
     * 修改后资金退款状态
     */
    @TableField(value = "NewCashRefundStatus")
    private Integer newCashRefundStatus = 0;

    /**
     * 修改后积分退还状态
     */
    @TableField(value = "NewScoreRefundStatus")
    private Integer newScoreRefundStatus = 0;

    /**
     * 修改前积分退还状态
     */
    @TableField(value = "OldScoreRefundStatus")
    private Integer oldScoreRefundStatus = 0;

    /**
     * 其他内容
     */
    @TableField(value = "Content")
    private String content;

    /**
     * 版本号
     */
    @TableField(value = "Version")
    private int version;

    /**
     * 记录创建时间
     */
    @TableField(value = "CreateTime")
    private LocalDateTime createTime = LocalDateTime.of(1,1,1,0,0);

    public void generateId() {
        if (id != null && !id.isEmpty()) {
            return;
        }
        if (version == 0) {
            throw new IllegalArgumentException("Version");
        }
        if (refundOrderId == null || refundOrderId.isEmpty()) {
            throw new IllegalArgumentException("RefundOrderId");
        }
        id = String.format("%s_%d", refundOrderId, version);
    }
}