package com.jd.mallcoo.custom.mp.contract.dto.tianhuan;

import com.alibaba.excel.annotation.ExcelProperty;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;

import java.time.LocalDateTime;

public class GreenCheckPointRecordResponse extends BaseDto {
    /**
     * 活动id
     */
    @ExcelProperty("活动id")
    private Long activeId;
    @ExcelProperty("活动名称")
    private String activeName;
    /**
     * 打卡点位id
     */
    @ExcelProperty("打卡点id")
    private String pointId;
    @ExcelProperty("打卡点")
    private String pointName;

    /**
     * 用户id
     */
    @ExcelProperty("用户id")
    private Long userId;
    @ExcelProperty("手机号")
    private String mobile;
    @ExcelProperty("打卡时间")
    private String txtCreateTime;

    public String getTxtCreateTime() {
        return DateTimeUtil.getLocalDateTimeToStr(super.getCreateTime(),null);
    }


    public Long getActiveId() {
        return activeId;
    }

    public void setActiveId(Long activeId) {
        this.activeId = activeId;
    }

    public String getActiveName() {
        return activeName;
    }

    public void setActiveName(String activeName) {
        this.activeName = activeName;
    }

    public String getPointId() {
        return pointId;
    }

    public void setPointId(String pointId) {
        this.pointId = pointId;
    }

    public String getPointName() {
        return pointName;
    }

    public void setPointName(String pointName) {
        this.pointName = pointName;
    }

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
}
