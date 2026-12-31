package com.jd.mallcoo.custom.mp.contract.dto.wushang;

import cn.hutool.core.util.StrUtil;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.ICustomValidate;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;

import java.time.LocalDateTime;
import java.util.List;

public class SaveActivityCodeRequest extends IdRequest {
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

    public Double getWorth() {
        return this.worth;
    }

    public void setWorth(Double worth) {
        this.worth = worth;
    }

    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime begin;
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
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

    public List<CouponConfig> getCouponConfig() {
        return couponConfig;
    }

    public void setCouponConfig(List<CouponConfig> couponConfig) {
        this.couponConfig = couponConfig;
    }

    @Override
    public String validate() {
        if (type == null) {
            return "类型选择错误";
        }
        if (StrUtil.isEmpty(crmactcode)) {
            return "CRM活动编码不能为空";
        }
        if (StrUtil.isEmpty(crmactname)) {
            return "CRM活动名称不能为空";
        }
        switch (type) {
            case 1:
            case 2:
                if (mpActivityId == null || mpActivityId == 0) {
                    return (type == 1 ? "团购" : "积分换礼") + "ID错误";
                }
                if (StrUtil.isEmpty(mpActivityName)) {
                    return (type == 1 ? "团购" : "积分换礼") + "名称错误";
                }
                var msg = "";
                if (couponConfig != null) {
                    for (var item : couponConfig) {
                        msg = item.validate();
                        if (!StrUtil.isEmpty(msg)) {
                            return msg;
                        }
                    }
                }
                break;
            case 3:
                if (begin == null || end == null) {
                    return "活动时间错误";
                }
                break;
            default:
                return "类型选择错误";
        }
        return super.validate();
    }

    public static class CouponConfig implements ICustomValidate {
        private Long couponId;
        private String ruleNo;
        private String ruleName;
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

        @Override
        public String validate() {
            if (StrUtil.isEmpty(ruleNo)) {
                return "券规则编号不能为空";
            }
            if (price == null || price < 0) {
                return "券成本错误";
            }
            return null;
        }

    }
}
