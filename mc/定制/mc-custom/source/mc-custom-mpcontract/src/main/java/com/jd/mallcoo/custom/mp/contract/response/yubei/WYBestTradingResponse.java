package com.jd.mallcoo.custom.mp.contract.response.yubei;

import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liupeng
 * @date 2022/1/7, 0007 16:20
 */
public class WYBestTradingResponse extends BaseDto {

    @ApiModelProperty(value = "标题")
    private String title;

    @ApiModelProperty(value = "价格")
    private Double price;

    @ApiModelProperty(value = "列表图片")
    private String image;

    @ApiModelProperty(value = "详情图片")
    private String detailImage;

    @ApiModelProperty(value = "交易地址")
    private String address;

    @ApiModelProperty(value = "潮物详情")
    private String detail;

    @ApiModelProperty(value = "权重")
    private int rank;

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

    public String getImage() {
        return image;
    }

    public void setImage(String image) {
        this.image = image;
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

    public int getRank() {
        return rank;
    }

    public void setRank(int rank) {
        this.rank = rank;
    }
}