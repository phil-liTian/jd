package com.jd.paas.custom.mp.contract.request.student;

import com.jd.paas.custom.mp.contract.response.dto.student.VerifyPageSettingDto;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

/**
 * @Author penghaiqing3
 * @Date 2025/2/27 14:22
 * @Desc 学生认证页面保存
 */
@ApiModel(value = "学生认证页面保存")
@Data
public class VerifyConfigSaveRequest extends VerifyPageSettingDto {
    /**
     * 保存类型 1:主页面配置 2:分享配置 3:高级配置(不同类型只保存对应的数据)
     */
    @ApiModelProperty(value = "保存类型 1:主页面配置 2:分享配置 3:高级配置(不同类型只保存对应的数据)")
    private int saveType;
}
