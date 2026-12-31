package com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;

/**
 * 导出券码绑定用户参数
 */
@Data
@Schema(description = "导出券码绑定用户参数")
public class BindUserByVCodeParam implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 券码【必填】
     */
    @Schema(description = "券码【必填】")
    private String vCode;

    /**
     * 用户ID【必填】
     */
    @Schema(description = "用户ID【必填】")
    private Long userID;

    /**
     * 组织节点ID【必填】：需匹配券模板的可发放方
     */
    @Schema(description = "组织节点ID【必填】：需匹配券模板的可发放方")
    private Long nodeID;
}
