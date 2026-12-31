package com.jd.mallcoo.crm.contract.response.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author zzc
 */
@ApiModel(value = "卡样")
public class MemberCardConfigDTO {
    /**
     * 主键
     */
    @ApiModelProperty(value = "主键")
    public long id;
    /**
     *
     */
    @ApiModelProperty(value = "主键")
    public String title;

    /**
     * 会员卡等级 [0~10 数字越大等级越高]
     */
    @ApiModelProperty(value = "会员卡等级 [0~10 数字越大等级越高]")
    public int cardLevel;

    /**
     * 是否默认等级
     */
    @ApiModelProperty(value = "是否默认等级")
    public boolean isDefault;

    /**
     * 卡关联代码
     */
    @ApiModelProperty(value = "卡关联代码")
    public String code;
}
