package com.jd.mallcoo.mp.pojo.entity.bi;

import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Field;

import java.math.BigDecimal;

/**
 * 团购日统计V2
 *
 * @author mallcoo
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class GrouponDailyCountV2 extends BaseBiEntity {

    /**
     * 团购购买笔数
     */
    @Field("SaleCount")
    private Integer saleCount;

    /**
     * 团购购买金额
     */
    @Field("SaleAmount")
    private BigDecimal saleAmount;

    /**
     * 团购ID
     */
    @Field("GrouponID")
    private Long grouponID;
}
