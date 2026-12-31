package com.jd.mallcoo.tuan.mp.core.client.response;

import io.swagger.v3.oas.annotations.media.Schema;

@Schema(description = "获取商场授权模型")
public class BusinessConfigGetMallAuthorizeModel {

    @Schema(description = "应用ID")
    private String agentId;

    @Schema(description = "企业ID")
    private String corpId;

    @Schema(description = "应用Secret")
    private String secret;

    public String getAgentId() {
        return agentId;
    }

    public void setAgentId(String agentId) {
        this.agentId = agentId;
    }

    public String getCorpId() {
        return corpId;
    }

    public void setCorpId(String corpId) {
        this.corpId = corpId;
    }

    public String getSecret() {
        return secret;
    }

    public void setSecret(String secret) {
        this.secret = secret;
    }
}
