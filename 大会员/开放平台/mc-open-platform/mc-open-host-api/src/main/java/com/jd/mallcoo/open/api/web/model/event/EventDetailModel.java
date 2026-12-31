package com.jd.mallcoo.open.api.web.model.event;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.Date;

/**
 * 活动优惠详情模型
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class EventDetailModel {
    /**
     * ID
     */
    private Long id;

    /**
     * 名称
     */
    private String name;

    /**
     * 图片
     */
    private String photo;

    /**
     * 活动内容
     */
    private String article;

    /**
     * 协议/条款
     */
    private String pact;

    /**
     * 开始时间
     */
    private Date startTime;

    /**
     * 结束时间
     */
    private Date endTime;
}
