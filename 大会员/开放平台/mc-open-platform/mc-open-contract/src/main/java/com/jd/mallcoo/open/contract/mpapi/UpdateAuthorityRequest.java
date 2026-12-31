package com.jd.mallcoo.open.contract.mpapi;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;

/**
 * @author zhangzhiheng19
 */
public class UpdateAuthorityRequest {

    /**
     * 主键，权限ID
     */
    @NotNull
    private Long id;

    /**
     * 所属权限分类ID
     */
    @NotNull
    @Min(1)
    private Long authorityClassifyID;

    /**
     * 权限名称
     */
    @NotNull
    private String name;

    /**
     * 接口名称(例：/coupon/getCoupon)
     */
    @NotNull
    private String apiName;

    /**
     * 接口描述
     */
    private String apiDesc;

    /**
     * 是否重定向（到接口配置）
     */
    private boolean isRedirect;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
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
