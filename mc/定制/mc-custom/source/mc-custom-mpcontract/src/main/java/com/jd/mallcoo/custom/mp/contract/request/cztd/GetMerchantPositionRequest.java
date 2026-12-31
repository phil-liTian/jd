package com.jd.mallcoo.custom.mp.contract.request.cztd;

import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

public class GetMerchantPositionRequest extends BasePageRequest {

    @ApiModelProperty(value = "商户简称")
    private String shopShortName;

    @ApiModelProperty(value = "商户ID")
    private Integer shopID;

    private Integer status;


    /**
     * 版本类型
     * 1: A版本
     * 2: B版本
     */
    @ApiModelProperty("版本类型")
    private Integer versionType;
    @Override
    public String validate() {
        if (getMallID() == null) {
            return "请携带商场ID";
        }
        return null;
    }


    public Integer getShopID() {
        return shopID;
    }

    public void setShopID(Integer shopID) {
        this.shopID = shopID;
    }

    public String getShopShortName() {
        return shopShortName;
    }

    public void setShopShortName(String shopShortName) {
        this.shopShortName = shopShortName;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public Integer getVersionType() {
        return versionType;
    }

    public void setVersionType(Integer versionType) {
        this.versionType = versionType;
    }
}
