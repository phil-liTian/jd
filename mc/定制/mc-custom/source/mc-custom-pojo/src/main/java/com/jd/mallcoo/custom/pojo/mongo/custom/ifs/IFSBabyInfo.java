package com.jd.mallcoo.custom.pojo.mongo.custom.ifs;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDate;
import java.time.LocalDateTime;

@Document(collection = "IFSBabyInfo")
public class IFSBabyInfo extends BaseMallIdEntity {
    @Field("UserId")
    private Long userId;
    @Field("Mobile")
    private String mobile;
    @Field("BabyNeikName")
    private String babyNeikName;
    @Field("BabyBirthDay")
    private LocalDate babyBirthDay;
    @Field("BabySex")
    private Integer babySex;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getBabyNeikName() {
        return babyNeikName;
    }

    public void setBabyNeikName(String babyNeikName) {
        this.babyNeikName = babyNeikName;
    }

    public LocalDate getBabyBirthDay() {
        return babyBirthDay;
    }

    public void setBabyBirthDay(LocalDate babyBirthDay) {
        this.babyBirthDay = babyBirthDay;
    }

    public Integer getBabySex() {
        return babySex;
    }

    public void setBabySex(Integer babySex) {
        this.babySex = babySex;
    }
}
