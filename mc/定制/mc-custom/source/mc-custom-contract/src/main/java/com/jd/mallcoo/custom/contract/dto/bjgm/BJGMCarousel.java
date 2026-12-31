package com.jd.mallcoo.custom.contract.dto.bjgm;

import com.fasterxml.jackson.annotation.JsonIgnore;
import com.fasterxml.jackson.annotation.JsonProperty;

public class BJGMCarousel {

    @JsonIgnore
    @JsonProperty("StoreInfoId")
    private String storeInfoId;
    @JsonProperty("CarouselImg")
    private String carouselImg;

    public String getStoreInfoId() {
        return storeInfoId;
    }

    public void setStoreInfoId(String storeInfoId) {
        this.storeInfoId = storeInfoId;
    }

    public String getCarouselImg() {
        return carouselImg;
    }

    public void setCarouselImg(String carouselImg) {
        this.carouselImg = carouselImg;
    }
}
