package com.jd.mallcoo.invitelease.mp.contract.request;

import io.swagger.v3.oas.annotations.media.Schema;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.hibernate.validator.constraints.Length;

import jakarta.validation.constraints.NotBlank;

/**
 * @author mallcoo
 */
@Tag(name="新建用户请求类")
public class CreateUserRequest {
    /**
     * 手机号
     */
    @NotBlank
    @Length(min = 11, max = 11)
    @Schema(description = "手机号", required = true)
    private String mobile;

    /**
     * 姓名
     */
    @NotBlank
    @Length(min = 1, max = 20)
    @Schema(description = "姓名", required = true)
    private String name;

    /**
     * 性别
     */
    @Schema(description = "性别", required = false)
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
