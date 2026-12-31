package com.jd.mallcoo.mp.pojo.entity;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

import java.io.Serializable;

/**
 * 电话号码
 */
@Data
public class TelPhone implements Serializable {

    public TelPhone() {}
    public TelPhone(String phone) {
        this.phone = phone;
    }

    private static final long serialVersionUID = 1L;

    /**
     * 号码说明
     */
    @Field("PhoneRemark")
    private String phoneRemark;

    /**
     * 固定电话号码
     */
    @Field("Phone")
    private String phone;
}
