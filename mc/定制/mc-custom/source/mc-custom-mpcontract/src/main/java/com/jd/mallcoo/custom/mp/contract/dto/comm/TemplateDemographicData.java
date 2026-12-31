package com.jd.mallcoo.custom.mp.contract.dto.comm;

public class TemplateDemographicData {
    private Long id;
    private Long count;
    private String day;
    private String configName;
    private String configNo;
    private Long configId;
    private Long mallid;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getCount() {
        return count;
    }

    public void setCount(Long count) {
        this.count = count;
    }

    public String getDay() {
        return day;
    }

    public void setDay(String day) {
        this.day = day;
    }

    public String getConfigName() {
        return configName;
    }

    public void setConfigName(String configName) {
        this.configName = configName;
    }

    public String getConfigNo() {
        return configNo;
    }

    public void setConfigNo(String configNo) {
        this.configNo = configNo;
    }

    public Long getConfigId() {
        return configId;
    }

    public void setConfigId(Long configId) {
        this.configId = configId;
    }

    public Long getMallid() {
        return mallid;
    }

    public void setMallid(Long mallid) {
        this.mallid = mallid;
    }
}
