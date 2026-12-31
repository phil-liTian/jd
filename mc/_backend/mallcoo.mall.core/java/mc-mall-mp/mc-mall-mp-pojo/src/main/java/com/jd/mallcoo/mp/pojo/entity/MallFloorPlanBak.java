package com.jd.mallcoo.mp.pojo.entity;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 商场楼层平面图实体操作日志
 */
@Data
@Document(collection = "MallFloorPlanBak")
public class MallFloorPlanBak extends MallFloorPlan {

    /**
     * 商场楼层平面图ID
     */
    @Field("MFP_Id")
    private String mfpId;

    public MallFloorPlanBak() {
    }
}
