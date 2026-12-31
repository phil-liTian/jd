package com.jd.mallcoo.custom.mp.contract.dto.wushang;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import com.jd.mallcoo.custom.mp.contract.dto.wushang.SaveActivityCodeRequest.CouponConfig;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

public class ActivityCodeListResponse extends BaseDto {
    /**
     * 1:团购
     * 2：积分换礼
     * 3：车场
     */
    private Integer type;

    public String crmbranchcode;
    public String crmbranchname;
    public String crmactcode;
    public String crmactname;
    public String crmstartdate;
    public String crmenddate;
    public String crmstarttime;
    public String crmendtime;
    public String crmstatus;
    public String crmpointStart;
    public String crmpointLevel;
    public String crmrate;
    public String crmexchangeUpPoint;
    public String crmactarea;
    public String crmacttype;
    
    private Double worth;

    private Long mpActivityId;
    private String mpActivityName;
    private List<CouponConfig> couponConfig;

    public List<CouponConfig> getCouponConfig() {
        if(this.couponConfig==null){
            return new ArrayList<>();
        }
        return this.couponConfig;
    }

    public void setCouponConfig(List<CouponConfig> couponConfig) {
        this.couponConfig = couponConfig;
    }


    public Double getWorth() {
        return this.worth;
    }

    public void setWorth(Double worth) {
        this.worth = worth;
    }



    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime begin;
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime end;


    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public String getCrmbranchcode() {
        return crmbranchcode;
    }

    public void setCrmbranchcode(String crmbranchcode) {
        this.crmbranchcode = crmbranchcode;
    }

    public String getCrmbranchname() {
        return crmbranchname;
    }

    public void setCrmbranchname(String crmbranchname) {
        this.crmbranchname = crmbranchname;
    }

    public String getCrmactcode() {
        return crmactcode;
    }

    public void setCrmactcode(String crmactcode) {
        this.crmactcode = crmactcode;
    }

    public String getCrmactname() {
        return crmactname;
    }

    public void setCrmactname(String crmactname) {
        this.crmactname = crmactname;
    }

    public String getCrmstartdate() {
        return crmstartdate;
    }

    public void setCrmstartdate(String crmstartdate) {
        this.crmstartdate = crmstartdate;
    }

    public String getCrmenddate() {
        return crmenddate;
    }

    public void setCrmenddate(String crmenddate) {
        this.crmenddate = crmenddate;
    }

    public String getCrmstarttime() {
        return crmstarttime;
    }

    public void setCrmstarttime(String crmstarttime) {
        this.crmstarttime = crmstarttime;
    }

    public String getCrmendtime() {
        return crmendtime;
    }

    public void setCrmendtime(String crmendtime) {
        this.crmendtime = crmendtime;
    }

    public String getCrmstatus() {
        return crmstatus;
    }

    public void setCrmstatus(String crmstatus) {
        this.crmstatus = crmstatus;
    }

    public String getCrmpointStart() {
        return crmpointStart;
    }

    public void setCrmpointStart(String crmpointStart) {
        this.crmpointStart = crmpointStart;
    }

    public String getCrmpointLevel() {
        return crmpointLevel;
    }

    public void setCrmpointLevel(String crmpointLevel) {
        this.crmpointLevel = crmpointLevel;
    }

    public String getCrmrate() {
        return crmrate;
    }

    public void setCrmrate(String crmrate) {
        this.crmrate = crmrate;
    }

    public String getCrmexchangeUpPoint() {
        return crmexchangeUpPoint;
    }

    public void setCrmexchangeUpPoint(String crmexchangeUpPoint) {
        this.crmexchangeUpPoint = crmexchangeUpPoint;
    }

    public String getCrmactarea() {
        return crmactarea;
    }

    public void setCrmactarea(String crmactarea) {
        this.crmactarea = crmactarea;
    }

    public String getCrmacttype() {
        return crmacttype;
    }

    public void setCrmacttype(String crmacttype) {
        this.crmacttype = crmacttype;
    }

    public Long getMpActivityId() {
        return mpActivityId;
    }

    public void setMpActivityId(Long mpActivityId) {
        this.mpActivityId = mpActivityId;
    }

    public String getMpActivityName() {
        return mpActivityName;
    }

    public void setMpActivityName(String mpActivityName) {
        this.mpActivityName = mpActivityName;
    }

    public LocalDateTime getBegin() {
        return begin;
    }

    public void setBegin(LocalDateTime begin) {
        this.begin = begin;
    }

    public LocalDateTime getEnd() {
        return end;
    }

    public void setEnd(LocalDateTime end) {
        this.end = end;
    }
}
