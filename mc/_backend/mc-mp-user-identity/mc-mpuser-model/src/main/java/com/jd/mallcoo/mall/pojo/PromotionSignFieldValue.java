package com.jd.mallcoo.mall.pojo;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 报名字段值
 */
@Data
@Document(collection = "PromotionSignFieldValue")
public class PromotionSignFieldValue  {

    /**
     * 编号
     */
    @Id
    @AutoIncKey(db = DBConsts.SP_MALL, sequenceTable = "_Sequence")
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
