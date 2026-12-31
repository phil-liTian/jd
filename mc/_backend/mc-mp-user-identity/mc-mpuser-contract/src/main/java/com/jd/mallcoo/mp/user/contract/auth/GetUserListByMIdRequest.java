package com.jd.mallcoo.mp.user.contract.auth;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import javax.validation.constraints.Min;
import java.util.List;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/24 17:15
 */
@Data
public class GetUserListByMIdRequest extends BasePageRequest {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Min(1L)
    private Long mallId;

    /**
     * 商户ID
     */
    @JsonProperty("ShopID")
    @Min(1)
    private Long shopId;

    /**
     * 状态查询  默认为1正常
     */
    @JsonProperty("Status")
    private Integer status;

    /**
     * 用户类型
     */
    @JsonProperty("IdentityType")
    private List<Integer> identityType;

    public GetUserListByMIdRequest() {
        super();
        status = 1;
    }
}
