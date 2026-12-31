package com.jd.mallcoo.custom.contract.dto.sytgl;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 三亚太古里 车场聚合页配置 DTO（C 端只读）
 */
public class SytglParkingAggDto {

    @JsonProperty(value = "ID")
    private Long id;
    @JsonProperty(value = "ImageUrl")
    private String imageUrl;
    @JsonProperty(value = "Link")
    private String link;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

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
}
