package com.jd.mallcoo.mp.user.auth.enums;

/**
 * @author zzc
 * 认证配置类型
 */

public enum AuthOrgType {
    /**
     * 集团商场
     */
    Group(1),
    /**
     * 单商场
     */
    Mall(2),
    /**
     * 单商家
     */
    Shop(3);

    private int code;

    AuthOrgType(Integer code) {
        this.code = code;
    }
}
