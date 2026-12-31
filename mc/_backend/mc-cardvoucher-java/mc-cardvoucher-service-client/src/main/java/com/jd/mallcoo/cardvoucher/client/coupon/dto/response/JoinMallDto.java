package com.jd.mallcoo.cardvoucher.client.coupon.dto.response;

/**
 * 适用商场
 */
public class JoinMallDto {

    private long ID;

    private String Name;

    private String Logo;

    public JoinMallDto() {
    }

    public JoinMallDto(long ID) {
        this.ID = ID;
    }

    public JoinMallDto(long ID, String name) {
        this.ID = ID;
        Name = name;
    }

    public long getID() {
        return ID;
    }

    public void setID(long ID) {
        this.ID = ID;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        Name = name;
    }

    public String getLogo() {
        return Logo;
    }

    public void setLogo(String logo) {
        Logo = logo;
    }
}
