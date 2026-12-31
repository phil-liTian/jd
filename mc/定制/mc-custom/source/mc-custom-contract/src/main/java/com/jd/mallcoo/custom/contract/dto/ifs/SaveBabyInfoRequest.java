package com.jd.mallcoo.custom.contract.dto.ifs;

import cn.hutool.core.util.StrUtil;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.contract.base.IdRequest;

import java.time.LocalDate;
import java.time.LocalDateTime;

public class SaveBabyInfoRequest extends IdRequest {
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

    @Override
    public String validate() {
        if(StrUtil.isEmpty(babyNeikName)){
            return  "宝贝昵称不能为空";
        }
        if(babySex==null){
            return  "宝贝性别不能为空";
        }
        if(babyBirthDay==null){
            return  "宝贝生日不能为空";
        }
        return super.validate();
    }
}
