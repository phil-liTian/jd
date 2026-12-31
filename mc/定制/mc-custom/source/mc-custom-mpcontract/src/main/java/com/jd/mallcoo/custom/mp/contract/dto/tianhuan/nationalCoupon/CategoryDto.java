package com.jd.mallcoo.custom.mp.contract.dto.tianhuan.nationalCoupon;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.common.enums.th.NationalCoupon.ActivityStatusEnum;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2025-08-05
 */
public class CategoryDto {

    @JsonProperty("Id")
    private long id;
    /**
     * 活动名称
     */
    @JsonProperty("Name")
    private String name;
    /**
     * 状态
     */
    @JsonProperty("Status")
    private int status;
    /**
     * 记录创建时间
     */
    @JsonProperty("CreateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime createTime;
    /**
     * 状态
     */
    @JsonProperty("StatusName")
    private String statusName;

    public String getStatusName() {
        if (this.status == ActivityStatusEnum.NORMAL.getCode()) {
            return "正常";
        } else if (this.status == ActivityStatusEnum.FREEZE.getCode()) {
            return "冻结";
        } else {
            return "";
        }
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }
}
