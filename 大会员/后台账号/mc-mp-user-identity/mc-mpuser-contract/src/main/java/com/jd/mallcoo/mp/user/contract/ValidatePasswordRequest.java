package com.jd.mallcoo.mp.user.contract;

/**
 * @author zzc
 * 查询登录配置参数实体
 */
public class ValidatePasswordRequest {

    /**
     * 密码修改天数
     */
    public long UpdateDays;

    /**
     * 商场ID
     */
    public Long MallID;

    /**
     * 集团ID
     */
    public Long GroupID;

    /**
     * 用户类型
     */
    public int AuthOrgType;
}
