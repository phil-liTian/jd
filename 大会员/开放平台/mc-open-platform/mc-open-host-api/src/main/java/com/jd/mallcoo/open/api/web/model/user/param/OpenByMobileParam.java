package com.jd.mallcoo.open.api.web.model.user.param;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.NoArgsConstructor;
import lombok.AllArgsConstructor;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotBlank;

/**
 * 通过手机号开通会员卡参数
 *
 * @author converted from C#
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
@ApiModel("通过手机号开通会员卡参数")
public class OpenByMobileParam {

    @NotBlank(message = "手机号不能为空")
    @ApiModelProperty(value = "手机号", required = true)
    @JsonProperty("Mobile")
    private String mobile;

    @ApiModelProperty("微信OpenID")
    @JsonProperty("WxOpenID")
    private String wxOpenID;

    @ApiModelProperty("用户信息(JSON格式)")
    @JsonProperty("UserInfo")
    private String userInfo;

    @ApiModelProperty("数据来源")
    @JsonProperty("DataSource")
    private Integer dataSource;
}
