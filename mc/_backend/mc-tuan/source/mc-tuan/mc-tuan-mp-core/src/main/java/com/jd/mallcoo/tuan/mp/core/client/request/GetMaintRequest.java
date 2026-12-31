package com.jd.mallcoo.tuan.mp.core.client.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 获取维保信息请求
 */
@Data
public class GetMaintRequest {

    /**
     * 产品ID
     */
    @JsonProperty("prodCode")
    private String prodCode;

    /**
     * 商场ID
     */
    @JsonProperty("mallId")
    private Long mallID;

    /**
     * 集团ID
     */
    @JsonProperty("groupId")
    private Long groupID;

    /**
     * BI项目ID
     */
    @JsonProperty("projectId")
    private Long projectID;

    public GetMaintRequest() {
    }

    public GetMaintRequest(Long mallID, String prodCode) {
        this.mallID = mallID;
        this.prodCode = prodCode;
    }

    public GetMaintRequest(String prodCode, Long mallId, Long groupId, Long projectId) {
        this.prodCode = prodCode;
        this.mallID = mallId;
        this.groupID = groupId;
        this.projectID = projectId;
    }
}
