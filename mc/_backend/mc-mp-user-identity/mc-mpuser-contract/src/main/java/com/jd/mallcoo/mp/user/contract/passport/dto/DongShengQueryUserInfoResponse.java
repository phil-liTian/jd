package com.jd.mallcoo.mp.user.contract.passport.dto;

import lombok.Data;

@Data
public class DongShengQueryUserInfoResponse<T> {

    private Integer code;

    private String message;

    private T data;

}