package com.jd.mallcoo.custom.contract.dto.yubei;

import io.swagger.annotations.ApiModelProperty;

/**
 * @author liupeng
 * @date 2022/1/7, 0007 16:20
 */
public class WYBestTradingDetailResponse {

    @ApiModelProperty(value = "ID")
    private long id;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    @ApiModelProperty(value = "标题")
    private String title;

    @ApiModelProperty(value = "价格")
    private Double price;

    @ApiModelProperty(value = "详情图片")
    private String detailImage;

    @ApiModelProperty(value = "交易地址")
    private String address;

    @ApiModelProperty(value = "潮物详情")
    private String detail;

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public Double getPrice() {
        return price;
    }

    public void setPrice(Double price) {
        this.price = price;
    }

    public String getDetailImage() {
        return detailImage;
    }

    public void setDetailImage(String detailImage) {
        this.detailImage = detailImage;
    }

    public String getAddress() {
        return address;
    }

    public void setAddress(String address) {
        this.address = address;
    }

    public String getDetail() {
        return detail;
    }

    public void setDetail(String detail) {
        this.detail = detail;
    }
}