package com.jd.mallcoo.invitelease.api.contract.response;

import io.swagger.v3.oas.annotations.media.Schema;
import org.hibernate.validator.constraints.Length;
import com.jd.mallcoo.invitelease.api.contract.base.BaseDTO;

import jakarta.validation.constraints.Min;
import jakarta.validation.constraints.NotNull;

/**
 * 学生返回类
 *
 * @author mallcoo
 */
@Schema(description = "用户")
public class UserDTO extends BaseDTO {
    /**
     * 手机号
     */
    @Schema(description = "手机号", required = true)
    private String mobile;

    /**
     * 姓名
     */
    @Length(min = 1, max = 20)
    @Schema(description = "姓名", required = true)
    private String name;


    /**
     * 分数
     */
    @NotNull
    @Min(0)
    @Schema(description = "性别", required = true)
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
