package com.jd.mallcoo.service.contract.dto.v1.querycvr.model;

import com.jd.mallcoo.service.contract.dto.v1.querycvr.entity.MallCommercialType;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * 商户信息
 */
@ApiModel("商户信息")
public class ShopVerificationModel {

    @ApiModelProperty(value = "商户ID", required = false)
    private long ID;

    @ApiModelProperty(value = "商户名称(品牌名称)", required = false)
    private String Name;

    @ApiModelProperty(value = "商户Logo(品牌Logo)", required = false)
    private String Logo;

    @ApiModelProperty(value = "是否开启核销口令", required = false)
    private boolean HasPasswordForVerify;

    @ApiModelProperty(value = "开启口令核销的模块（Enum->QrCodeType）", required = false)
    private List<Integer> FunModuleList;

    @ApiModelProperty(value = "业态信息", required = false)
    private MallCommercialType MCT;

    public long getID() {
        return ID;
    }

    public void setID(long ID) {
        this.ID = ID;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public String getLogo() {
        return Logo;
    }

    public void setLogo(String Logo) {
        this.Logo = Logo;
    }

    public boolean getHasPasswordForVerify() {
        return HasPasswordForVerify;
    }

    public void setHasPasswordForVerify(boolean HasPasswordForVerify) {
        this.HasPasswordForVerify = HasPasswordForVerify;
    }

    public List<Integer> getFunModuleList() {
        return FunModuleList;
    }

    public void setFunModuleList(List<Integer> FunModuleList) {
        this.FunModuleList = FunModuleList;
    }

    public MallCommercialType getMCT() {
        return MCT;
    }

    public void setMCT(MallCommercialType MCT) {
        this.MCT = MCT;
    }

    public ShopVerificationModel() {
        this.MCT = new MallCommercialType();
    }

    public ShopVerificationModel(long ID, String name, String logo, MallCommercialType MCT, boolean hasPasswordForVerify, List<Integer> funModuleList) {
        this.ID = ID;
        Name = name;
        Logo = logo;
        HasPasswordForVerify = hasPasswordForVerify;
        FunModuleList = funModuleList;
        this.MCT = MCT;
    }
}
