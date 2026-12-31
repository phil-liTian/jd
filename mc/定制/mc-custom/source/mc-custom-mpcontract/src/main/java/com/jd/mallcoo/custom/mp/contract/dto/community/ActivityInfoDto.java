package com.jd.mallcoo.custom.mp.contract.dto.community;

import com.fasterxml.jackson.annotation.JsonProperty;

public class ActivityInfoDto {
    /**
     * 商户ID
     */
    @JsonProperty(value = "Id")
    private long id;
    /**
     * 商户名称
     */
    @JsonProperty(value = "Name")
    private String name;

    /**
     * 商品SKU图片
     */
    @JsonProperty(value = "Photo")
    private String photo;


    public ActivityInfoDto(long id, String name) {
        this.id = id;
        this.name = name;
    }

    public ActivityInfoDto() {
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getPhoto() {
        return photo;
    }

    public void setPhoto(String photo) {
        this.photo = photo;
    }
}
