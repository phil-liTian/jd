package com.jd.mallcoo.custom.contract.dto.chaoyangdayuecheng;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * @author liupeng
 * @date 2022/1/7, 0007 16:20
 */
public class ShopRentalApplyRequest extends BaseMallIDRequest {

    /**
     * 用户id
     */
    @ApiModelProperty(value = "用户id")
    private String userId;

    public String getUserId() {
        return userId;
    }

    public void setUserId(String userId) {
        this.userId = userId;
    }

    /*品牌公司名称*/
    @ApiModelProperty(value = "品牌公司名称")
    private String companyName;

    /*法人姓名*/
    @ApiModelProperty(value = "法人姓名")
    private String corporateName;

    /*法人身份证号*/
    @ApiModelProperty(value = "法人身份证号")
    private String corporateIDNum;

    /*股东姓名*/
    @ApiModelProperty(value = "股东姓名")
    private String shareholderName;

    /*股东结构*/
    @ApiModelProperty(value = "股东结构")
    private String shareholderStructure;

    /*全国核心商圈入驻情况*/
    @ApiModelProperty(value = "全国核心商圈入驻情况")
    private String businessDistrict;

    /*购物中心入驻情况*/
    @ApiModelProperty(value = "购物中心入驻情况")
    private String shoppingMall;

    /*北京区域店铺数量*/
    @ApiModelProperty(value = "北京区域店铺数量")
    private String shopNumber;

    /*品牌资料信息*/
    @ApiModelProperty(value = "品牌资料信息")
    private String brandInfo;

    /*是否有线上销售渠道*/
    @ApiModelProperty(value = "是否有线上销售渠道")
    private String onlineChannelInfo;

    /*关注类型*/
    @ApiModelProperty(value = "关注类型")
    private List<Integer> followType;

    /*联系方式*/
    @ApiModelProperty(value = "联系方式")
    private String contactInfo;

    public String getCompanyName() {
        return companyName;
    }

    public void setCompanyName(String companyName) {
        this.companyName = companyName;
    }

    public String getCorporateName() {
        return corporateName;
    }

    public void setCorporateName(String corporateName) {
        this.corporateName = corporateName;
    }

    public String getCorporateIDNum() {
        return corporateIDNum;
    }

    public void setCorporateIDNum(String corporateIDNum) {
        this.corporateIDNum = corporateIDNum;
    }

    public String getShareholderName() {
        return shareholderName;
    }

    public void setShareholderName(String shareholderName) {
        this.shareholderName = shareholderName;
    }

    public String getShareholderStructure() {
        return shareholderStructure;
    }

    public void setShareholderStructure(String shareholderStructure) {
        this.shareholderStructure = shareholderStructure;
    }

    public String getBusinessDistrict() {
        return businessDistrict;
    }

    public void setBusinessDistrict(String businessDistrict) {
        this.businessDistrict = businessDistrict;
    }

    public String getShoppingMall() {
        return shoppingMall;
    }

    public void setShoppingMall(String shoppingMall) {
        this.shoppingMall = shoppingMall;
    }

    public String getShopNumber() {
        return shopNumber;
    }

    public void setShopNumber(String shopNumber) {
        this.shopNumber = shopNumber;
    }

    public String getBrandInfo() {
        return brandInfo;
    }

    public void setBrandInfo(String brandInfo) {
        this.brandInfo = brandInfo;
    }

    public String getOnlineChannelInfo() {
        return onlineChannelInfo;
    }

    public void setOnlineChannelInfo(String onlineChannelInfo) {
        this.onlineChannelInfo = onlineChannelInfo;
    }

    public List<Integer> getFollowType() {
        return followType;
    }

    public void setFollowType(List<Integer> followType) {
        this.followType = followType;
    }

    public String getContactInfo() {
        return contactInfo;
    }

    public void setContactInfo(String contactInfo) {
        this.contactInfo = contactInfo;
    }
}