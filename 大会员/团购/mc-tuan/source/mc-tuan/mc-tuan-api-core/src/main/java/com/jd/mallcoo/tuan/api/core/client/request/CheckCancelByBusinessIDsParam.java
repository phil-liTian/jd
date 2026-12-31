package com.jd.mallcoo.tuan.api.core.client.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.AllArgsConstructor;
import lombok.Data;

import java.util.List;

/**
 * 券领取撤销检查【多BusinessID】 入参
 */
@Data
public class CheckCancelByBusinessIDsParam {
    /**
     * 商场ID【必填】
     */
    @JsonProperty("MallID")
    private long mallId;

    /**
     * 用户ID【选填（填则查询此用户下的，不填则不分用户）】
     */
    @JsonProperty("UID")
    private long uid;

    /**
     * 事务ID【必填】
     */
    @JsonProperty("BussinessIDs")
    private List<String> bussinessIds;

    public CheckCancelByBusinessIDsParam(long mallId, List<String> bussinessIds) {
        this.mallId = mallId;
        this.bussinessIds = bussinessIds;
    }
}
