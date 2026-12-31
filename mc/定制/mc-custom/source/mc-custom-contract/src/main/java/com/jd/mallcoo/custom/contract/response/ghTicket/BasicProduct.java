package com.jd.mallcoo.custom.contract.response.ghTicket;

import io.swagger.annotations.ApiModelProperty;

public class BasicProduct {

    /**
     * 产品编码
     */
    @ApiModelProperty(value = "产品编码")
    private String code;

    /**
     * 产品名称
     */
    @ApiModelProperty(value = "产品名称")
    private String name;

    /**
     * 票种名称
     */
    @ApiModelProperty(value = "票种名称")
    private String ticketName;

    /**
     * 景区名称
     */
    @ApiModelProperty(value = "景区名称")
    private String scenicName;

    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getTicketName() {
        return ticketName;
    }

    public void setTicketName(String ticketName) {
        this.ticketName = ticketName;
    }

    public String getScenicName() {
        return scenicName;
    }

    public void setScenicName(String scenicName) {
        this.scenicName = scenicName;
    }
}
