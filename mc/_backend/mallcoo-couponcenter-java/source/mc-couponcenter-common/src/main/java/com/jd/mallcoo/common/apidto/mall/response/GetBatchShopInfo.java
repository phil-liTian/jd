package com.jd.mallcoo.common.apidto.mall.response;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

@ApiModel("根据商户ID集合获取其对应的商户基本信息 Model")
public class GetBatchShopInfo {

    @ApiModelProperty(value = "商户ID", required = false)
    private long ShopID;

    @ApiModelProperty(value = "商户名", required = false)
    private String Name;

    @ApiModelProperty(value = "商户自定义编号", required = false)
    private String ShopCode;

    @ApiModelProperty(value = "商户Logo", required = false)
    private String ShopLogo;

    public GetBatchShopInfo() {
    }

    @ApiModelProperty(value = "业态ID", required = false)
    private int TypeID;

    @ApiModelProperty(value = "业态名", required = false)
    private String TypeName;

    public long getShopID() {
        return ShopID;
    }

    public void setShopID(long ShopID) {
        this.ShopID = ShopID;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public String getShopCode() {
        return ShopCode;
    }

    public void setShopCode(String ShopCode) {
        this.ShopCode = ShopCode;
    }

    public String getShopLogo() {
        return ShopLogo;
    }

    public void setShopLogo(String ShopLogo) {
        this.ShopLogo = ShopLogo;
    }

    public int getTypeID() {
        return TypeID;
    }

    public void setTypeID(int TypeID) {
        this.TypeID = TypeID;
    }

    public String getTypeName() {
        return TypeName;
    }

    public void setTypeName(String TypeName) {
        this.TypeName = TypeName;
    }
}