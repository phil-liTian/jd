package com.jd.mallcoo.mp.user.contract.pmsn.dto;

import com.jd.mallcoo.mp.user.contract.dto.BaseDTO;
import lombok.Data;

/**
 * 登录设置类
 *
 * @author damon
 * @date 2020-08-18
 */
@Data
public class AuthConfigDTO extends BaseDTO {
    /**
     * 集团id
     */
    private Long groupId;

    /**
     * 集团名称
     */
    private String groupName;

    /**
     * 商场ID
     */
    private Long mallId;

    /**
     * 商场名称
     */
    private String mallName;

    /**
     * 配置枚举
     */
    private Integer authOrgType;
    /**
     * 是否指定用户
     */
    private Integer hasAppointUser;
    /**
     * 指定的用户账号列表
     */
    private String appointUserName;

    /**
     * 是否开启二次验证
     */
    private Boolean auth;

    /**
     * 二次验证类型
     */
    private Integer authType;

    /**
     * 是否开启闲置登出
     */
    private Boolean autoLogout;

    /**
     * 闲置登出时间（单位分钟）
     */
    private Integer autoLogoutMinute;

    /**
     * 是否开启强制修改密码
     */
    private Boolean forceModifyPassword;

    /**
     * 修改密码有效天数【大于0】
     */
    private Integer modifyValidDays;
}
