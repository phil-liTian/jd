package com.jd.mallcoo.custom.mp.contract.dto.ifs;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.common.annotations.ExcelAttribute;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;

import java.time.LocalDate;
import java.time.LocalDateTime;

public class BabyListResponse extends BaseDto {
    private Long userId;
    @ExcelAttribute(order = 1, headerName = "会员手机号")
    private String mobile;
    @ExcelAttribute(order = 2, headerName = "宝贝昵称")
    private String babyNeikName;
    @JsonFormat(pattern = "yyyy-MM-dd",timezone = "GMT+8")
    @ExcelAttribute(order = 3, headerName = "宝贝生日")
    private LocalDate babyBirthDay;
    @ExcelAttribute(order = 4, headerName = "宝贝性别")
    private String txtbabySex;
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
        if(babySex==1){
            txtbabySex="男";
        }
        if(babySex==0){
            txtbabySex="女";
        }
        this.babySex = babySex;
    }
}
