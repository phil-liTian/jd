package com.jd.mallcoo.tuan.api.core.client.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import java.util.List;

@Data
public class CVRByMallIDAndIDsParam {

    /**
     * 需要查询的券模板入参集合
     */
    @JsonProperty("CVRSearchList")
    private List<CVRSearch> cVRSearchList;
}
