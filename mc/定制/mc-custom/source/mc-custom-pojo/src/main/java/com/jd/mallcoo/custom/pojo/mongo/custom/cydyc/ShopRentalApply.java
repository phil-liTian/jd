package com.jd.mallcoo.custom.pojo.mongo.custom.cydyc;

import com.jd.mallcoo.custom.common.enums.BizStatusEnum;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.UserTypeManager;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 商户租赁申请记录表
 */
@Document(collection = "ShopRentalApply")
public class ShopRentalApply extends BaseIDEntity {


    /*userid*/
    @Field(value = "UserID")
    private String userId;

    public String getUserId() {
        return userId;
    }

    public void setUserId(String userId) {
        this.userId = userId;
    }

    /*品牌公司名称*/
    @Field(value = "CompanyName")
    private String companyName;

    /*法人姓名*/
    @Field(value = "CorporateName")
    private String corporateName;

    /*法人身份证号*/
    @Field(value = "CorporateIDNum")
    private String corporateIDNum;

    /*股东姓名*/
    @Field(value = "ShareholderName")
    private String shareholderName;

    /*股东结构*/
    @Field(value = "ShareholderStructure")
    private String shareholderStructure;

    /*全国核心商圈入驻情况*/
    @Field(value = "BusinessDistrict")
    private String businessDistrict;

    /*购物中心入驻情况*/
    @Field(value = "ShoppingMall")
    private String shoppingMall;

    /*北京区域店铺数量*/
    @Field(value = "ShopNumber")
    private String shopNumber;

    /*品牌资料信息*/
    @Field(value = "BrandInfo")
    private String brandInfo;

    /*是否有线上销售渠道*/
    @Field(value = "OnlineChannelInfo")
    private String onlineChannelInfo;

    /*关注类型*/
    @Field(value = "FollowType")
    private List<Integer> followType;

    /*联系方式*/
    @Field(value = "ContactInfo")
    private String contactInfo;

    /*提交时间 = creattime = 创建时间*/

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
