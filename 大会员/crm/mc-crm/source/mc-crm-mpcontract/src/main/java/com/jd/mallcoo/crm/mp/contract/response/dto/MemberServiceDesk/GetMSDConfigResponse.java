package com.jd.mallcoo.crm.mp.contract.response.dto.MemberServiceDesk;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.LinkedHashMap;
import java.util.List;

/**
 * 获取会员客服台配置DTO
 * @author wangchongfei
 * @date 2024/04/24 11:45
 */
@ApiModel(value = "获取会员客服台配置DTO")
public class GetMSDConfigResponse {
    /**
     * 会员客服台配置
     */
    @ApiModelProperty("会员客服台配置")
    private MemberServiceDeskConfigDto config;

    @ApiModelProperty("所有用户资料")
    private LinkedHashMap<String, String> allFieldsList;

    @ApiModelProperty("所有脱敏用户资料")
    private LinkedHashMap<String, String> allSensitiveFieldsList;

    public MemberServiceDeskConfigDto getConfig() {
        return config;
    }

    public void setConfig(MemberServiceDeskConfigDto config) {
        this.config = config;
    }

    public LinkedHashMap<String, String> getAllFieldsList() {
        return allFieldsList;
    }

    public void setAllFieldsList(LinkedHashMap<String, String> allFieldsList) {
        this.allFieldsList = allFieldsList;
    }

    public LinkedHashMap<String, String> getAllSensitiveFieldsList() {
        return allSensitiveFieldsList;
    }

    public void setAllSensitiveFieldsList(LinkedHashMap<String, String> allSensitiveFieldsList) {
        this.allSensitiveFieldsList = allSensitiveFieldsList;
    }
}
