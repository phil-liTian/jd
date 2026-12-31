package com.jd.mallcoo.custom.core.client.liteapp.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-01-10
 */
public class GenerateSchemeDto
{

    /**
     * 微信短码链接
     */

    private String schemaUrl;
    /**
     * 短信短码链接
     */

    private String liteAppUrl;

    @JsonProperty("schemaUrl")
    public String getSchemaUrl() {
        return schemaUrl;
    }
    @JsonProperty("SchemaUrl")
    public void setSchemaUrl(String schemaUrl) {
        this.schemaUrl = schemaUrl;
    }
    @JsonProperty("liteAppUrl")
    public String getLiteAppUrl() {
        return liteAppUrl;
    }
    @JsonProperty("LiteAppUrl")
    public void setLiteAppUrl(String liteAppUrl) {
        this.liteAppUrl = liteAppUrl;
    }
}
