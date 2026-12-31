package com.jd.mallcoo.autoupdate.domain;

/**
 * 应用系统参数
 * @author liangjuntang
 */
public class ApplicationParam {
    /**
     * 应用系统id（站点或服务的id）
     */
    private String applicationId;

    /**
     * 客户私有云编号
     */
    private String clientId;

    /**
     * 发布系统项目Code
     */
    private String projectCode;

    /**
     * 站点所在主机的监听端口映射参数
     */
    private String portParam;

    /**
     * 容器host参数
     */
    private String hostParam;

    public String getApplicationId() {
        return applicationId;
    }

    public void setApplicationId(String applicationId) {
        this.applicationId = applicationId;
    }

    public String getProjectCode() {
        return projectCode;
    }

    public void setProjectCode(String projectCode) {
        this.projectCode = projectCode;
    }

    public String getPortParam() {
        return portParam;
    }

    public void setPortParam(String portParam) {
        this.portParam = portParam;
    }

    public String getHostParam() {
        return hostParam;
    }

    public void setHostParam(String hostParam) {
        this.hostParam = hostParam;
    }

    public String getClientId() {
        return clientId;
    }

    public void setClientId(String clientId) {
        this.clientId = clientId;
    }
}
