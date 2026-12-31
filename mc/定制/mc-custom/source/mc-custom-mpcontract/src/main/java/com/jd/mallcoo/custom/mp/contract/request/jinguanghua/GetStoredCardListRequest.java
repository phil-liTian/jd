package com.jd.mallcoo.custom.mp.contract.request.jinguanghua;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;
import org.springframework.format.annotation.DateTimeFormat;

import java.time.LocalDateTime;
import java.util.List;

public class GetStoredCardListRequest extends BasePageRequest {

    /**
     * 卡状态
     * 1：上架
     * 2：下架
     */
    @ApiModelProperty(value = "卡状态：1：上架；2：下架")
    private Integer status;

    @ApiModelProperty(value = "卡状态：0：现金购买；1：积分购买")
    private Integer cardType;

    @ApiModelProperty(value = "卡标题")
    private String cardName;

    @ApiModelProperty(value = "有效期 开始")
    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime timeStart;

    @ApiModelProperty(value = "有效期 结束")
    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime timeEnd;

    private List<Integer> shops;

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public String getCardName() {
        return cardName;
    }

    public void setCardName(String cardName) {
        this.cardName = cardName;
    }

    public LocalDateTime getTimeStart() {
        return timeStart;
    }

    public void setTimeStart(LocalDateTime timeStart) {
        this.timeStart = timeStart;
    }

    public LocalDateTime getTimeEnd() {
        return timeEnd;
    }

    public void setTimeEnd(LocalDateTime timeEnd) {
        this.timeEnd = timeEnd;
    }

    public Integer getCardType() {
        return cardType;
    }

    public void setCardType(Integer cardType) {
        this.cardType = cardType;
    }

    public List<Integer> getShops() {
        return shops;
    }

    public void setShops(List<Integer> shops) {
        this.shops = shops;
    }
}
