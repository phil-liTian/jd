package com.jd.paas.custom.mp.contract.request.enterprise;

import com.jd.paas.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

/**
 * @Author Liu-Peng
 * @Date 2026/7/28
 * @Desc 企业列表查询请求
 */
@Data
public class EnterpriseListRequest extends BasePageRequest {
    /**
     * 集团ID（集团层必传；项目层可不传，由 mallId 反查）
     */
    @ApiModelProperty(value = "集团ID")
    private Long groupId;

    /**
     * 企业名称（模糊查询）
     */
    @ApiModelProperty(value = "企业名称")
    private String enterpriseName;

    /**
     * 档案状态 1:有效 2:失效 0:不限
     */
    @ApiModelProperty(value = "档案状态 1:有效 2:失效 0:不限")
    private Integer archiveStatus;

    /**
     * 企业等级 1:注册企业会员 2:高级企业会员 0:不限
     */
    @ApiModelProperty(value = "企业等级 1:注册企业会员 2:高级企业会员 0:不限")
    private Integer enterpriseLevel;
}
