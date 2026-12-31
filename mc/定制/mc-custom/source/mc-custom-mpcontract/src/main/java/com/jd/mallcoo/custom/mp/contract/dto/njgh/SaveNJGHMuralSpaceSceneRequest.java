package com.jd.mallcoo.custom.mp.contract.dto.njgh;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

import java.util.List;

/**
 * 南京光环来宾楼 - 保存壁画空间展区请求（新增或更新单个展区）
 * <p>
 * id 为空视为新增；非空视为按 id 更新。
 *
 * @author liuxiaoqing45
 */
public class SaveNJGHMuralSpaceSceneRequest extends BaseMallIDRequest {

    /**
     * 展区 ID（新增时为空）
     */
    private Long id;

    /**
     * 展区名称（必填）
     */
    private String name;

    /**
     * 展示类型：1=富文本，2=图文列表（必填）
     */
    private Integer displayType;

    /**
     * 富文本内容（displayType=1 时必填）
     */
    private String richTextContent;

    /**
     * 图文条目（displayType=2 时必填，顺序由数组下标决定）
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

        private String imageUrl;

        private String title;

        private String subtitle;

        public String getImageUrl() { return imageUrl; }
        public void setImageUrl(String imageUrl) { this.imageUrl = imageUrl; }

        public String getTitle() { return title; }
        public void setTitle(String title) { this.title = title; }

        public String getSubtitle() { return subtitle; }
        public void setSubtitle(String subtitle) { this.subtitle = subtitle; }
    }
}