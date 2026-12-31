package com.jd.mallcoo.mp.user.contract.auth;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import javax.validation.constraints.Min;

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
    @Min(1)
    private long mallId ;

    /**
     * 商户ID
     */
    @JsonProperty("ShopID")
    @Min(1)
    private long shopId ;

    /**
     * 窗台查询  默认为1正常
     */
    @JsonProperty("Status")
    private Integer status ;

    public GetUserListByMIdRequest(){
        super();
        status=1;
    }
}
