package com.jd.mallcoo.open.api.web.model.mall;

import lombok.Data;

import java.util.List;

/**
 * 新增商户请求
 */
@Data
public class AddShopFieldRequest {
    private Long mallID;
    private String name;
    private String shopCode;
    private String secondaryName;
    private String pinYin;
    private Integer commercialTypeID;
    private Integer subCommercialTypeID;
    private Integer shopType;
    private Integer shopMode;
    private Double area;
    private String desc;
    private String address;
    private String logo;
    private String photo;
    private Integer status;
    private List<ShopFloorInfo> shopFloorList;
    private List<TelphoneInfo> telphoneList;
    private String businessHours;
    private Integer blockID;
    private Integer opStatus;
    private String mainID;
    private Long updatorID;
    private String updator;
}
