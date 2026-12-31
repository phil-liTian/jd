package com.jd.mallcoo.open.api.web.model.mall;

import lombok.Data;

import java.util.List;

/**
 * 更新商户字段请求 (V2)
 */
@Data
public class UpdateShopFieldRequest {
    private Long mallID;
    private Long shopID;
    private String name;
    private String secondaryName;
    private String pinYin;
    private Integer commercialTypeID;
    private Integer subCommercialTypeID;
    private Integer shopType;
    private Integer shopMode;
    private Integer status;
    private Double area;
    private String desc;
    private String address;
    private String logo;
    private String photo;
    private List<ShopFloorInfo> shopFloorList;
    private List<TelphoneInfo> telphoneList;
    private String businessHours;
    private Integer blockID;
    private String mainID;
    private String shopCode;
    private Long updatorID;
    private String updator;
}
