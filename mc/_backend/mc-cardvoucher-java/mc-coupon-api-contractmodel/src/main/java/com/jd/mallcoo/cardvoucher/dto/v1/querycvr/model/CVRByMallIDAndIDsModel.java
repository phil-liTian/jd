package com.jd.mallcoo.cardvoucher.dto.v1.querycvr.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.dto.v1.querycvr.entity.CVRByMallIDAndIDs;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;
import java.util.List;

/**
 * 通过商场ID+券模板ID查询券模板接口 回参
 */
@Data
@Schema(description = "通过商场ID+券模板ID查询券模板接口回参")
public class CVRByMallIDAndIDsModel implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 券模板列表
     */
    @JsonProperty("CVRModelList")
    @Schema(description = "券模板列表")
    private List<CVRByMallIDAndIDs> cvrModelList;
}
