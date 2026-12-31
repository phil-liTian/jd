package com.jd.mallcoo.custom.core.client.wechar.dto;

public class PhoneResponse extends  WeCharResponseBase{
    private PhoneInfo phone_info;

    public PhoneInfo getPhone_info() {
        return phone_info;
    }

    public void setPhone_info(PhoneInfo phone_info) {
        this.phone_info = phone_info;
    }

    public class PhoneInfo {
        private  String phoneNumber;
        private  String purePhoneNumber;
        private  String countryCode;
//        private  Watermark watermark;

        public String getPhoneNumber() {
            return phoneNumber;
        }

        public void setPhoneNumber(String phoneNumber) {
            this.phoneNumber = phoneNumber;
        }

        public String getPurePhoneNumber() {
            return purePhoneNumber;
        }

        public void setPurePhoneNumber(String purePhoneNumber) {
            this.purePhoneNumber = purePhoneNumber;
        }

        public String getCountryCode() {
            return countryCode;
        }

        public void setCountryCode(String countryCode) {
            this.countryCode = countryCode;
        }

//        public Watermark getWatermark() {
//            return watermark;
//        }
//
//        public void setWatermark(Watermark watermark) {
//            this.watermark = watermark;
//        }

    }

    public  class  Watermark {
        private String appid;
        private Long timestamp;

        public String getAppid() {
            return appid;
        }

        public void setAppid(String appid) {
            this.appid = appid;
        }

        public Long getTimestamp() {
            return timestamp;
        }

        public void setTimestamp(Long timestamp) {
            this.timestamp = timestamp;
        }
    }
}
