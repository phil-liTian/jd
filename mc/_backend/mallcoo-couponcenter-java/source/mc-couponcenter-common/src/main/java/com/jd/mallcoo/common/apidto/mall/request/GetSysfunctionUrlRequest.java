package com.jd.mallcoo.common.apidto.mall.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 获取系统功能URL请求
 */
@ApiModel("获取系统功能URL请求")
public class GetSysfunctionUrlRequest {

    @ApiModelProperty(value = "商场ID", required = false)
    private long MallID;

    @ApiModelProperty(value = "系统功能资源ID", required = false)
    private long SysfunctionResID;

/*    @ApiModelProperty(value = "资源对象，用于未保存时情况下获取url", required = false)
    private SysfunctionResModel SysResObj;*/

    public GetSysfunctionUrlRequest() {
        // 默认构造函数
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long MallID) {
        this.MallID = MallID;
    }

    public long getSysfunctionResID() {
        return SysfunctionResID;
    }

    public void setSysfunctionResID(long SysfunctionResID) {
        this.SysfunctionResID = SysfunctionResID;
    }

    /*public SysfunctionResModel getSysResObj() {
        return SysResObj;
    }

    public void setSysResObj(SysfunctionResModel SysResObj) {
        this.SysResObj = SysResObj;
    }*/
}
