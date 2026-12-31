package com.jd.mallcoo.open.api.web.client.gift.response;

import lombok.Data;

import java.util.Date;

/**
 * 礼品信息模型
 */
@Data
public class GiftInfoModel {
    private Long id;
    private String name;
    private Long giftCategoryID;
    private String photo;
    private String thumbnail;
    private Boolean isHaveThumbnail;
    private Integer orderRank;
    private Integer currencyType;
    private Double currencyValue;
    private Integer stockCount;
    private Date onlineTime;
    private Date offlineTime;
    private Integer payType;
    private Double payMoney;
}