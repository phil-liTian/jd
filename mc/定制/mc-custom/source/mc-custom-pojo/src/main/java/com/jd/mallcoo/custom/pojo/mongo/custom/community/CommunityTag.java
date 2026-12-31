package com.jd.mallcoo.custom.pojo.mongo.custom.community;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2022-09-15
 */
@Document(collection = "CommunityTag")
public class CommunityTag extends BaseMallIdEntity {
    /**
     * 标签ID
     */
    @Field("TagNo")
    private String tagNo;
    /**
     * 标签名称
     */
    @Field("Name")
    private  String name;
    /**
     * 缩略图
     */
    @Field("Thumbnail")
    private String thumbnail;
    /**
     * 热力值
     * 单个标签下所有塘热力值总和
     */
    @Field("ThermalValue")
    private long thermalValue;

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getThumbnail() {
        return thumbnail;
    }

    public void setThumbnail(String thumbnail) {
        this.thumbnail = thumbnail;
    }

    public String getTagNo() {
        return tagNo;
    }

    public void setTagNo(String tagNo) {
        this.tagNo = tagNo;
    }

    public long getThermalValue() {
        return thermalValue;
    }

    public void setThermalValue(long thermalValue) {
        this.thermalValue = thermalValue;
    }
}
