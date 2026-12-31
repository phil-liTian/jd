package com.jd.mallcoo.custom.mp.contract.dto.wushang;

import java.time.LocalDateTime;
import java.util.List;

public class CouponIssueVTDTO {
    private String event;
    private String issueSubType;
    private List<IssueLine> lines;
    private String memberId;
    private String occuredAt;
    private LocalDateTime occuredTime;
    private String orgCode;
    private String ownerActivity;
    private String summary;
    private String terminal;
    protected String transId;

    public String getEvent() {
        return event;
    }

    public void setEvent(String event) {
        this.event = event;
    }

    public String getIssueSubType() {
        return issueSubType;
    }

    public void setIssueSubType(String issueSubType) {
        this.issueSubType = issueSubType;
    }

    public List<IssueLine> getLines() {
        return lines;
    }

    public void setLines(List<IssueLine> lines) {
        this.lines = lines;
    }

    public String getMemberId() {
        return memberId;
    }

    public void setMemberId(String memberId) {
        this.memberId = memberId;
    }

    public String getOccuredAt() {
        return occuredAt;
    }

    public void setOccuredAt(String occuredAt) {
        this.occuredAt = occuredAt;
    }

    public LocalDateTime getOccuredTime() {
        return occuredTime;
    }

    public void setOccuredTime(LocalDateTime occuredTime) {
        this.occuredTime = occuredTime;
    }

    public String getOrgCode() {
        return orgCode;
    }

    public void setOrgCode(String orgCode) {
        this.orgCode = orgCode;
    }

    public String getOwnerActivity() {
        return ownerActivity;
    }

    public void setOwnerActivity(String ownerActivity) {
        this.ownerActivity = ownerActivity;
    }

    public String getSummary() {
        return summary;
    }

    public void setSummary(String summary) {
        this.summary = summary;
    }

    public String getTerminal() {
        return terminal;
    }

    public void setTerminal(String terminal) {
        this.terminal = terminal;
    }

    public String getTransId() {
        return transId;
    }

    public void setTransId(String transId) {
        this.transId = transId;
    }

    public  static  class  IssueLine{
        private Long amount;
        private String categoryCode;
        private String code;
        private Integer count;
        private String sendShopCode;

        public Long getAmount() {
            return amount;
        }

        public void setAmount(Long amount) {
            this.amount = amount;
        }

        public String getCategoryCode() {
            return categoryCode;
        }

        public void setCategoryCode(String categoryCode) {
            this.categoryCode = categoryCode;
        }

        public String getCode() {
            return code;
        }

        public void setCode(String code) {
            this.code = code;
        }

        public Integer getCount() {
            return count;
        }

        public void setCount(Integer count) {
            this.count = count;
        }

        public String getSendShopCode() {
            return sendShopCode;
        }

        public void setSendShopCode(String sendShopCode) {
            this.sendShopCode = sendShopCode;
        }
    }
}
