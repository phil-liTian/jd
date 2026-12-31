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
 * @Desc 积分兑券-订单/退单
 */
@Document(collection = "PointExchangeCouponOrder")
public class PointExchangeCouponOrder extends PointExchangeCouponAbstractOrder {


}
