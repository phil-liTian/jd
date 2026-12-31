package com.jd.mallcoo.cardvoucher.coupon.model;


import io.swagger.v3.oas.annotations.media.Schema;
import io.swagger.v3.oas.annotations.tags.Tag;

/**
 * 适用商场
 */
@Tag(name="适用商场")
public class JoinMallDto {

    @Schema(description = "商场ID", required = false)
    private long ID;

    @Schema(description = "商场名称", required = false)
    private String Name;

    @Schema(description = "商场Logo", required = false)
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
