package com.jd.mallcoo.invitelease.pojo.mysql.entity;

import com.baomidou.mybatisplus.annotation.TableField;
import com.baomidou.mybatisplus.annotation.TableName;
import com.jd.mallcoo.invitelease.pojo.mysql.entity.base.BaseEntity;

/**
 * 用户实体
 *
 * @author mallcoo
 */
@TableName(value = "user", autoResultMap = true)
public class User extends BaseEntity {
    /**
     * 手机号
     */
    @TableField(value = "mobile")
    private String mobile;

    /**
     * 姓名
     */
    @TableField(value = "name")
    private String name;

    /**
     * 性别
     */
    @TableField(value = "gender")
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
