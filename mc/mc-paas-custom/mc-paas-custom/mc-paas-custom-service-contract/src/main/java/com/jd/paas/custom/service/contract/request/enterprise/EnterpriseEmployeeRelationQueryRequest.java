package com.jd.paas.custom.service.contract.request.enterprise;

import com.jd.paas.custom.service.contract.base.BaseEnterpriseSyncRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;
import lombok.EqualsAndHashCode;

import javax.validation.constraints.Pattern;

/**
 * @Author Liu-Peng
 * @Date 2026/9/1
 * @Desc 企业员工关系查询请求（手机号与 UserID 二选一）
 * 通过手机号直接查询；通过 UserID 查询时先查 MP 用户信息取手机号，再查集团下所有企业的员工关系。
 * UserID 查询依赖用户中心接口，必须传项目 mallId。
 */
@ApiModel("企业员工关系查询请求")
@Data
@EqualsAndHashCode(callSuper = true)
public class EnterpriseEmployeeRelationQueryRequest extends BaseEnterpriseSyncRequest {

    @ApiModelProperty(value = "员工手机号（与 userId 二选一）")
    @Pattern(regexp = "^1[3-9]\\d{9}$", message = "手机号格式非法")
    private String mobile;

    @ApiModelProperty(value = "MP 用户ID（与 mobile 二选一；查询时必须传 mallId）")
    private Long userId;
}
