package com.jd.mallcoo.mp.user.contract.auth;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.user.contract.auth.dto.AuthorityPermissionDTO;
import lombok.Data;
import javax.validation.constraints.NotEmpty;
import java.util.List;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/25 16:20
 */
@Data
public class AuthorityRequest {

    /**
     * 传输的值
     */
    @JsonProperty("PerParamList")
    @NotEmpty
    private List<AuthorityPermissionDTO> perParamList ;
}
