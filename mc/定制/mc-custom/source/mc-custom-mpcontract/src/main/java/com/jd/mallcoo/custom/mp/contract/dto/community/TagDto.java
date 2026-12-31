package com.jd.mallcoo.custom.mp.contract.dto.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseEntityDto;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-09-19
 */
public class TagDto extends BaseEntityDto {
    /**
     * 标签ID
     */
    @JsonProperty("TagNo")
    @ApiModelProperty(value = "标签ID",name = "TagNo")
    private String tagNo;
    /**
     * 标签名称
     */
    @ApiModelProperty(value = "标签名称",name = "Name")
    @JsonProperty("Name")
    private  String name;
    /**
     * 缩略图
     */
    @ApiModelProperty(value = "缩略图",name = "Thumbnail")
    @JsonProperty("Thumbnail")
    private String thumbnail;
    /**
     * 热力值
     * 单个标签下所有塘热力值总和
     */
    @ApiModelProperty(value = "热力值",name = "ThermalValue")
    @JsonProperty("ThermalValue")
    private long thermalValue;

    public String getTagNo() {
        return tagNo;
    }

    public void setTagNo(String tagNo) {
        this.tagNo = tagNo;
    }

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

    public long getThermalValue() {
        return thermalValue;
    }

    public void setThermalValue(long thermalValue) {
        this.thermalValue = thermalValue;
    }
}
