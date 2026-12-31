package com.jd.mallcoo.custom.contract.dto.shopexcitation;

public class  GetWeCharCodeResponse{
    public GetWeCharCodeResponse(String token) {
        this.token = token;
    }

    private String token;

    public String getToken() {
        return token;
    }

    public void setToken(String token) {
        this.token = token;
    }
}