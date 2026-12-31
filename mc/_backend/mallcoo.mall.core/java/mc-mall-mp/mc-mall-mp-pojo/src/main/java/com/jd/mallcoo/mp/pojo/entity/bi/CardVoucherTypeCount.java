package com.jd.mallcoo.mp.pojo.entity.bi;

import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 卡券类型统计
 *
 * @author mallcoo
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class CardVoucherTypeCount extends BaseBiEntity {

    /**
     * 领取数
     */
    @Field("RecieveCount")
    private Integer recieveCount;

    /**
     * 核销数
     */
    @Field("VerificateCount")
    private Integer verificateCount;

    /**
     * Type
     */
    @Field("Type")
    private Integer type;

    /**
     * DateType
     */
    @Field("DateType")
    private Integer dateType;
}
