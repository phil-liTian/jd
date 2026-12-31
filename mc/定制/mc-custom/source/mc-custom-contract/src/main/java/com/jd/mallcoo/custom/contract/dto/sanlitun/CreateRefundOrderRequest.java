package com.jd.mallcoo.custom.contract.dto.sanlitun;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import lombok.Data;

import java.math.BigDecimal;
import java.util.List;

/**
 * 创建退款单请求
 * @author jiangzhiwei15
 */
public class CreateRefundOrderRequest extends BaseMallIDRequest {
    /**
     * 退款单号
     */
    private String refundNo ;

    /**
     * 支付单号
     */
    private String orderNo ;
    /**
     * 退款金额
     */
    private BigDecimal amount ;

    /**
     * 退款原因
     */
    private String refundDes ;

    public String getRefundNo() {
        return refundNo;
    }

    public void setRefundNo(String refundNo) {
        this.refundNo = refundNo;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public BigDecimal getAmount() {
        return amount;
    }

    public void setAmount(BigDecimal amount) {
        this.amount = amount;
    }

    public String getRefundDes() {
        return refundDes;
    }

    public void setRefundDes(String refundDes) {
        this.refundDes = refundDes;
    }
}
