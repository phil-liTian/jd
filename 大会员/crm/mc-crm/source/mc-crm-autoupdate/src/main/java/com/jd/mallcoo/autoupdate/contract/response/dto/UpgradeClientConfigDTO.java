package com.jd.mallcoo.autoupdate.contract.response.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liangjuntang
 */
public class UpgradeClientConfigDTO {
    /**
     * 配置文件ID
     */
    @JsonProperty("ID")
    private Integer id;

    /**
     * 站点服务客户表ID
     */
    @JsonProperty("UpgradeClientID")
    private String upgradeClientId;

    /**
     * 配置文件名称及路径
     */
    @JsonProperty("FileUrlAndName")
    private String fileUrlAndName;

    /**
     * 配置文件内容
     */
    @JsonProperty("FileContent")
    private String fileContent;

    /**
     * 备注
     */
    @JsonProperty("Remark")
    private String remark;

    public Integer getId() {
        return id;
    }

    public void setId(Integer id) {
        this.id = id;
    }

    public String getUpgradeClientId() {
        return upgradeClientId;
    }

    public void setUpgradeClientId(String upgradeClientId) {
        this.upgradeClientId = upgradeClientId;
    }

    public String getFileUrlAndName() {
        return fileUrlAndName;
    }

    public void setFileUrlAndName(String fileUrlAndName) {
        this.fileUrlAndName = fileUrlAndName;
    }

    public String getFileContent() {
        return fileContent;
    }

    public void setFileContent(String fileContent) {
        this.fileContent = fileContent;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    @Override
    public String toString() {
        return "UpgradeClientConfigDTO{" +
                "id=" + id +
                ", upgradeClientId='" + upgradeClientId + '\'' +
                ", fileUrlAndName='" + fileUrlAndName + '\'' +
                ", fileContent='" + fileContent + '\'' +
                ", remark='" + remark + '\'' +
                '}';
    }
}
