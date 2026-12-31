package com.jd.mallcoo.mp.user.contract.pmsn.dto;

import com.jd.mallcoo.mp.user.contract.dto.BaseDTO;
import lombok.Data;

/**
 * 登录验证简单类，用于列表
 *
 * @author damon
 * @date 2020-08-18
 */
@Data
public class AuthConfigSimpleDTO extends BaseDTO {

    /**
     * 集团id/商场id
     */
    private long organizationId;

    /**
     * 集团名称/商场名称
     */
    private String organizationName;

    /**
     * 用户类型
     */
    private int userType;

    /**
     * 是否开启闲置登出
     */
    private boolean autoLogout;

    /**
     * 是否开启二次验证
     */
    private boolean auth;

    /**
     * 二次验证类型
     */
    private int authType;
}
