package com.jd.mallcoo.custom.contract.dto.jm;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.contract.IValidate;
import com.jd.mallcoo.custom.contract.base.ICustomValidate;
import com.jd.mallcoo.custom.contract.base.ShopFloor;
import com.jd.mallcoo.custom.contract.base.TelPhone;

import java.util.List;

public class SyncShopRequest implements ICustomValidate {
    //@ApiModelProperty("商场Id")
    private Long mallId;
    //@ApiModelProperty("商家名称")
    private String name;
    //@ApiModelProperty("补充名称(门店名称)(别名)")
    private String secondaryName;
    //@ApiModelProperty("商家名称")
    private String shopCode;
    //@ApiModelProperty("面积")
    private Double area;
    //@ApiModelProperty("快速查询号")
    private String searchNum;
    //@ApiModelProperty("拼音")
    private String pinYin;
    //@ApiModelProperty("业态ID 一级")
    private String commercialTypeID;
//    //@ApiModelProperty("业态名称 一级")
//    private String commercialTypeName;
    //@ApiModelProperty("业态ID 一级")
    private String subCommercialTypeID;
//    //@ApiModelProperty("业态名称 一级")
//    private String subCommercialTypeName;
    //@ApiModelProperty("商家类型")
    private Integer shopType;
    //@ApiModelProperty("商家模式")
    private Integer opStatus;
    private Integer shopMode;
    //@ApiModelProperty("简介")
    private String desc;
    //@ApiModelProperty("商家地址")
    private String address;
    //@ApiModelProperty("商家电话列表")
    private List<TelPhone> telPhoneList;
    //@ApiModelProperty("Logo")
    private String logo;
    //@ApiModelProperty("商家、品牌宣传图片(头图)")
    private String photo;
    //@ApiModelProperty("商家楼层列表")
    private List<ShopFloor> shopFloorList;
    //@ApiModelProperty("营业时间")
    private String businessHours;
    //@ApiModelProperty("街区ID")
    private Integer blockId;
    //@ApiModelProperty("街区名称")
    private String blockName;
    //@ApiModelProperty("主数据系统商家id")
    private String mainId;
    //@ApiModelProperty("状态")
    private Integer status;
//    @ApiModelProperty("修改人ID")
    private Long updatorId;
    //@ApiModelProperty("修改人")
    private String updator;

    public Integer getOpStatus() {
        if(opStatus==null){
            opStatus=0;
        }
        switch (opStatus) {
            case 20:
            case 30:
                return 4;
            case 40:
                return 3;
            case 50:
                return 1;
        }
        return 0;
    }

    public void setOpStatus(Integer opStatus) {
        this.opStatus = opStatus;
    }

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getSecondaryName() {
        switch (secondaryName){
            case  "10" :
                return "商铺";
            case "40":
                return "场地/摊位";
        }
        return null;
    }

    public void setSecondaryName(String secondaryName) {
        this.secondaryName = secondaryName;
    }

    public String getShopCode() {
        return shopCode;
    }

    public void setShopCode(String shopCode) {
        this.shopCode = shopCode;
    }

    public Double getArea() {
        return area;
    }

    public void setArea(Double area) {
        this.area = area;
    }

    public String getSearchNum() {
        return searchNum;
    }

    public void setSearchNum(String searchNum) {
        this.searchNum = searchNum;
    }

    public String getPinYin() {
        return pinYin;
    }

    public void setPinYin(String pinYin) {
        this.pinYin = pinYin;
    }

    public String getCommercialTypeID() {
        return commercialTypeID;
    }

    public void setCommercialTypeID(String commercialTypeID) {
        this.commercialTypeID = commercialTypeID;
    }

    public String getSubCommercialTypeID() {
        return subCommercialTypeID;
    }

    public void setSubCommercialTypeID(String subCommercialTypeID) {
        this.subCommercialTypeID = subCommercialTypeID;
    }

//    public String getCommercialTypeName() {
//        return commercialTypeName;
//    }
//
//    public void setCommercialTypeName(String commercialTypeName) {
//        this.commercialTypeName = commercialTypeName;
//    }



//    public String getSubCommercialTypeName() {
//        return subCommercialTypeName;
//    }
//
//    public void setSubCommercialTypeName(String subCommercialTypeName) {
//        this.subCommercialTypeName = subCommercialTypeName;
//    }

    public Integer getShopType() {
        return shopType;
    }

    public void setShopType(Integer shopType) {
        this.shopType = shopType;
    }

    public Integer getShopMode() {
        return shopMode;
    }

    public void setShopMode(Integer shopMode) {
        this.shopMode = shopMode;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public String getAddress() {
        return address;
    }

    public void setAddress(String address) {
        this.address = address;
    }

    public List<TelPhone> getTelPhoneList() {
        return telPhoneList;
    }

    public void setTelPhoneList(List<TelPhone> telPhoneList) {
        this.telPhoneList = telPhoneList;
    }

    public String getLogo() {
        return logo;
    }

    public void setLogo(String logo) {
        this.logo = logo;
    }

    public String getPhoto() {
        return photo;
    }

    public void setPhoto(String photo) {
        this.photo = photo;
    }

    public List<ShopFloor> getShopFloorList() {
        return shopFloorList;
    }

    public void setShopFloorList(List<ShopFloor> shopFloorList) {
        this.shopFloorList = shopFloorList;
    }

    public String getBusinessHours() {
        return businessHours;
    }

    public void setBusinessHours(String businessHours) {
        this.businessHours = businessHours;
    }

    public Integer getBlockId() {
        return blockId;
    }

    public void setBlockId(Integer blockId) {
        this.blockId = blockId;
    }

    public String getBlockName() {
        return blockName;
    }

    public void setBlockName(String blockName) {
        this.blockName = blockName;
    }

    public String getMainId() {
        return mainId;
    }

    public void setMainId(String mainId) {
        this.mainId = mainId;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public Long getUpdatorId() {
        return updatorId;
    }

    public void setUpdatorId(Long updatorId) {
        this.updatorId = updatorId;
    }

    public String getUpdator() {
        return updator;
    }

    public void setUpdator(String updator) {
        this.updator = updator;
    }

    @Override
    public String validate() {
        if (mallId == null || mallId <= 0) {
            return "商场id错误";
        }
        if (StrUtil.isBlank(name)) {
            return "商家名称不能为空";
        }
//        if (updatorId == null || updatorId <= 0) {
//            return "更新人id错误";
//        }
//        if (StrUtil.isBlank(updator)) {
//            return "更新人不能为空";
//        }
        if(getSecondaryName()==null){
            return "非商铺、场地/摊位商户";
        }
        return null;
    }
}
