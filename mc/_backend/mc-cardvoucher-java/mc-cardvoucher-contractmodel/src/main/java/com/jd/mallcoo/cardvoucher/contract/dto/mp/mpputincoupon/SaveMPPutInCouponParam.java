package com.jd.mallcoo.cardvoucher.contract.dto.mp.mpputincoupon;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;
import java.util.ArrayList;
import java.util.List;

/**
 * 保存后台发券模板信息接口参数
 */
@Data
@Schema(description = "保存后台发券模板信息接口参数")
public class SaveMPPutInCouponParam implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 后台发券模板ID
     */
    @JsonProperty("MPPICRID")
    @Schema(description = "后台发券模板ID")
    private Long mppicrid;

    /**
     * 标题
     */
    @JsonProperty("Title")
    @Schema(description = "标题")
    private String title;

    /**
     * 备注
     */
    @JsonProperty("Desc")
    @Schema(description = "备注")
    private String desc;

    /**
     * 发放方节点类型（OrgNodeType：1集团 2项目组 3项目 4项目子节点）
     */
    @JsonProperty("SendNodeType")
    @Schema(description = "发放方节点类型")
    private Integer sendNodeType;

    /**
     * 发放方节点ID
     */
    @JsonProperty("SendNodeId")
    @Schema(description = "发放方节点ID")
    private Long sendNodeId;

    /**
     * 发放方节点名
     */
    @JsonProperty("SendNodeName")
    @Schema(description = "发放方节点名")
    private String sendNodeName;

    /**
     * 投放信息集合
     */
    @JsonProperty("PutInInfoList")
    @Schema(description = "投放信息集合")
    private List<SaveMPPutInCouponParam_PutInInfo> putInInfoList = new ArrayList<>();

    /**
     * 投放对象
     */
    @JsonProperty("InfoList")
    @Schema(description = "投放对象")
    private List<SaveMPPutInfoParam_PutInfo> infoList = new ArrayList<>();
}
