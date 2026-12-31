package com.jd.mallcoo.open.api.web.model.shop.v1;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.Date;

/**
 * 活动模型
 * Shop Activity Model
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class SAModel {

    /**
     * 活动ID
     */
    private Long activityID;

    /**
     * 名称
     */
    private String name;

    /**
     * 头图
     */
    private String photo;

    /**
     * 活动开始时间
     */
    private Date startTime;

    /**
     * 活动结束时间
     */
    private Date endTime;
}
