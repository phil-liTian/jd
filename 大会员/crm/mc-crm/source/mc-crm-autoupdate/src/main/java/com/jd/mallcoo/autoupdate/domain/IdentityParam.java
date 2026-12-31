package com.jd.mallcoo.autoupdate.domain;

import org.springframework.boot.context.properties.ConfigurationProperties;
import org.springframework.context.annotation.Configuration;

import java.util.List;

/**
 * @author liangjuntang
 */
@Configuration
@ConfigurationProperties(prefix = "identity")
public class IdentityParam {
    /**
     * 机器ID
     */
    private String machineId;
    /**
     * 密匙key
     */
    private String key;
    /**
     * 公匙
     */
    private String publicKey;
    /**
     * 私匙
     */
    private String privateKey;

    /**
     * 自动升级脚本文件
     */
    private String autoUpdateShell;

    /**
     * 应用系统列表
     */
    private List<ApplicationParam> applications;

    public String getKey() {
        return key;
    }

    public void setKey(String key) {
        this.key = key;
    }

    public String getMachineId() {
        return machineId;
    }

    public void setMachineId(String machineId) {
        this.machineId = machineId;
    }

    public String getPublicKey() {
        return publicKey;
    }

    public void setPublicKey(String publicKey) {
        this.publicKey = publicKey;
    }

    public String getPrivateKey() {
        return privateKey;
    }

    public void setPrivateKey(String privateKey) {
        this.privateKey = privateKey;
    }

    public List<ApplicationParam> getApplications() {
        return applications;
    }

    public void setApplications(List<ApplicationParam> applications) {
        this.applications = applications;
    }

    public String getAutoUpdateShell() {
        return autoUpdateShell;
    }

    public void setAutoUpdateShell(String autoUpdateShell) {
        this.autoUpdateShell = autoUpdateShell;
    }
}
