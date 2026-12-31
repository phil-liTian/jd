package com.jd.mallcoo.custom.pojo.mongo.custom.njgh;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 南京光环来宾楼 - 壁画空间展区配置（多条，每条对应一个展区）
 *
 * @author liuxiaoqing45
 */
@Document(collection = "NJGHMuralSpaceConfig")
public class NJGHMuralSpaceConfig extends BaseIDEntity {

    /**
     * 展区名称
     */
    @Field("Name")
    private String name;

    /**
     * 展示类型：1=富文本，2=图文列表
     */
    @Field("DisplayType")
    private Integer displayType;

    /**
     * 富文本内容（displayType=1 时使用）
     */
    @Field("RichTextContent")
    private String richTextContent;

    /**
     * 图文列表（displayType=2 时使用，内嵌数组）
     */
    @Field("ImageItems")
    private List<ImageItem> imageItems;

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    public Integer getDisplayType() { return displayType; }
    public void setDisplayType(Integer displayType) { this.displayType = displayType; }

    public String getRichTextContent() { return richTextContent; }
    public void setRichTextContent(String richTextContent) { this.richTextContent = richTextContent; }

    public List<ImageItem> getImageItems() { return imageItems; }
    public void setImageItems(List<ImageItem> imageItems) { this.imageItems = imageItems; }

    /**
     * 图文条目（内嵌子文档）
     */
    public static class ImageItem {

        @Field("ImageUrl")
        private String imageUrl;

        @Field("Title")
        private String title;

        @Field("Subtitle")
        private String subtitle;

        public String getImageUrl() { return imageUrl; }
        public void setImageUrl(String imageUrl) { this.imageUrl = imageUrl; }

        public String getTitle() { return title; }
        public void setTitle(String title) { this.title = title; }

        public String getSubtitle() { return subtitle; }
        public void setSubtitle(String subtitle) { this.subtitle = subtitle; }
    }
}