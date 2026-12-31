package com.jd.mallcoo.custom.contract.dto.hj;

public class GetAdvertisementResponse {
    /**
     * 广告图片
     */
    private String photo;

    /**
     * 打开 链接
     */
    private String url;

    public String getPhoto() {
        return photo;
    }

    public void setPhoto(String photo) {
        this.photo = photo;
    }

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }
}
