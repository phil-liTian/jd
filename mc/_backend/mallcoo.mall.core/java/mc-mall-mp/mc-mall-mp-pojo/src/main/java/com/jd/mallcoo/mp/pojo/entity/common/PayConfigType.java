package com.jd.mallcoo.mp.pojo.entity.common;

import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.io.Serializable;

/**
 * 支付配置类型实体
 * 对应 .NET: PayConfigType (作为实体存储在MongoDB)
 *
 * @author mallcoo
 */
@Data
@Document(collection = "PayConfigType")
public class PayConfigType implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * ID
     */
    @Id
    private Integer id;

    /**
     * 编码
     */
    @Field("Code")
    private Integer code;

    /**
     * 名称
     */
    @Field("Name")
    private String name;

    /**
     * 描述
     */
    @Field("Desc")
    private String desc;

    /**
     * 状态
     */
    @Field("Status")
    private Integer status;

}
