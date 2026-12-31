package com.jd.mallcoo.open.api.web.model.mall;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 会员卡类型模型
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class GetCardTypeModel {
    /**
     * 商场会员卡类型ID
     */
    private Long mallCardTypeID;

    /**
     * 商场会员卡名称
     */
    private String mallCardName;

    /**
     * 卡编号
     */
    private String cardCode;

    /**
     * 图片
     */
    private String photo;

    /**
     * 是否默认
     */
    private Boolean isDefault;

    /**
     * 卡等级
     */
    private Integer cardLevel;
}
