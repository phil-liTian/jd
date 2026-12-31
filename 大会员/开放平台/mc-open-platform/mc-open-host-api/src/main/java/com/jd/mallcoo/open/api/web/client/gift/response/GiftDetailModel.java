package com.jd.mallcoo.open.api.web.client.gift.response;

import lombok.Data;

import java.util.Date;
import java.util.List;

/**
 * 礼品详情模型
 */
@Data
public class GiftDetailModel {
    private Long id;
    private String name;
    private Long giftCategoryID;
    private String photo;
    private Integer orderRank;
    private Integer currencyType;
    private Double currencyValue;
    private Integer stockCount;
    private Date onlineTime;
    private Date offlineTime;
    private Boolean isNeedCard;
    private List<MallCardType> mallCardTypeList;
    private String content;
    private Integer payType;
    private Double payMoney;
}