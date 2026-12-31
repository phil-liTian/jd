package com.jd.mallcoo.custom.pojo.mongo.custom.xtd3;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 新天地V3 权益分类（全局字典）
 */
@Document(collection = "Xtd3RightsCategory")
public class Xtd3RightsCategory extends BaseMallIdEntity {

    /** 分类名称 */
    @Field(value = "Name")
    private String name;

    /** 分类 icon 图片地址（统一图，向后兼容） */
    @Field(value = "Icon")
    private String icon;

    /** 按卡级 icon 图片列表（按卡级模式时使用，优先于 Icon） */
    @Field(value = "Icons")
    private List<CardLevelImage> icons;

    /** 排序 */
    @Field(value = "Sort")
    private Integer sort;

    /** 状态：1启用 0停用 */
    @Field(value = "Status")
    private Integer status = 1;

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getIcon() { return icon; }
    public void setIcon(String icon) { this.icon = icon; }
    public Integer getSort() { return sort; }
    public void setSort(Integer sort) { this.sort = sort; }
    public Integer getStatus() { return status; }
    public void setStatus(Integer status) { this.status = status; }
    public List<CardLevelImage> getIcons() { return icons; }
    public void setIcons(List<CardLevelImage> icons) { this.icons = icons; }

    /** 卡级-图片（分类 icon 按卡级配置） */
    public static class CardLevelImage {
        @Field(value = "CardLevelID")
        private String cardLevelID;

        @Field(value = "Image")
        private String image;

        public String getCardLevelID() { return cardLevelID; }
        public void setCardLevelID(String cardLevelID) { this.cardLevelID = cardLevelID; }
        public String getImage() { return image; }
        public void setImage(String image) { this.image = image; }
    }
}
