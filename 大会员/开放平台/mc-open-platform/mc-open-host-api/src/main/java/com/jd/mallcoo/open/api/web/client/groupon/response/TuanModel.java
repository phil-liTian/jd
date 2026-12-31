package com.jd.mallcoo.open.api.web.client.groupon.response;

import lombok.Data;

import java.util.Date;

/**
 * 团购模型
 */
@Data
public class TuanModel {
    private Long id;
    private String name;
    private Long categoryId;
    private Integer type;
    private Boolean showable;
    private Date beginTime;
    private Date endTime;
    private Date showBeginTime;
    private Date showEndTime;
    private String bigImage;
    private String smallImage;
    private Double price;
    private Double marketPrice;
    private Integer saled;
    private Boolean refundable;
    private Integer shelfStatus;
    private Integer stock;
}