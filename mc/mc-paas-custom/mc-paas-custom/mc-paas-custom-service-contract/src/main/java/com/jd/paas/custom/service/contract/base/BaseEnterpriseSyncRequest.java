package com.jd.paas.custom.service.contract.base;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * @Author Liu-Peng
 * @Date 2026/8/13
 * @Desc 企业员工管理同步接口请求基类：集团层直传 groupId，项目层传 mallId 反查
 */
@ApiModel("企业同步请求基类")
@Data
@EqualsAndHashCode(callSuper = true)
public class BaseEnterpriseSyncRequest extends BaseMallIdRequest {

    @ApiModelProperty(value = "集团ID（集团层直传；项目层传 mallId 由系统反查）")
    private Long groupId;

    @ApiModelProperty(value = "开发者ID（用于记录实体信息变更的 UpdatorID/CreatorID；为空时回退 0）")
    private Long devId;

    @ApiModelProperty(value = "开发者名称（用于记录实体信息变更的 Updator/Creator；为空时回退「系统」）")
    private String devName;
}
