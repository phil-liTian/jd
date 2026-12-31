package com.jd.mallcoo.custom.contract.dto.zhonghai;

/**
 * @author liuxiaoqing45
 * @date 2025-04-29
 */
public class VerifyOwnerDto {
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
    /**
     * 手机号
     */
    private long mobile;
    /**
     * id
     */
    private long id;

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

    public long getMobile() {
        return mobile;
    }

    public void setMobile(long mobile) {
        this.mobile = mobile;
    }
}
