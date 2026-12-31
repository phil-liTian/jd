package com.jd.paas.custom.service.core.client.mall.dto;

/**
 * 商场信息（同步链路精简版）
 *
 * <p>对齐 mp-core {@code MallDTO} 的字段名与类型，仅保留 groupId 解析所需字段。
 * 全局 Jackson 已禁用 {@code FAIL_ON_UNKNOWN_PROPERTIES}，服务端返回的其余字段自动忽略，无需全量声明。
 */
public class MallDTO {

    /**
     * 集团ID
     */
    private Long groupID;

    public Long getGroupID() {
        return groupID;
    }

    public void setGroupID(Long groupID) {
        this.groupID = groupID;
    }
}
