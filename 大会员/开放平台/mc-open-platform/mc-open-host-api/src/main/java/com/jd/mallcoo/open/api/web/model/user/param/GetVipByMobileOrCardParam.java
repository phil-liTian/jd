package com.jd.mallcoo.open.api.web.model.user.param;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.NoArgsConstructor;
import lombok.AllArgsConstructor;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotBlank;

/**
 * 根据手机号或会员卡号查询付费会员参数
 *
 * @author converted from C#
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
@ApiModel("根据手机号或会员卡号查询付费会员参数")
public class GetVipByMobileOrCardParam {

    @ApiModelProperty("手机号")
    @JsonProperty("Mobile")
    private String mobile;

    @ApiModelProperty("会员卡号")
    @JsonProperty("MallCardNo")
    private String mallCardNo;
}
