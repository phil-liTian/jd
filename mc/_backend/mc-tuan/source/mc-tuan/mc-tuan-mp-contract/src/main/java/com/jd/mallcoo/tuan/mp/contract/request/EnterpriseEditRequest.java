package com.jd.mallcoo.tuan.mp.contract.request;

import com.fasterxml.jackson.annotation.JsonIgnore;
import com.jd.mallcoo.tuan.mp.contract.model.TuanGoodsStateSubmitModel;
import com.jd.mallcoo.tuan.mp.contract.response.EnterpriseConfigDTO;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

@Data
public class EnterpriseEditRequest {

    private String formData;

    private String tuanData;

    @JsonIgnore
    @Schema(description = "企微配置明细")
    private EnterpriseConfigDTO config;

    @JsonIgnore
    @Schema(description = "商品状态变更列表")
    private List<TuanGoodsStateSubmitModel> aiList;

    @Schema(description = "初始化版本号")
    private int initVersion;

    @Schema(description = "商场ID")
    private Long mallId;
}
