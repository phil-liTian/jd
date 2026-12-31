package com.jd.mallcoo.open.api.web.client.custom.response;

import lombok.Data;

/**
 * 商户模型
 */
@Data
public class ShopModel {
    private Long id;
    private String title;
    private String summary;
    private String tag;
    private String label;
    private String thumbnail;
    private String auchor;
    private String testId;
}