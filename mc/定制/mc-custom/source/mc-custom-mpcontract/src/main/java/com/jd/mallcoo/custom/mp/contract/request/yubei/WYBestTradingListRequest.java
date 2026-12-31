package com.jd.mallcoo.custom.mp.contract.request.yubei;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * @author liupeng
 * @date 2022-05-31
 */
public class WYBestTradingListRequest extends BasePageRequest {

    /**
     * 活动名称
     */
    private String title;

    /**
     * 地址
     */
    private String address;

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public String getAddress() {
        return address;
    }

    public void setAddress(String address) {
        this.address = address;
    }
}
