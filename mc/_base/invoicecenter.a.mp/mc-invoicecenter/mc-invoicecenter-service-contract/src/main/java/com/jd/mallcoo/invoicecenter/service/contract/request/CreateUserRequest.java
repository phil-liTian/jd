package com.jd.mallcoo.invoicecenter.service.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import org.hibernate.validator.constraints.Length;

import javax.validation.constraints.NotBlank;

/**
 * @author mallcoo
 */
@ApiModel("新建用户请求类")
public class CreateUserRequest {
    /**
     * 手机号
     */
    @NotBlank
    @Length(min = 11, max = 11)
    @ApiModelProperty(value = "手机号", required = true)
    private String mobile;

    /**
     * 姓名
     */
    @NotBlank
    @Length(min = 1, max = 20)
    @ApiModelProperty(value = "姓名", required = true)
    private String name;

    /**
     * 性别
     */
    @ApiModelProperty(value = "性别", required = false)
    private Integer gender;

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Integer getGender() {
        return gender;
    }

    public void setGender(Integer gender) {
        this.gender = gender;
    }
}
