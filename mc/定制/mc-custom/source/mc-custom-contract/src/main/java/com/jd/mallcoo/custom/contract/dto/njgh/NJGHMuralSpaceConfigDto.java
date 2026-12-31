package com.jd.mallcoo.custom.contract.dto.njgh;

import java.util.List;

/**
 * 南京光环来宾楼 - 壁画空间展区 DTO（C端）
 * <p>
 * 每一个 DTO 实例代表一个壁画展区。C 端通过展区列表接口拉取全部展区并渲染。
 *
 * @author liuxiaoqing45
 */
public class NJGHMuralSpaceConfigDto {

    /** 展区 ID */
    private Long id;

    /** 展区名称 */
    private String name;

    /**
     * 展示类型：1=富文本，2=图文列表
     */
    private Integer displayType;

    /**
     * 富文本内容（displayType=1 时使用）
     */
    private String richTextContent;

    /**
     * 图文列表（displayType=2 时使用）
     */
    private List<ImageItem> imageItems;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    public Integer getDisplayType() { return displayType; }
    public void setDisplayType(Integer displayType) { this.displayType = displayType; }

    public String getRichTextContent() { return richTextContent; }
    public void setRichTextContent(String richTextContent) { this.richTextContent = richTextContent; }

    public List<ImageItem> getImageItems() { return imageItems; }
    public void setImageItems(List<ImageItem> imageItems) { this.imageItems = imageItems; }

    /**
     * 图文条目
     */
    public static class ImageItem {

        /** 图片地址 */
        private String imageUrl;

        /** 标题 */
        private String title;

        /** 副标题 */
        private String subtitle;

        public String getImageUrl() { return imageUrl; }
        public void setImageUrl(String imageUrl) { this.imageUrl = imageUrl; }

        public String getTitle() { return title; }
        public void setTitle(String title) { this.title = title; }

        public String getSubtitle() { return subtitle; }
        public void setSubtitle(String subtitle) { this.subtitle = subtitle; }
    }
}