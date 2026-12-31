package com.jd.mallcoo.mp.user.auth;

import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;

/**
 * @author zzc
 */
public class AuthContext {
    /**
     * 商户ID
     */
    public long ShopID;

    /**
     * 商户名称
     */
    public String ShopName;

    /**
     * 商场ID
     */
    public long MallID;

    /**
     * 商场名称
     */
    public String MallName;

    /**
     * 是否为商场平台
     */
    public boolean IsMallPlatform;

    /**
     * 是否为商户平台
     */
    public boolean IsShopPlatform;

    /**
     * 是否为集团平台
     */
    public boolean IsGroupPlatform;

    /**
     * 集团ID
     */
    public long GroupID;

    /**
     * 集团名称
     */
    public String GroupName;

    /**
     * 子集团ID
     */
    public long SubGroupID;

    /**
     * 子集团名称
     */
    public String SubGroupName;

    /**
     * 登录用户信息
     */
    public CMSUserDTO CMSUser;

    public String ClientIp;

    public String UserAgent;
}
