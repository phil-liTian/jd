package com.jd.mallcoo.tuan.api.core.client.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

@Data
public class CVRSearch {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private Long mallID;

    /**
     * 券模板ID
     */
    @JsonProperty("CVRID")
    private Long cVRID;

    public CVRSearch(Long mallID, Long cVRID) {
        this.mallID = mallID;
        this.cVRID = cVRID;
    }
}