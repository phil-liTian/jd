package com.jd.mallcoo.custom.pojo.mongo.custom.wushang;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

@Document(collection = "WSActivityCode")
public class WSActivityCode extends BaseMallIdEntity {
    /**
     * 1:团购
     * 2：积分换礼
     * 3：车场
     */
    @Field("Type")
    private Integer type;

    @Field("Crmbranchcode")
    private String crmbranchcode;
    @Field("Crmbranchname")
    private String crmbranchname;
    @Field("Crmactcode")
    private String crmactcode;
    @Field("Crmactname")
    private String crmactname;
    @Field("Crmstartdate")
    private String crmstartdate;
    @Field("Crmenddate")
    private String crmenddate;
    @Field("Crmstarttime")
    private String crmstarttime;
    @Field("Crmendtime")
    private String crmendtime;
    @Field("Crmstatus")
    private String crmstatus;
    @Field("CrmpointStart")
    private String crmpointStart;
    @Field("CrmpointLevel")
    private String crmpointLevel;
    @Field("Crmrate")
    private String crmrate;
    @Field("CrmexchangeUpPoint")
    private String crmexchangeUpPoint;
    @Field("Crmactarea")
    private String crmactarea;
    @Field("Crmacttype")
    private String crmacttype;

    @Field("Begin")
    private LocalDateTime begin;
    @Field("End")
    private LocalDateTime end;

    @Field("MpActivityId")
    private Long mpActivityId;
    @Field("MpActivityName")
    private String mpActivityName;
    /**
     * 价值(车场表示每积分的价值)
     */
    @Field("Worth")
    private Double worth;
    /**
     * 0：冻结
     * 1：解冻
     */
    @Field("Status")
    private Integer status;

    @Field("CouponConfig")
    private List<CouponConfig>  couponConfig;


    public List<CouponConfig> getCouponConfig() {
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

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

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


    public static class CouponConfig{

        @Field("CouponId")
        private Long couponId;
        @Field("RuleNo")
        private String ruleNo;
        @Field("RuleName")
        private String ruleName;
        @Field("Price")
        private Double price;

        public Long getCouponId() {
            return couponId;
        }

        public void setCouponId(Long couponId) {
            this.couponId = couponId;
        }

        public String getRuleNo() {
            return ruleNo;
        }
        public void setRuleNo(String ruleNo) {
            this.ruleNo = ruleNo;
        }
        public String getRuleName() {
            return ruleName;
        }
        public void setRuleName(String ruleName) {
            this.ruleName = ruleName;
        }
        public Double getPrice() {
            return price;
        }
        public void setPrice(Double price) {
            this.price = price;
        }

        
    }


}
