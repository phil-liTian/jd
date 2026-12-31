package com.jd.mallcoo.custom.contract.dto.zhonghai;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;

/**
 * @author liuxiaoqing45
 * @date 2025-04-29
 */
public class OwnerRoomDto {
    /**
     * 房间号
     */
    private String roomId;
    /**
     * 项⽬名称
     */
    private  String projectName;
    /**
     * 签约时间
     */
    private  String signDate;


    public LocalDateTime getSignDateTime(){
        DateTimeFormatter formatter = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
        return LocalDateTime.parse(this.signDate, formatter);
    }

    public String getRoomId() {
        return roomId;
    }

    public void setRoomId(String roomId) {
        this.roomId = roomId;
    }

    public String getProjectName() {
        return projectName;
    }

    public void setProjectName(String projectName) {
        this.projectName = projectName;
    }

    public String getSignDate() {
        return signDate;
    }

    public void setSignDate(String signDate) {
        this.signDate = signDate;
    }
}
