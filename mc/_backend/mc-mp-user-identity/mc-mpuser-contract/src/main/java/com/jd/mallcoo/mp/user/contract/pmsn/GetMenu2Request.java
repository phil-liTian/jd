package com.jd.mallcoo.mp.user.contract.pmsn;

/**
 * 新版菜单信息请求
 *
 * @author xingyuyang
 * @date 2022-03-23
 */
public class GetMenu2Request {
    /**
     * 菜单AppID
     */
    private Integer appId;
    /**
     * 菜单AppID
     */
    private String appName;
    /**
     * 集团ID
     */
    private Long groupId;
    /**
     * 子集团ID
     */
    private Long subGroupId;
    /**
     * 商场ID
     */
    private Long mallId;
    /**
     * 商户ID
     */
    private Long shopId;


    public Integer getAppId() {
        return appId;
    }

    public void setAppId(Integer appId) {
        this.appId = appId;
    }

    public String getAppName() {
        return appName;
    }

    public void setAppName(String appName) {
        this.appName = appName;
    }

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getSubGroupId() {
        return subGroupId;
    }

    public void setSubGroupId(Long subGroupId) {
        this.subGroupId = subGroupId;
    }

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public Long getShopId() {
        return shopId;
    }

    public void setShopId(Long shopId) {
        this.shopId = shopId;
    }
}
