package com.jd.paas.custom.pojo.mongo.base;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author mallcoo
 */
@Data
public class BaseMallIdEntity extends BaseEntity {
    @Field("MallID")
    private Long mallid;
}
