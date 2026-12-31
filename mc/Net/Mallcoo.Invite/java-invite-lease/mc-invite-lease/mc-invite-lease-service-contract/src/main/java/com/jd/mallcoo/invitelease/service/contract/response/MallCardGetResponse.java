package com.jd.mallcoo.invitelease.service.contract.response;

/**
 * 商场卡信息响应
 */
public class MallCardGetResponse {
    private Integer code;
    private String message;
    private MallCardData data;

    public Integer getCode() { return code; }
    public void setCode(Integer code) { this.code = code; }
    
    public String getMessage() { return message; }
    public void setMessage(String message) { this.message = message; }
    
    public MallCardData getData() { return data; }
    public void setData(MallCardData data) { this.data = data; }

    public static class MallCardData {
        private String cardNo;
        private String mobile;

        public String getCardNo() { return cardNo; }
        public void setCardNo(String cardNo) { this.cardNo = cardNo; }
        
        public String getMobile() { return mobile; }
        public void setMobile(String mobile) { this.mobile = mobile; }
    }
}