package com.jd.mallcoo.custom.contract.dto.advertise;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @Description 项目广告投放查询实体
 * @Author qianbingshun.1
 * @Date 2026/1/4 16:00
 **/
public class AdvertiseProjectManagementQuery extends BaseMallIDRequest {

    @ApiModelProperty("小程序appId")
    private String miniProgramAppId;


    public String getMiniProgramAppId() {
        return miniProgramAppId;
    }

    public void setMiniProgramAppId(String miniProgramAppId) {
        this.miniProgramAppId = miniProgramAppId;
    }

    public String validate() {
        if (getMallID() <= 0) {
            return "项目ID大于0";
        }
        return null;
    }

}
