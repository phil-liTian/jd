package com.jd.mallcoo.mp.user.contract.auth.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/25 16:00
 */
@Data
public class GetAuthConfigRequest {

    /**
     * 密码修改天数
     */
    @JsonProperty("UpdateDays")
    private int updateDays;

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private Long mallId;

    /**
     * 集团ID
     */
    @JsonProperty("GroupID")
    private Long groupId;

    /**
     * 用户类型
     */
    @JsonProperty("AuthOrgType")
    private Integer authOrgType;
}
