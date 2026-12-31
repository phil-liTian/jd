package com.jd.mallcoo.custom.mp.contract.dto.yidigang.greentask;

/**
 * 写字楼认证任务
 */
public class OfficeSpaceTask extends BaseGreenTask {

    /**
     * 其他时间段内认证赠送的绿意值
     */
    
    private Integer otherGreenValue;

    public Integer getOtherGreenValue() {
        return otherGreenValue;
    }

    public void setOtherGreenValue(Integer otherGreenValue) {
        this.otherGreenValue = otherGreenValue;
    }

    @Override
    public String validate() {
        if(otherGreenValue==null||otherGreenValue<=0){
            return "其他时间段内认证赠送绿意值不能为空";
        }
        if(getGreenValue()==null||getGreenValue()<=0){
            return "活动期间内认证赠送的绿意值不能为空";
        }
        return super.validate();
    }

    public static class OfficeSpaceReward implements IGreenDetail{
        @Override
        public String Description() {
            return String.format("认证成为%s【%d】员工",cnName,companyId);
        }

        private Long companyId ;
        
        private String cnName ;
        
        private String enName ;
        
        private String email ;
        
        private String companyName ;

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
    }
}
