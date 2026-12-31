package com.jd.mallcoo.open.api.web.client.mall.request;

import lombok.Data;

/**
 * 更新商场业态模型
 */
@Data
public class UpdateMallCategoryModel {
    private Long categoryID;
    private String name;
    private Long parentCategoryID;
    private Integer level;
    private Integer status;
}
