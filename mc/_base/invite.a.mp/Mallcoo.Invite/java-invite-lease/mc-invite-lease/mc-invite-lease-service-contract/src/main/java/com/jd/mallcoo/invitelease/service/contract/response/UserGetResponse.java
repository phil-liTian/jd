package com.jd.mallcoo.invitelease.service.contract.response;

/**
 * 用户信息响应
 */
public class UserGetResponse {
    private Integer code;
    private String message;
    private UserData data;

    public Integer getCode() { return code; }
    public void setCode(Integer code) { this.code = code; }
    
    public String getMessage() { return message; }
    public void setMessage(String message) { this.message = message; }
    
    public UserData getData() { return data; }
    public void setData(UserData data) { this.data = data; }

    public static class UserData {
        private String userName;
        private String mobile;

        public String getUserName() { return userName; }
        public void setUserName(String userName) { this.userName = userName; }
        
        public String getMobile() { return mobile; }
        public void setMobile(String mobile) { this.mobile = mobile; }
    }
}