package com.jd.mallcoo.mp.user.contract.pmsn;

import com.jd.mallcoo.framework.validators.annotation.InList;
import lombok.Data;
import org.hibernate.validator.constraints.Length;
import org.hibernate.validator.constraints.Range;

import javax.validation.constraints.Min;
import java.util.List;

/**
 * 新增登录设置参数类
 *
 * @author damon
 * @date 2020-08-18
 */
@Data
public class InsertAuthConfigRequest {
    /**
     * 组织类型
     */
    @InList(value = {1, 2, 3}, message = "组织类型参数错误")
    private int authOrganizationType;

    /**
     * 集团id/商场id
     */
    @Min(value = 1, message = "组织id必须大于0")
    private long organizationId;

    /**
     * 集团名称/商场名称
     */
    @Length(max = 20, message = "集团或商场名称长度为0到20个字符")
    private String organizationName;
    /**
     * 是否指定用户
     */
    private Integer hasAppointUser;
    /**
     * 指定的用户账号列表
     */
    private String appointUserName;
    /**
     * 是否闲置登出
     */
    private boolean autoLogout;

    /**
     * 闲置登出时长，单位：分。不开启闲置登出时，该字段为 null
     */
    @Range(min = 1, max = 99, message = "闲置登出时长范围为1到99分")
    private Integer autoLogoutMinute;

    /**
     * 是否开启二次验证
     */
    private boolean auth;

    /**
     * 二次验证类型，不开启二次验证时，该字段为 null
     */
    @InList(value = {1, 2}, message = "二次验证类型参数错误")
    private Integer authType;

    /**
     * 是否强制修改密码
     */
    private boolean forceModifyPassword;

    /**
     * 修改密码周期，单位：天。不开启强制修改密码时，该字段为 null
     */
    @Range(min = 1, max = 999, message = "修改密码周期范围为1到999天")
    private Integer modifyValidDays;
}
