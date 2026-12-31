package com.jd.mallcoo.autoupdate.domain;

/**
 * 升级任务shell参数
 * @author liangjuntang
 */
public class AutoUpdateTaskShellParam {
    private String projectCode;
    private String imageFullname;
    private String portParam;
    private String hostParam;
    /**
     * 自动升级脚本文件
     */
    private String autoUpdateShell;
    
    public String getProjectCode() {
        return projectCode;
    }

    public void setProjectCode(String projectCode) {
        this.projectCode = projectCode;
    }

    public String getImageFullname() {
        return imageFullname;
    }

    public void setImageFullname(String imageFullname) {
        this.imageFullname = imageFullname;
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

    public String getAutoUpdateShell() {
        return autoUpdateShell;
    }

    public void setAutoUpdateShell(String autoUpdateShell) {
        this.autoUpdateShell = autoUpdateShell;
    }
}
