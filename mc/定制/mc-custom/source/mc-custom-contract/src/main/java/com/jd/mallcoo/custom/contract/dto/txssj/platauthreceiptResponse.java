package com.jd.mallcoo.custom.contract.dto.txssj;

public class platauthreceiptResponse {

    private String code;
    private String message;

    private platauthreceiptData data;

    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }

    public String getMessage() {
        return message;
    }

    public void setMessage(String message) {
        this.message = message;
    }

    public platauthreceiptData getData() {
        return data;
    }

    public void setData(platauthreceiptData data) {
        this.data = data;
    }

    public static class platauthreceiptData {

        private String url;
        private String token;

        public String getUrl() {
            return url;
        }

        public void setUrl(String url) {
            this.url = url;
        }

        public String getToken() {
            return token;
        }

        public void setToken(String token) {
            this.token = token;
        }
    }

}
