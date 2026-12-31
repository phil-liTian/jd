package com.jd.mallcoo.mp.pojo.entity;

import com.jd.mallcoo.mp.common.entity.IEntity;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 区域微信支付配置
 */
@Data
@Document(collection = "RegionWxPay")
public class RegionWxPay implements IEntity<Long> {

    /**
     * ID
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 名称
     */
    @Field("Name")
    private String name;

    /**
     * 父级ID
     */
    @Field("ParentID")
    private Long parentID;

    /**
     * 级|省=1，市=2，区=3
     */
    @Field("Depth")
    private Integer depth;

    /**
     * 状态
     */
    @Field("Status")
    private Integer status;
}
