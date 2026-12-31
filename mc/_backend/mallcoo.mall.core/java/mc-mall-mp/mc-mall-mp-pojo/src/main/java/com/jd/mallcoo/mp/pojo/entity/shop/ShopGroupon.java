package com.jd.mallcoo.mp.pojo.entity.shop;

import com.jd.mallcoo.mp.common.entity.IEntity;
import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 商户团购表
 */
@Data
@Document(collection = "ShopGroupon")
public class ShopGroupon implements IEntity<String> {

    /**
     * 商户团购ID
     */
    @Id
    private String id;

    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 团购ID
     */
    @Field("GrouponID")
    private Long grouponID;

    /**
     * 商户ID
     */
    @Field("ShopID")
    private Long shopID;

    /**
     * 卡券规则ID
     */
    @Field("CVRID")
    private Long cvrid;

    /**
     * 投放ID
     */
    @Field("PICMID")
    private Long picmid;

    /**
     * 业务有效期开始时间
     */
    @Field("StartTime")
    private java.time.LocalDateTime startTime;

    /**
     * 业务有效期结束时间
     */
    @Field("EndTime")
    private java.time.LocalDateTime endTime;

    /**
     * 状态
     */
    @Field("Status")
    private Integer status;
}