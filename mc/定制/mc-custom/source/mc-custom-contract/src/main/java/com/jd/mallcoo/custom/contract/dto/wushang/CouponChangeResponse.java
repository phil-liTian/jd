package com.jd.mallcoo.custom.contract.dto.wushang;

import java.util.List;

public class CouponChangeResponse {
    public Long RowsCount;
    public Long PageCount;
    public Long CurrentPage;
    public Long PageSize;
    public List<Coupon> ReturnObject;

    public static class Coupon {
        private String strCouponNo;
        private String strDateTime;
        private String strType;
        private Double decAmount;
        private String strId;
        private String strStoreId;
        private String strStoreName;
        private String strChannel;
        private String strScene;
        private String strNote;

        public String getStrCouponNo() {
            return strCouponNo;
        }

        public void setStrCouponNo(String strCouponNo) {
            this.strCouponNo = strCouponNo;
        }

        public String getStrDateTime() {
            return strDateTime;
        }

        public void setStrDateTime(String strDateTime) {
            this.strDateTime = strDateTime;
        }

        public String getStrType() {
            return strType;
        }

        public void setStrType(String strType) {
            this.strType = strType;
        }

        public Double getDecAmount() {
            return decAmount;
        }

        public void setDecAmount(Double decAmount) {
            this.decAmount = decAmount;
        }

        public String getStrId() {
            return strId;
        }

        public void setStrId(String strId) {
            this.strId = strId;
        }

        public String getStrStoreId() {
            return strStoreId;
        }

        public void setStrStoreId(String strStoreId) {
            this.strStoreId = strStoreId;
        }

        public String getStrStoreName() {
            return strStoreName;
        }

        public void setStrStoreName(String strStoreName) {
            this.strStoreName = strStoreName;
        }

        public String getStrChannel() {
            return strChannel;
        }

        public void setStrChannel(String strChannel) {
            this.strChannel = strChannel;
        }

        public String getStrScene() {
            return strScene;
        }

        public void setStrScene(String strScene) {
            this.strScene = strScene;
        }

        public String getStrNote() {
            return strNote;
        }

        public void setStrNote(String strNote) {
            this.strNote = strNote;
        }
    }
}
