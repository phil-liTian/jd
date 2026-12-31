package com.jd.mallcoo.custom.pojo.mongo.custom.cddyc;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.CouponInfoModel;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 成都 天府 大悦城 新人礼 配置表
 */
@Document(value = "DYCGiftPackage")
public class DYCGiftPackage extends BaseMallIdEntity {

    /**
     * 编码
     */
    @Field(value = "RuleNo")
    private String ruleNo;

    public String getRuleNo() {
        return ruleNo;
    }

    public void setRuleNo(String ruleNo) {
        this.ruleNo = ruleNo;
    }

    /*是否有开启新人礼包*/
    @Field(value = "HasOpenPackage")
    private boolean hasOpenPackage;

    /**
     * 有效期
     */
    @Field(value = "StartTime")
    private LocalDateTime startTime;
    /**
     * 有效期
     */
    @Field(value = "EndTime")
    private  LocalDateTime endTime;


    /*资料信息*/
    @Field(value = "Info")
    private String info;

    /**
     * 券配置
     */
    @Field(value = "CouponInfoList")
    private List<CouponInfoModel> couponInfoList;

    /**
     * 日志
     */
    @Field(value = "Logs")
    private List<OperateLog> logs;

    public List<OperateLog> getLogs() {
        return logs;
    }

    public void setLogs(List<OperateLog> logs) {
        this.logs = logs;
    }

    public boolean isHasOpenPackage() {
        return hasOpenPackage;
    }

    public void setHasOpenPackage(boolean hasOpenPackage) {
        this.hasOpenPackage = hasOpenPackage;
    }

    public LocalDateTime getStartTime() {
        return startTime;
    }

    public void setStartTime(LocalDateTime startTime) {
        this.startTime = startTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }

    public String getInfo() {
        return info;
    }

    public void setInfo(String info) {
        this.info = info;
    }

    public List<CouponInfoModel> getCouponInfoList() {
        return couponInfoList;
    }

    public void setCouponInfoList(List<CouponInfoModel> couponInfoList) {
        this.couponInfoList = couponInfoList;
    }
}
