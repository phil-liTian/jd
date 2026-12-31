package com.jd.mallcoo.custom.mp.contract.request.henglong;

import com.fasterxml.jackson.annotation.JsonProperty;

public class CreateTenantDTO {

    /// <summary>
    /// 客户类型 Int 是 选项，具体看下方明细表
    /// </summary>
    @JsonProperty("CustomerType")
    private int customerType;
    /// <summary>
    /// 客户编号 String 是   //生成唯一编号 mp:shopid
    /// </summary>
    @JsonProperty("AccountNumber")
    private String accountNumber;
    /// <summary>
    /// 猫酷编码,生成唯一编码用于更新是的查询
    /// </summary>
    @JsonProperty("MallcooCode")
    private String mallcooCode;
    /// <summary>
    ///  客户名称 String 否
    /// </summary>
    @JsonProperty("StoreName")
    private String storeName;
    /// <summary>
    ///  商户名称    String 否
    /// </summary>
    @JsonProperty("TenantName")
    private String tenantName;
    /// <summary>
    /// 商户英文名称  String 否
    /// </summary>
    @JsonProperty("TenantNameEN")
    private String tenantNameEN;
    /// <summary>
    /// 商户简体名称  String 否
    /// </summary>
    @JsonProperty("TenantNameCH")
    private String tenantNameCH;
    /// <summary>
    /// 商户繁体名称  String 否
    /// </summary>
    @JsonProperty("TenantNameCHT")
    private String tenantNameCHT;
    /// <summary>
    /// 商户名称拼音  String 否
    /// </summary>
    @JsonProperty("TenantNameP")
    private String tenantNameP;
    /// <summary>
    /// 商户类型    Int 否   选项，具体看下方明细表
    /// </summary>
    @JsonProperty("StoreType")
    private int storeType;
    /// <summary>
    /// 品牌类别 Int 否 选项，具体看下方明细表
    /// </summary>
    @JsonProperty("BrandCategory")
    private int brandCategory;
    /// <summary>
    /// 状态 Int 是 值为1表示启用，值为2表示停用。
    /// </summary>
    @JsonProperty("StatusCode")
    private int statusCode;
    /// <summary>
    /// 使用SmartPos小票商户  Int 否   值为1表示是，值为2表示否。
    /// </summary>
    @JsonProperty("IsSmartPosTenant")
    private int isSmartPosTenant;
    /// <summary>
    /// 允许拍照上传商户    String 否   值为1表示是，值为2表示否。
    /// </summary>
    @JsonProperty("IsMallcooTenant")
    private int isMallcooTenant;
    /// <summary>
    /// 楼层  String 否
    /// </summary>
    @JsonProperty("Floor")
    private String floor;
    /// <summary>
    /// 门牌号 String 否
    /// </summary>
    @JsonProperty("HouseNumber")
    private String houseNumber;
    /// <summary>
    /// 是否复式    Int 否   值为1表示是，值为2表示否。
    /// </summary>
    @JsonProperty("WhetherLoft")
    private int whetherLoft;
    /// <summary>
    /// 联系电话    String 否
    /// </summary>
    @JsonProperty("AddressPhone")
    private String addressPhone;
    /// <summary>
    /// 是否参与活动  Int 否   值为1表示是，值为2表示否
    /// </summary>
    @JsonProperty("WhetherParticipateInTheActivity")
    private int whetherParticipateInTheActivity;
    /// <summary>
    /// 最大积分 Decimal 否
    /// </summary>
    @JsonProperty("MaxPoint")
    private Double maxPoint;
    /// <summary>
    /// (x)元/1积分 Decimal 否
    /// </summary>
    @JsonProperty("PerPointMoney")
    private Double perPointMoney;
    /// <summary>
    /// (X)积分/元 Decimal 否 由PerPointMoney换算得出（PerPointMoney/1）
    /// </summary>
    @JsonProperty("AccountPointExchange")
    private Double accountPointExchange;
    /// <summary>
    /// 备注  String 否
    /// </summary>
    @JsonProperty("Description")
    private String description;
    /// <summary>
    /// 传真  String 否   当客户类型为“集团”时填写
    /// </summary>
    @JsonProperty("Fax")
    private String fax;
    /// <summary>
    /// 母公司 String 否   当客户类型为“集团”时填写
    /// </summary>
    @JsonProperty("ParentCompany")
    private String parentCompany;
    /// <summary>
    /// 网站 String 否   当客户类型为“集团”时填写
    /// </summary>
    @JsonProperty("WebSiteUrl")
    private String webSiteUrl;
    /// <summary>
    /// 客户英文名称 String 否   当客户类型为“集团”时填写
    /// </summary>
    @JsonProperty("AccountEnglish")
    private String accountEnglish;
    /// <summary>
    /// 电话 String 否   当客户类型为“集团”时填写
    /// </summary>
    @JsonProperty("Telephone")
    private String telephone;

    // Getters and Setters


    public int getCustomerType() {
        return customerType;
    }

    public void setCustomerType(int customerType) {
        this.customerType = customerType;
    }

    public String getAccountNumber() {
        return accountNumber;
    }

    public void setAccountNumber(String accountNumber) {
        this.accountNumber = accountNumber;
    }

    public String getMallcooCode() {
        return mallcooCode;
    }

    public void setMallcooCode(String mallcooCode) {
        this.mallcooCode = mallcooCode;
    }

    public String getStoreName() {
        return storeName;
    }

    public void setStoreName(String storeName) {
        this.storeName = storeName;
    }

    public String getTenantName() {
        return tenantName;
    }

    public void setTenantName(String tenantName) {
        this.tenantName = tenantName;
    }

    public String getTenantNameEN() {
        return tenantNameEN;
    }

    public void setTenantNameEN(String tenantNameEN) {
        this.tenantNameEN = tenantNameEN;
    }

    public String getTenantNameCH() {
        return tenantNameCH;
    }

    public void setTenantNameCH(String tenantNameCH) {
        this.tenantNameCH = tenantNameCH;
    }

    public String getTenantNameCHT() {
        return tenantNameCHT;
    }

    public void setTenantNameCHT(String tenantNameCHT) {
        this.tenantNameCHT = tenantNameCHT;
    }

    public String getTenantNameP() {
        return tenantNameP;
    }

    public void setTenantNameP(String tenantNameP) {
        this.tenantNameP = tenantNameP;
    }

    public int getStoreType() {
        return storeType;
    }

    public void setStoreType(int storeType) {
        this.storeType = storeType;
    }

    public int getBrandCategory() {
        return brandCategory;
    }

    public void setBrandCategory(int brandCategory) {
        this.brandCategory = brandCategory;
    }

    public int getStatusCode() {
        return statusCode;
    }

    public void setStatusCode(int statusCode) {
        this.statusCode = statusCode;
    }

    public int getIsSmartPosTenant() {
        return isSmartPosTenant;
    }

    public void setIsSmartPosTenant(int isSmartPosTenant) {
        this.isSmartPosTenant = isSmartPosTenant;
    }

    public int getIsMallcooTenant() {
        return isMallcooTenant;
    }

    public void setIsMallcooTenant(int isMallcooTenant) {
        this.isMallcooTenant = isMallcooTenant;
    }

    public String getFloor() {
        return floor;
    }

    public void setFloor(String floor) {
        this.floor = floor;
    }

    public String getHouseNumber() {
        return houseNumber;
    }

    public void setHouseNumber(String houseNumber) {
        this.houseNumber = houseNumber;
    }

    public int getWhetherLoft() {
        return whetherLoft;
    }

    public void setWhetherLoft(int whetherLoft) {
        this.whetherLoft = whetherLoft;
    }

    public String getAddressPhone() {
        return addressPhone;
    }

    public void setAddressPhone(String addressPhone) {
        this.addressPhone = addressPhone;
    }

    public int getWhetherParticipateInTheActivity() {
        return whetherParticipateInTheActivity;
    }

    public void setWhetherParticipateInTheActivity(int whetherParticipateInTheActivity) {
        this.whetherParticipateInTheActivity = whetherParticipateInTheActivity;
    }

    public Double getMaxPoint() {
        return maxPoint;
    }

    public void setMaxPoint(Double maxPoint) {
        this.maxPoint = maxPoint;
    }

    public Double getAccountPointExchange() {
        return accountPointExchange;
    }

    public void setAccountPointExchange(Double accountPointExchange) {
        this.accountPointExchange = accountPointExchange;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public String getFax() {
        return fax;
    }

    public void setFax(String fax) {
        this.fax = fax;
    }

    public String getParentCompany() {
        return parentCompany;
    }

    public void setParentCompany(String parentCompany) {
        this.parentCompany = parentCompany;
    }

    public String getWebSiteUrl() {
        return webSiteUrl;
    }

    public void setWebSiteUrl(String webSiteUrl) {
        this.webSiteUrl = webSiteUrl;
    }

    public String getAccountEnglish() {
        return accountEnglish;
    }

    public void setAccountEnglish(String accountEnglish) {
        this.accountEnglish = accountEnglish;
    }

    public String getTelephone() {
        return telephone;
    }

    public void setTelephone(String telephone) {
        this.telephone = telephone;
    }

    public Double getPerPointMoney() {
        return perPointMoney;
    }

    public void setPerPointMoney(Double pMoney) {
        perPointMoney = pMoney;
        if(pMoney != null){
            accountPointExchange = 1 / pMoney;
        }
    }

}
