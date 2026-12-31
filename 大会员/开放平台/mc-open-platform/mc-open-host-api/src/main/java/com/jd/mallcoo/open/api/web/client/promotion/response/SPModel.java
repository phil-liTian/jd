package com.jd.mallcoo.open.api.web.client.promotion.response;

import lombok.Data;

import java.util.Date;

/**
 * 优惠/活动模型
 * SP = Shop Promotion (优惠)
 * SA = Shop Activity (活动)
 */
@Data
public class SPModel {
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
     * 开始时间
     */
    private Date startTime;

    /**
     * 结束时间
     */
    private Date endTime;

    /**
     * 时间显示文本
     */
    private String timeShow;
}