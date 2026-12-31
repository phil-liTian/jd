package com.jd.mallcoo.tuan.api.core.client.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import java.util.List;

/**
 * 通过商场ID+券模板ID查询券模板接口 回参
 */
@Data
public class CVRByMallIDAndIDsModel {

    @JsonProperty("CVRModelList")
    private List<CVRByMallIDAndIDs> cVRModelList;
}

