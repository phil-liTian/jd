package com.jd.mallcoo.open.api.web.model.user.param;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.NoArgsConstructor;
import lombok.AllArgsConstructor;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;

/**
 * 上传付费会员权益发放记录参数(通过手机号或会员卡号)
 *
 * @author converted from C#
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
@ApiModel("上传付费会员权益发放记录参数")
public class UploadRightByMobileOrCardNoParam {

    @NotBlank(message = "交易ID不能为空")
    @ApiModelProperty(value = "交易ID", required = true)
    @JsonProperty("TransID")
    private String transID;

    @ApiModelProperty("手机号")
    @JsonProperty("Mobile")
    private String mobile;

    @ApiModelProperty("会员卡号")
    @JsonProperty("MallCardNo")
    private String mallCardNo;

    @NotNull(message = "权益ID不能为空")
    @ApiModelProperty(value = "权益ID", required = true)
    @JsonProperty("PrivilegeID")
    private Integer privilegeID;

    @NotNull(message = "发放时间不能为空")
    @ApiModelProperty(value = "发放时间", required = true)
    @JsonProperty("GrantTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime grantTime;

    @ApiModelProperty("发放渠道")
    @JsonProperty("GrantChannel")
    private Integer grantChannel;

    @ApiModelProperty("发放类型")
    @JsonProperty("GrantType")
    private Integer grantType;

    @ApiModelProperty("发放内容")
    @JsonProperty("GrantContent")
    private String grantContent;

    @ApiModelProperty("成本")
    @JsonProperty("Cost")
    private Double cost;
}
