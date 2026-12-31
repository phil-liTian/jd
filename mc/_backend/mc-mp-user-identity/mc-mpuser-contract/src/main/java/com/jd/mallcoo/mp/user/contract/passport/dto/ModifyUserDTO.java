package com.jd.mallcoo.mp.user.contract.passport.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/9/4 15:04
 */
@Data
public class ModifyUserDTO extends PostLoginDTO{
    /**
     * realName
     */
    @JsonProperty("realName")
    private String realName;

    /**
     * avatar
     */
    @JsonProperty("avatar")
    private String avatar;

    /**
     * 商场名称
     */
    private String mallName;
}
