package com.jd.mallcoo.custom.mp.contract.request.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-09-23
 */
public class CirclePageRequest extends BasePageRequest {
    /**
     * 塘ID
     */
    @ApiModelProperty(value = "CircleNo", name = "塘ID")
    @JsonProperty("CircleNo")
    private  String circleNo;
    /**
     * 塘名称
     */
    @ApiModelProperty(value = "CircleName", name = "塘名称")
    @JsonProperty("CircleName")
    private  String circleName;
    /**
     * 标签ID
     */
    @ApiModelProperty(value = "TagId", name = "标签ID")
    @JsonProperty("TagId")
    private  Long tagId;
    /**
     * 状态
     */
    @ApiModelProperty(value = "Status", name = "状态")
    @JsonProperty("Status")
    private Integer status;

    /**
     * 类型
     * 1：个人塘
     * 2：商家塘
     * 3：商家分塘
     */
    @ApiModelProperty(value = "Type", name = "类型1：个人塘;2：商家塘;3：商家分塘")
    @JsonProperty(value = "Type")
    private Integer type;

    /**
     * 商户名称
     */
    @ApiModelProperty(value = "ShopName", name = "商户名称")
    @JsonProperty("ShopName")
    private  String shopName;

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public String getCircleNo() {
        return circleNo;
    }

    public void setCircleNo(String circleNo) {
        this.circleNo = circleNo;
    }

    public String getCircleName() {
        return circleName;
    }

    public void setCircleName(String circleName) {
        this.circleName = circleName;
    }

    public Long getTagId() {
        return tagId;
    }

    public void setTagId(Long tagId) {
        this.tagId = tagId;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }
}
