package com.jd.mallcoo.custom.pojo.mongo.custom.jm;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.annotation.Transient;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDate;
import java.time.LocalDateTime;

@Document(collection = "JMConvertDateConfig")
public class JMConvertDateConfig extends BaseMallIdEntity {

    @Field("Icon")
    private String icon;
    @Field("BackGroundImg")
    private String backGroundImg;
    @Field("ActivationTime")
    private LocalDateTime activationTime;

    public LocalDateTime getActivationTime() {
        return activationTime;
    }

    public void setActivationTime(LocalDateTime activationTime) {
        this.activationTime = activationTime;
    }

    public String getIcon() {
        return icon;
    }

    public void setIcon(String icon) {
        this.icon = icon;
    }

    public String getBackGroundImg() {
        return backGroundImg;
    }

    public void setBackGroundImg(String backGroundImg) {
        this.backGroundImg = backGroundImg;
    }

    @Transient
    public Boolean getCanShow(){
        if(activationTime!=null){
            return activationTime.isAfter(LocalDateTime.now());
        }
        return false;
    }
}
