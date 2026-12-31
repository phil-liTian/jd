package com.jd.mallcoo.crm.mp.contract.request;

import com.jd.mallcoo.framework.validators.annotation.InList;
import io.swagger.annotations.ApiModelProperty;
import org.hibernate.validator.constraints.Length;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-22
 */
public class SmsCodeSendRequest {
    /**
     * 集团id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "集团id", required = true)
    private Long groupId;
    /**
     * 项目id
     */
    @Min(0)
    @ApiModelProperty(value = "项目id", required = true)
    private Long projectId;
    /**
     * 手机号
     */
    @NotNull
//    @IsMobile
    @Length(max = 20)
    @ApiModelProperty(value = "手机号", required = true)
    private String mobile;
    /**
     * 验证码类型，0-未设置，1-注册，2-登录，3-忘记密码，4-修改密码，5-绑定手机，6-积分兑换，7-更换手机号
     */
    @NotNull
    @InList(value = {1, 2, 3, 4, 5, 6, 7})
    @ApiModelProperty(value = "验证码类型，1-注册，2-登录，3-忘记密码，4-修改密码，5-绑定手机，6-积分兑换，7-更换手机号", required = true)
    private Integer smsType;

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Integer getSmsType() {
        return smsType;
    }

    public void setSmsType(Integer smsType) {
        this.smsType = smsType;
    }
}
