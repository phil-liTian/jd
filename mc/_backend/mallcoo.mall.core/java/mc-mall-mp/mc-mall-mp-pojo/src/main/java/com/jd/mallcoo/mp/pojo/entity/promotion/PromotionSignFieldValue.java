package com.jd.mallcoo.mp.pojo.entity.promotion;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 报名字段值
 */
@Data
@Document(collection = "PromotionSignFieldValue")
public class PromotionSignFieldValue implements IAutoIncr<Long> {

    /**
     * 编号
     */
    @Id
    @AutoIncKey
    private Long id;
    /**
     * 字段英文名称
     */
    @Field("Name")
    private String name;

    /**
     * 字段类型
     * <p>枚举类型: PromotionSignFieldType</p>
     */
    @Field("PromotionSignFieldType")
    private Integer promotionSignFieldType;

    /**
     * 中文说明
     */
    @Field("Desc")
    private String desc;

    /**
     * 字段值ID(下拉列表或多项ID)
     */
    @Field("Key")
    private String key;

    /**
     * 字段值
     */
    @Field("Value")
    private String value;
}
