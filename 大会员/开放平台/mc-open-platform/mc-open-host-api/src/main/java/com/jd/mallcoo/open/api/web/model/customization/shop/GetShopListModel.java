package com.jd.mallcoo.open.api.web.model.customization.shop;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 商户列表模型
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class GetShopListModel {
    /**
     * 商户ID
     */
    private Long id;

    /**
     * 标题
     */
    private String title;

    /**
     * 摘要
     */
    private String summary;

    /**
     * 标签
     */
    private String tag;

    /**
     * 标签
     */
    private String label;

    /**
     * 缩略图
     */
    private String thumbnail;

    /**
     * 锚点
     */
    private String auchor;

    /**
     * 测试ID
     */
    private String testId;
}
