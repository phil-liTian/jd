package com.jd.mallcoo.open.contract.mpapi.dto;

/**
 * @author zhangzhiheng19
 */
public class AuthorityDTO {

    /**
     * 主键，权限ID
     */
    private long id;

    /**
     * 所属权限分类ID
     */
    private long authorityClassifyID;

    /**
     * 权限名称
     */
    private String name;

    /**
     * 接口名称(例：/coupon/getCoupon)
     */
    private String apiName;

    /**
     * 接口描述
     */
    private String apiDesc;

    /**
     * 是否重定向（到接口配置）
     */
    private boolean isRedirect;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public long getAuthorityClassifyID() {
        return authorityClassifyID;
    }

    public void setAuthorityClassifyID(long authorityClassifyID) {
        this.authorityClassifyID = authorityClassifyID;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getApiName() {
        return apiName;
    }

    public void setApiName(String apiName) {
        this.apiName = apiName;
    }

    public String getApiDesc() {
        return apiDesc;
    }

    public void setApiDesc(String apiDesc) {
        this.apiDesc = apiDesc;
    }

    public boolean getIsRedirect() {
        return isRedirect;
    }

    public void setIsRedirect(boolean redirect) {
        isRedirect = redirect;
    }
}
