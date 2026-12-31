package com.jd.mallcoo.custom.mp.contract.request.yubei;

import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-05-31
 */
@ApiModel(value ="编辑，新增活动" )
public class SaveBestTradingRequest extends IdRequest {
    /**
     * 名称
     */
    @ApiModelProperty(value = "名称")
    private String title;
    /**
     * 备注
     */
    @ApiModelProperty(value = "价格")
    private Double price;

    @ApiModelProperty(value = "地址")
    private String address;

    /**
     * 权重
     */
    @ApiModelProperty(value = "权重")
    private  int rank;

    /**
     * 活动图
     */
    @ApiModelProperty(value = "列表图")
    private String image;

    /**
     * 活动图
     */
    @ApiModelProperty(value = "详情图")
    private String detailImage;

    /**
     * 介绍说明
     */
    @ApiModelProperty(value = "潮物说明")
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

    public String getAddress() {
        return address;
    }

    public void setAddress(String address) {
        this.address = address;
    }

    public int getRank() {
        return rank;
    }

    public void setRank(int rank) {
        this.rank = rank;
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

    public String getDetail() {
        return detail;
    }

    public void setDetail(String detail) {
        this.detail = detail;
    }
}
