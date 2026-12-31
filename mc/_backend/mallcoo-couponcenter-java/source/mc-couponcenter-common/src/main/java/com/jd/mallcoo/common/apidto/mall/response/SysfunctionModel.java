package com.jd.mallcoo.common.apidto.mall.response;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.time.LocalDateTime;

/**
 * 系统功能模型
 */
@ApiModel("系统功能模型")
public class SysfunctionModel {

    @ApiModelProperty(value = "系统功能资源ID", required = false)
    private long SysfunctionResID;

    @ApiModelProperty(value = "链接", required = false)
    private String Url;

    @ApiModelProperty(value = "js事件，无Url时可以检查此字段是否有值", required = false)
    private Integer JsEvent; // Enum MJsEvent converted to int

    @ApiModelProperty(value = "选项（一个系统功能可能会有多级选项，此处为最后一级的选项）", required = false)
    private Integer TarOption; // Enum MSysfunctionList converted to int

    public SysfunctionModel() {
        // Default constructor
    }

    public long getSysfunctionResID() {
        return SysfunctionResID;
    }

    public void setSysfunctionResID(long SysfunctionResID) {
        this.SysfunctionResID = SysfunctionResID;
    }

    public String getUrl() {
        return Url;
    }

    public void setUrl(String Url) {
        this.Url = Url;
    }

    public int getJsEvent() {
        return JsEvent;
    }

    public void setJsEvent(int JsEvent) {
        this.JsEvent = JsEvent;
    }

    public int getTarOption() {
        return TarOption;
    }

    public void setTarOption(int TarOption) {
        this.TarOption = TarOption;
    }
}
