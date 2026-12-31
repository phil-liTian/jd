package com.jd.mallcoo.mp.common.client.hui.dto.response;

import com.fasterxml.jackson.annotation.JsonIgnoreProperties;
import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 活动分类模型
 * 对应 hui-service PromotionCategory/GetList 返回的 d 数组项
 */
@Data
@Accessors(chain = true)
@JsonIgnoreProperties(ignoreUnknown = true)
public class CategoryTypeModel {

    /** 分类ID */
    private Long ID;

    /** 分类名称 */
    private String Name;

    /** 分类图标 */
    private String TypeIcon;
}
