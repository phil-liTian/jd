package com.jd.mallcoo.custom.contract.dto.ifs;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.contract.base.BaseDto;

import java.time.LocalDate;
import java.time.LocalDateTime;

public class BabyInfoResponse extends BaseDto {
    private String babyNeikName;

    @JsonFormat(pattern = "yyyy-MM-dd",timezone = "GMT+8")
    private LocalDate babyBirthDay;
    private Integer babySex;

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
