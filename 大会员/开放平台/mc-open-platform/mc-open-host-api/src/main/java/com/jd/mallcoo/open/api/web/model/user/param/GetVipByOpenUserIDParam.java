package com.jd.mallcoo.open.api.web.model.user.param;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.NoArgsConstructor;
import lombok.AllArgsConstructor;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotBlank;

/**
 * 根据OpenUserID查询付费会员参数
 *
 * @author converted from C#
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
@ApiModel("根据OpenUserID查询付费会员参数")
public class GetVipByOpenUserIDParam {

    @NotBlank(message = "OpenUserID不能为空")
    @ApiModelProperty(value = "开放平台用户ID", required = true)
    @JsonProperty("OpenUserID")
    private String openUserID;
}
