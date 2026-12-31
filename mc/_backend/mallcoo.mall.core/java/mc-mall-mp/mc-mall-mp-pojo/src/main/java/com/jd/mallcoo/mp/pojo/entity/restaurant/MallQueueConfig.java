package com.jd.mallcoo.mp.pojo.entity.restaurant;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 商场排队配置
 */
@Data
@Document(collection = "MallQueueConfig")
public class MallQueueConfig {

    @Id
    @AutoIncKey
    private Long id;

    @Field("MallID")
    private Long mallID;

    @Field("IsQueueUp")
    private Boolean isQueueUp;

    @Field("IsBook")
    private Boolean isBook;

    @Field("IsOrderDishes")
    private Boolean isOrderDishes;

    @Field("QueuePlatForm")
    private Integer queuePlatForm;

    @Field("CuisineList")
    private List<Cuisine> cuisineList;

    @Field("CreateTime")
    private LocalDateTime createTime;

    @Field("CreatorID")
    private Long creatorID;

    @Field("Creator")
    private String creator;

    @Field("UpdateTime")
    private LocalDateTime updateTime;

    @Field("UpdatorID")
    private Long updatorID;

    @Field("Updator")
    private String updator;

    @Field("OrderRules")
    private List<OrderItem> orderRules;

    public Boolean getIsQueueUp() {
        return this.isQueueUp;
    }

    public Boolean getIsBook() {
        return this.isBook;
    }

    public Boolean getIsOrderDishes() {
        return this.isOrderDishes;
    }
}
