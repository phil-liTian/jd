package com.jd.mallcoo.open.api.web.client.groupon.response;

import lombok.Data;

import java.util.Date;

/**
 * 团购详情模型
 */
@Data
public class TuanDetailModel {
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
    private Double price;
    private Double marketPrice;
    private Integer buyLimit;
    private Integer buyMinLimit;
    private Integer saled;
    private Boolean refundable;
    private Boolean needMallCard;
    private String mallCardIDs;
    private Integer shelfStatus;
    private String tuanDetail;
    private String tuanReadme;
    private String tuanUrl;
    private Integer stock;
}