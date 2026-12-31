package com.jd.mallcoo.cardvoucher.coupon.model;

import io.swagger.v3.oas.annotations.media.Schema;
import io.swagger.v3.oas.annotations.tags.Tag;

/**
 * 券 使用按钮配置
 */
@Tag(name="券 使用按钮配置")
public class UseButtonDto {

    @Schema(description = "券使用按钮动作类型", required = false)
    private int UseButtonType;

    @Schema(description= "券使用按钮url地址", required = false)
    private String UseButtonUrl;

    @Schema(description= "券使用按钮名字", required = false)
    private String UseButtonName;

    public int getUseButtonType() {
        return UseButtonType;
    }

    public void setUseButtonType(int useButtonType) {
        UseButtonType = useButtonType;
    }

    public String getUseButtonUrl() {
        return UseButtonUrl;
    }

    public void setUseButtonUrl(String useButtonUrl) {
        UseButtonUrl = useButtonUrl;
    }

    public String getUseButtonName() {
        return UseButtonName;
    }

    public void setUseButtonName(String useButtonName) {
        UseButtonName = useButtonName;
    }
}
