package com.jd.mallcoo.tuan.pojo.mongo;

import com.jd.mallcoo.tuan.pojo.mongo.base.IncBaseEntity;
import com.jd.mallcoo.tuan.pojo.mongo.model.PurchaseRecord;
import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 团购营销记录
 */
@EqualsAndHashCode(callSuper = true)
@Data
@Document(collection = "TuanMarketRecord")
public class TuanMarketRecord extends IncBaseEntity {

    /**
     * 商场ID
     */
    @Field("MallId")
    private Long mallId;

    /**
     * 营销活动ID
     */
    @Field("ActivityId")
    private Long activityId;

    /**
     * 用户ID
     */
    @Field("UserId")
    private Long userId;

    /**
     * 用户购买记录
     */
    @Field("TuanList")
    private List<PurchaseRecord> tuanList;
}
