package com.jd.mallcoo.custom.pojo.mongo.custom.xtd3community;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 新天地V3 社区认证页 — 周边办公楼宇
 *
 * nearbyOffice 认证类型的楼宇数据源，通过 MP 后台 Excel 导入。
 * Letter 字段由后端根据 Name 用 pinyin4j 计算拼音首字母。
 */
@Document(collection = "Xtd3CommunityBuilding")
public class Xtd3CommunityBuilding extends BaseMallIdEntity {

    /** 楼宇名称 */
    @Field(value = "Name")
    private String name;

    /** 拼音首字母（用于分组，A-Z） */
    @Field(value = "Letter")
    private String letter;

    /** 排序权重，越小越靠前 */
    @Field(value = "SortOrder")
    private long sortOrder;

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getLetter() {
        return letter;
    }

    public void setLetter(String letter) {
        this.letter = letter;
    }

    public long getSortOrder() {
        return sortOrder;
    }

    public void setSortOrder(long sortOrder) {
        this.sortOrder = sortOrder;
    }
}
