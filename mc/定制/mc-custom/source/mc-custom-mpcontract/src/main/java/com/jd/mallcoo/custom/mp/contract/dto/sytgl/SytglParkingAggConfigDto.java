package com.jd.mallcoo.custom.mp.contract.dto.sytgl;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseEntityDto;

/**
 * 三亚太古里 车场聚合页配置 DTO（MP 查询返回）
 */
public class SytglParkingAggConfigDto extends BaseEntityDto {

    @JsonProperty(value = "ImageUrl")
    private String imageUrl;
    @JsonProperty(value = "Link")
    private String link;
    @JsonProperty(value = "SortWeight")
    private Integer sortWeight;

    public String getImageUrl() {
        return imageUrl;
    }

    public void setImageUrl(String imageUrl) {
        this.imageUrl = imageUrl;
    }

    public String getLink() {
        return link;
    }

    public void setLink(String link) {
        this.link = link;
    }

    public Integer getSortWeight() {
        return sortWeight;
    }

    public void setSortWeight(Integer sortWeight) {
        this.sortWeight = sortWeight;
    }
}
