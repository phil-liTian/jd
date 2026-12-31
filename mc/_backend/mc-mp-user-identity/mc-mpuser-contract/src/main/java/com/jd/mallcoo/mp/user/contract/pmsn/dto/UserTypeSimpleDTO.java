package com.jd.mallcoo.mp.user.contract.pmsn.dto;


import lombok.Data;

/**
 * 用户类型返回
 */
@Data
public class UserTypeSimpleDTO {
    /**
     * 用户类型值
     */
    private int code;
    /**
     * 用户类型描述
     */
    private String desc;

    public UserTypeSimpleDTO(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }
}
