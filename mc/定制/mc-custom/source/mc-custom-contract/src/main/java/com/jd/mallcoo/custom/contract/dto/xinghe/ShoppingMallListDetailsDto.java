package com.jd.mallcoo.custom.contract.dto.xinghe;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing
 * @date 2023-11-02
 * @description
 */
public class ShoppingMallListDetailsDto {
    /**
     * 榜单Id
     */
    @JsonProperty(value = "ListId")
    @ApiModelProperty(value = "榜单ID",name = "ListId")
    private long listId;
    /**
     * 数据类型
     * 1:电商
     * 2：商户
     * 3：礼品
     */
    @JsonProperty(value = "Type")
    @ApiModelProperty(value = "数据类型(1:电商;2：商户;3：礼品)",name = "Type")
    private long type;

    /**
     * 业务数据Id
     */
    @JsonProperty(value = "RefId")
    @ApiModelProperty(value = "业务数据Id(电商ID;商户ID;礼品ID)",name = "RefId")
    private long  refId;

    /**
     * 业务名称
     */
    @JsonProperty(value = "RefName")
    @ApiModelProperty(value = "业务名称(电商名称;商户名称;礼品名称)",name = "RefName")
    private String refName;
    /**
     *照片
     */
    @JsonProperty(value = "RefPhoto")
    @ApiModelProperty(value = "业务图片(电商图片;商户图片;礼品图片)",name = "RefPhoto")
    private String refPhoto;
    /**
     * 价格
     */
    @JsonProperty(value = "Price")
    @ApiModelProperty(value = "价格，可为null",name = "Price")
    private Double price;
    /**
     * 所需积分
     */
    @JsonProperty(value = "Bonus")
    @ApiModelProperty(value = "积分，可为null",name = "Bonus")
    private Double bonus;
    /**
     * 上标签
     */
    @JsonProperty(value = "UpperLabel")
    @ApiModelProperty(value = "上标签",name = "UpperLabel")
    private String  upperLabel;

    /**
     * 下标签
     */
    @JsonProperty(value = "LowerLabel")
    @ApiModelProperty(value = "下标签",name = "LowerLabel")
    private String lowerLabel;

    /**
     * 链接
     */
    @JsonProperty(value = "Url")
    @ApiModelProperty(value = "链接",name = "Url")
    private String url;

    public long getType() {
        return type;
    }

    public void setType(long type) {
        this.type = type;
    }

    public long getListId() {
        return listId;
    }

    public void setListId(long listId) {
        this.listId = listId;
    }

    public long getRefId() {
        return refId;
    }

    public void setRefId(long refId) {
        this.refId = refId;
    }

    public String getRefName() {
        return refName;
    }

    public void setRefName(String refName) {
        this.refName = refName;
    }

    public String getRefPhoto() {
        return refPhoto;
    }

    public void setRefPhoto(String refPhoto) {
        this.refPhoto = refPhoto;
    }

    public String getUpperLabel() {
        return upperLabel;
    }

    public void setUpperLabel(String upperLabel) {
        this.upperLabel = upperLabel;
    }

    public String getLowerLabel() {
        return lowerLabel;
    }

    public void setLowerLabel(String lowerLabel) {
        this.lowerLabel = lowerLabel;
    }

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }

    public Double getPrice() {
        return price;
    }

    public void setPrice(Double price) {
        this.price = price;
    }

    public Double getBonus() {
        return bonus;
    }

    public void setBonus(Double bonus) {
        this.bonus = bonus;
    }
}
