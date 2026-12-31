package com.jd.mallcoo.open.api.web.model.mall;

import lombok.Data;
import java.util.List;

/**
 * 更新商户模型
 */
@Data
public class UpdateShopModel {
    private Long shopID;
    private String name;
    private String secondaryName;
    private String pinYin;
    private Long commercialTypeID;
    private Long subCommercialTypeID;
    private Integer shopType;
    private String desc;
    private String address;
    private Integer status;
    private Integer searchNum;
    private Long updatorID;
    private String updator;
    private List<TelphoneInfo> telphoneList;
}
