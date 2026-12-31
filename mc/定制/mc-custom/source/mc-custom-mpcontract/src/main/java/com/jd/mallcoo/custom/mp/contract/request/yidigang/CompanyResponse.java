package com.jd.mallcoo.custom.mp.contract.request.yidigang;

public class CompanyResponse {
    private String companyName;
    private Long id;
    private Integer buildid;
    private String buildName;

    public void setBuildName(String buildName) {
        this.buildName = buildName;
    }

    public String getBuildName() {
        return buildName;
    }

    public Integer getBuildid() {
        return buildid;
    }


    public void setBuildid(Integer buildid) {
        this.buildid = buildid;
    }

    public String getCompanyName() {
        return companyName;
    }

    public void setCompanyName(String companyName) {
        this.companyName = companyName;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }
}
