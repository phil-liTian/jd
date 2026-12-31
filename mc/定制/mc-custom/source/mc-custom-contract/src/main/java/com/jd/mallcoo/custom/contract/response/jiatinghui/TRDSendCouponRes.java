package com.jd.mallcoo.custom.contract.response.jiatinghui;

public class TRDSendCouponRes {

    private int page;
    private TRDCouponInfo data;

    public int getPage() {
        return page;
    }

    public void setPage(int page) {
        this.page = page;
    }

    public TRDCouponInfo getData() {
        return data;
    }

    public void setData(TRDCouponInfo data) {
        this.data = data;
    }

    public static class TRDCouponInfo {
        private int couponId;
        private String couponNo;
        private String couponName;
        private int couponTimeType;
        private long couponTimeStart;
        private long couponTimeEnd;

        public int getCouponId() {
            return couponId;
        }

        public void setCouponId(int couponId) {
            this.couponId = couponId;
        }

        public String getCouponNo() {
            return couponNo;
        }

        public void setCouponNo(String couponNo) {
            this.couponNo = couponNo;
        }

        public String getCouponName() {
            return couponName;
        }

        public void setCouponName(String couponName) {
            this.couponName = couponName;
        }

        public int getCouponTimeType() {
            return couponTimeType;
        }

        public void setCouponTimeType(int couponTimeType) {
            this.couponTimeType = couponTimeType;
        }

        public long getCouponTimeStart() {
            return couponTimeStart;
        }

        public void setCouponTimeStart(long couponTimeStart) {
            this.couponTimeStart = couponTimeStart;
        }

        public long getCouponTimeEnd() {
            return couponTimeEnd;
        }

        public void setCouponTimeEnd(long couponTimeEnd) {
            this.couponTimeEnd = couponTimeEnd;
        }
    }

}
