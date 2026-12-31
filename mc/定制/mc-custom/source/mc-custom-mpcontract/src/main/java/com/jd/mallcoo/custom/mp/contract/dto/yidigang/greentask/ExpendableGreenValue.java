package com.jd.mallcoo.custom.mp.contract.dto.yidigang.greentask;

public class ExpendableGreenValue implements IGreenDetail{
    
    private Integer greenValue;

    public Integer getGreenValue() {
        return greenValue;
    }

    public void setGreenValue(Integer greenValue) {
        this.greenValue = greenValue;
    }

    @Override
    public String Description() {
        return null;
    }

    /**
     * 兑换积分消耗
     */
    public static class BounsExpendableGreenValue extends ExpendableGreenValue {

        private Long bouns;

        private String refid;

        public String getRefid() {
            return refid;
        }

        public void setRefid(String refid) {
            this.refid = refid;
        }

        public Long getBouns() {
            return bouns;
        }

        public void setBouns(Long bouns) {
            this.bouns = bouns;
        }

        @Override
        public String Description() {
            return String.format("兑换%d积分", bouns);
        }
    }

    /**
     * 积分换礼兑换消耗绿意值
     */
    public static class GiftExpendableGreenValue extends ExpendableGreenValue{
        @Override
        public String Description() {
            if(type!=null){
                if (type==-1) {
                    return String.format("退积分换礼礼品%s【%d】%d份,订单号：%s", name, giftId, count, orderNo);
                } else if (type==1){
                    return String.format("兑换积分换礼礼品%s【%d】%d份,订单号：%s", name, giftId, count, orderNo);
                }
            }
            return "";
        }
        private Integer type;

        private String name;
        
        private String orderNo;
        
        private Long giftId;
        
        private Integer count;
        
        private Long businessID;

        public Integer getType() {
            return type;
        }

        public void setType(Integer type) {
            this.type = type;
        }

        public Long getBusinessID() {
            return businessID;
        }

        public void setBusinessID(Long businessID) {
            this.businessID = businessID;
        }

        public String getName() {
            return name;
        }

        public void setName(String name) {
            this.name = name;
        }

        public String getOrderNo() {
            return orderNo;
        }

        public void setOrderNo(String orderNo) {
            this.orderNo = orderNo;
        }

        public Long getGiftId() {
            return giftId;
        }

        public void setGiftId(Long giftId) {
            this.giftId = giftId;
        }

        public Integer getCount() {
            return count;
        }

        public void setCount(Integer count) {
            this.count = count;
        }
    }

    public static class ReturnExpendableGreenValue extends ExpendableGreenValue{
        @Override
        public String Description() {
            return msg;
        }

        private String msg;

        public String getMsg() {
            return msg;
        }

        public void setMsg(String msg) {
            this.msg = msg;
        }
    }
}
