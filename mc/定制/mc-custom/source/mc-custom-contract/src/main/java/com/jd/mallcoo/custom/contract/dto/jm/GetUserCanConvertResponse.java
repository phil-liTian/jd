package com.jd.mallcoo.custom.contract.dto.jm;

import java.time.LocalDateTime;

public class GetUserCanConvertResponse {

    private String icon;
    private String backGroundImg;
    private LocalDateTime activationTime;
    private Boolean transform;
    private String bonus;


    public String getBonus() {
        return bonus;
    }

    public void setBonus(String bonus) {
        this.bonus = bonus;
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

    public LocalDateTime getActivationTime() {
        return activationTime;
    }

    public void setActivationTime(LocalDateTime activationTime) {
        this.activationTime = activationTime;
    }

    public Boolean getTransform() {
        return transform;
    }

    public void setTransform(Boolean transform) {
        this.transform = transform;
    }

    public Boolean getCanShow(){
        if(activationTime!=null){
            return activationTime.isAfter(LocalDateTime.now());
        }
        return null;
    }
}
