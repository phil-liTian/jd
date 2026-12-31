package com.jd.mallcoo.mp.user.contract.passport;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import javax.validation.constraints.NotBlank;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/9/3 13:53
 */
@Data
public class UpdatePasswordRequest {

    @NotBlank
    @JsonProperty("pwd")
    private String pwd;

}
