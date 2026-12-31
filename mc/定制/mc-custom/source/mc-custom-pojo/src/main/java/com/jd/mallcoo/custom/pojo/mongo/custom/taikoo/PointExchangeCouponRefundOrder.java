package com.jd.mallcoo.custom.pojo.mongo.custom.taikoo;

import com.jd.mallcoo.custom.common.enums.tgl.ExchangePayType;
import com.jd.mallcoo.custom.common.enums.tgl.TglExchangeStatusEnum;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2024/12/30 13:55
 * @Desc 积分兑券-退单
 */
@Document(collection = "PointExchangeCouponRefundOrder")
public class PointExchangeCouponRefundOrder extends PointExchangeCouponAbstractOrder {

    /**
     * 退单编号
     */
    private String refundOrderNo;

    public String getRefundOrderNo() {
        return refundOrderNo;
    }

    public void setRefundOrderNo(String refundOrderNo) {
        this.refundOrderNo = refundOrderNo;
    }
}
