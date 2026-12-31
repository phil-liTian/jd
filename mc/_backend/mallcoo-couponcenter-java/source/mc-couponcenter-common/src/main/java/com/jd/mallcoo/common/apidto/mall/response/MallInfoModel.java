package com.jd.mallcoo.common.apidto.mall.response;

/**
 * @author gelian
 * @date 2025/2/17
 */
public class MallInfoModel {
    private long MallID;

    private String MallName;

    private String MallLogo;

    private LocModel Location;

    public long getMallID() {
        return this.MallID;
    }

    public void setMallID(long mallID) {
        this.MallID = mallID;
    }

    public String getMallName() {
        return this.MallName;
    }

    public void setMallName(String mallName) {
        this.MallName = mallName;
    }

    public String getMallLogo() {
        return this.MallLogo;
    }

    public void setMallLogo(String mallLogo) {
        this.MallLogo = mallLogo;
    }

    public LocModel getLocation() {
        return Location;
    }

    public void setLocation(LocModel location) {
        Location = location;
    }
}
