package com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.bind.model;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;

/**
 * 券码绑定用户返回模型
 */
@Data
@Schema(description = "券码绑定用户返回模型")
public class BindUserByVCodeModel implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 券ID
     */
    @Schema(description = "券ID")
    private Long couponID;

    /**
     * 发券方节点ID
     */
    @Schema(description = "发券方节点ID")
    private Long sendNodeID;
}
