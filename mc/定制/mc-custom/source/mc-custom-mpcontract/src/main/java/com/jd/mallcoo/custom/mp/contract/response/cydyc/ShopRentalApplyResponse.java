package com.jd.mallcoo.custom.mp.contract.response.cydyc;

import com.jd.mallcoo.custom.common.annotations.ExcelAttribute;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liupeng
 * @date 2022/1/7, 0007 16:20
 */
public class ShopRentalApplyResponse {

    /*id*/
    @ApiModelProperty(value = "申请ID")
    @ExcelAttribute(order = 1, headerName = "申请ID")
    private long id;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    /*userid*/
    @ApiModelProperty(value = "UserID")
    private String userId;


    /*品牌公司名称*/
    @ApiModelProperty(value = "CompanyName")
    @ExcelAttribute(order = 2, headerName = "品牌公司名称")
    private String companyName;

    /*法人姓名*/
    @ApiModelProperty(value = "CorporateName")
    @ExcelAttribute(order = 3, headerName = "法人姓名")
    private String corporateName;

    /*法人身份证号*/
    @ApiModelProperty(value = "CorporateIDNum")
    @ExcelAttribute(order = 4, headerName = "法人身份证号")
    private String corporateIDNum;

    /*股东姓名*/
    @ApiModelProperty(value = "ShareholderName")
    @ExcelAttribute(order = 5, headerName = "股东姓名")
    private String shareholderName;

    /*股东结构*/
    @ApiModelProperty(value = "ShareholderStructure")
    @ExcelAttribute(order = 6, headerName = "股东结构")
    private String shareholderStructure;

    /*全国核心商圈入驻情况*/
    @ApiModelProperty(value = "BusinessDistrict")
    @ExcelAttribute(order = 7, headerName = "全国核心商圈入驻情况")
    private String businessDistrict;

    /*购物中心入驻情况*/
    @ApiModelProperty(value = "ShoppingMall")
    @ExcelAttribute(order = 8, headerName = "购物中心入驻情况")
    private String shoppingMall;

    /*北京区域店铺数量*/
    @ApiModelProperty(value = "ShopNumber")
    @ExcelAttribute(order = 9, headerName = "北京区域店铺数量")
    private String shopNumber;

    /*品牌资料信息*/
    @ApiModelProperty(value = "BrandInfo")
    @ExcelAttribute(order = 10, headerName = "品牌资料信息")
    private String brandInfo;

    /*是否有线上销售渠道*/
    @ApiModelProperty(value = "OnlineChannelInfo")
    @ExcelAttribute(order = 11, headerName = "是否有线上销售渠道")
    private String onlineChannelInfo;

    /*关注类型*/
    @ApiModelProperty(value = "FollowType")
    private List<Integer> followType;

    /*关注类型描述*/
    @ApiModelProperty(value = "FollowTypeDes")
    @ExcelAttribute(order = 12, headerName = "关注类型描述")
    private String followTypeDes;

    /*联系方式*/
    @ApiModelProperty(value = "ContactInfo")
    @ExcelAttribute(order = 13, headerName = "联系方式")
    private String contactInfo;

    /**
     * 记录创建时间
     */
    @ApiModelProperty("记录创建时间")
    private LocalDateTime createTime;

    /**
     * 记录创建时间
     */
    @ApiModelProperty("记录创建时间")
    @ExcelAttribute(order = 14, headerName = "记录创建时间")
    private String applyTimeStr;

    public String getApplyTimeStr() {
        return applyTimeStr;
    }

    public void setApplyTimeStr(String applyTimeStr) {
        this.applyTimeStr = applyTimeStr;
    }

    public String getUserId() {
        return userId;
    }

    public void setUserId(String userId) {
        this.userId = userId;
    }
    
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


    public String getFollowTypeDes() {
        return followTypeDes;
    }

    public void setFollowTypeDes(String followTypeDes) {
        this.followTypeDes = followTypeDes;
    }

    public String getContactInfo() {
        return contactInfo;
    }

    public void setContactInfo(String contactInfo) {
        this.contactInfo = contactInfo;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

}