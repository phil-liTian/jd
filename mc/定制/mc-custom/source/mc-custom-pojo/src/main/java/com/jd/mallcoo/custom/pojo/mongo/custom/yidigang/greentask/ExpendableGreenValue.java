package com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.greentask;

import org.springframework.data.mongodb.core.mapping.Field;

public class ExpendableGreenValue {
    @Field("GreenValue")
    private Integer greenValue;

    public Integer getGreenValue() {
        return greenValue;
    }

    public void setGreenValue(Integer greenValue) {
        this.greenValue = greenValue;
    }

    /**
     * 兑换积分消耗
     */
    public static class BounsExpendableGreenValue extends ExpendableGreenValue{
        @Field("Bouns")
        private Long bouns;
        @Field("Refid")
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
    }

    /**
     * 积分换礼兑换消耗绿意值
     */
    public static class GiftExpendableGreenValue extends ExpendableGreenValue{
        @Field("Name")
        private String name;
        @Field("OrderNo")
        private String orderNo;
        @Field("GiftId")
        private Long giftId;
        @Field("Count")
        private Integer count;
        @Field("BusinessID")
        private Long businessID;
        @Field("Type")
        private Integer type;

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
        @Field("Refid")
        private String refid;
        private String msg;

        public String getRefid() {
            return refid;
        }

        public void setRefid(String refid) {
            this.refid = refid;
        }

        public String getMsg() {
            return msg;
        }

        public void setMsg(String msg) {
            this.msg = msg;
        }
    }
}
