package com.jd.mallcoo.open.api.web.model.mall;

import lombok.Data;
import java.util.Date;
import java.util.List;

/**
 * 商户信息响应
 */
@Data
public class ShopInfoResponse {
    private Long shopID;
    private String shopCode;
    private String shopName;
    private String secondaryName;
    private String photo;
    private String logo;
    private List<String> tagList;
    private Integer shopType;
    private Long commercialTypeID;
    private String commercialTypeName;
    private Long subCommercialTypeID;
    private String subCommercialTypeName;
    private Long floorID;
    private String floorName;
    private Long blockID;
    private String blockName;
    private String doorNo;
    private Double perCost;
    private String desc;
    private Date promotionEndTime;
    private String promotionInfo;
    private Integer opStatus;
    private String businessHours;
    private Double area;
    private String address;
    private Integer status;
    private Date updateTime;
    private Integer shopMode;
    private Boolean hasPromotion;
    private Boolean hasActivity;
    private Boolean hasGroupon;
    private Long mainID;
    private String corner;
    private List<ShopFloorInfo> shopFloorList;
    private List<TelphoneInfo> telphoneList;
}
