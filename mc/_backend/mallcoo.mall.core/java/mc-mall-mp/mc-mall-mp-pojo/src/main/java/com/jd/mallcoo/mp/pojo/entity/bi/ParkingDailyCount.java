package com.jd.mallcoo.mp.pojo.entity.bi;

import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;

/**
 * 停车缴费日统计
 *
 * @author mallcoo
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class ParkingDailyCount extends BaseBiEntity {

    /**
     * 停车缴费成功笔数
     */
    @Field("AmontTimes")
    private Integer amontTimes;

    /**
     * 实缴停车费金额
     */
    @Field("OrderPrice")
    private BigDecimal orderPrice;
}
