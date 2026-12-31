package com.jd.mallcoo.service.contract.dto.v1.querycoupon.model;

import com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity.GetShopByCVRID_Out;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;

/**
 * 根据券模板ID获取其对应商户以及业态基本信息 出参
 */
@ApiModel("根据券模板ID获取其对应商户以及业态基本信息 出参")
public class GetShopByCVRIDModel {

    @ApiModelProperty(value = "商场ID", required = false)
    private long MallID;

    @ApiModelProperty(value = "商场名", required = false)
    private String MallName;

    @ApiModelProperty(value = "业态ID", required = false)
    private long TypeID;

    @ApiModelProperty(value = "业态名", required = false)
    private String TypeName;

    @ApiModelProperty(value = "对应商户列表", required = false)
    private List<GetShopByCVRID_Out> ShopList;

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }

    public String getMallName() {
        return MallName;
    }

    public void setMallName(String mallName) {
        MallName = mallName;
    }

    public long getTypeID() {
        return TypeID;
    }

    public void setTypeID(long typeID) {
        TypeID = typeID;
    }

    public String getTypeName() {
        return TypeName;
    }

    public void setTypeName(String typeName) {
        TypeName = typeName;
    }

    public List<GetShopByCVRID_Out> getShopList() {
        return ShopList;
    }

    public void setShopList(List<GetShopByCVRID_Out> shopList) {
        ShopList = shopList;
    }
}
