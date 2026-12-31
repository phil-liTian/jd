package com.jd.mallcoo.custom.pojo.mongo.base;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author mallcoo
 */
@Document(collection = "User")
public class User extends BaseEntity {
    /**
     * 手机号
     */
    @Field("Mobile")
    private String mobile;

    /**
     * 姓名
     */
    @Field("Name")
    private String name;

    /**
     * 性别
     */
    @Field("Gender")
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
