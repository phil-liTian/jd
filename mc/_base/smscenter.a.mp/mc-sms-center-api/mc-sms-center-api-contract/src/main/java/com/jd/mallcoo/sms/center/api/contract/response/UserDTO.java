package com.jd.mallcoo.sms.center.api.contract.response;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import org.hibernate.validator.constraints.Length;
import com.jd.mallcoo.sms.center.api.contract.base.BaseDTO;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;

/**
 * 学生返回类
 *
 * @author mallcoo
 */
@ApiModel("用户返回类")
public class UserDTO extends BaseDTO {
    /**
     * 手机号
     */
    @ApiModelProperty(value = "手机号", required = true)
    private String mobile;

    /**
     * 姓名
     */
    @Length(min = 1, max = 20)
    @ApiModelProperty(value = "姓名", required = true)
    private String name;

    /**
     * 分数
     */
    @NotNull
    @Min(0)
    @ApiModelProperty(value = "性别", required = true)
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
