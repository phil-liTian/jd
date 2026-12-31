package com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.greentask;

import com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.YDGEmployee;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 写字楼认证任务
 */
public class OfficeSpaceTask extends BaseGreenTask {

    /**
     * 其他时间段内认证赠送的绿意值
     */
    @Field("OtherGreenValue")
    private Integer otherGreenValue;

    public Integer getOtherGreenValue() {
        return otherGreenValue;
    }

    public void setOtherGreenValue(Integer otherGreenValue) {
        this.otherGreenValue = otherGreenValue;
    }
    public static class OfficeSpaceReward{
        @Field("CompanyId")
        private Long companyId ;
        @Field("CnName")
        private String cnName ;
        @Field("EnName")
        private String enName ;
        @Field("Email")
        private String email ;
        @Field("CompanyName")
        private String companyName ;
        @Field("Reason")
        private YDGEmployee.YDGRejectReason reason ;

        public Long getCompanyId() {
            return companyId;
        }

        public void setCompanyId(Long companyId) {
            this.companyId = companyId;
        }

        public String getCnName() {
            return cnName;
        }

        public void setCnName(String cnName) {
            this.cnName = cnName;
        }

        public String getEnName() {
            return enName;
        }

        public void setEnName(String enName) {
            this.enName = enName;
        }

        public String getEmail() {
            return email;
        }

        public void setEmail(String email) {
            this.email = email;
        }

        public String getCompanyName() {
            return companyName;
        }

        public void setCompanyName(String companyName) {
            this.companyName = companyName;
        }

        public YDGEmployee.YDGRejectReason getReason() {
            return reason;
        }

        public void setReason(YDGEmployee.YDGRejectReason reason) {
            this.reason = reason;
        }
    }
}
