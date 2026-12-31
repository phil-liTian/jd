package com.jd.mallcoo.custom.mp.contract.dto.jibao;

import com.jd.mallcoo.custom.common.annotations.ExcelAttribute;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;

import java.time.LocalDateTime;

public class BrowseReceiveResultResponse extends BaseDto {
    /**
     * 用户id
     */
    @ExcelAttribute(order = 1, headerName = "用户id")
    private Long userId;
    /**
     * 会员卡号
     */
    @ExcelAttribute(order = 2, headerName = "会员卡号")
    private String cardNO;

    /**
     * 领取积分值
     */
    @ExcelAttribute(order = 4, headerName = "积分值")
    private Double bouns;
    @ExcelAttribute(order = 3, headerName = "领取时间")
    private String txtcreateTime;
    @ExcelAttribute(order = 0, headerName = "ID")
    private Long txtId;
    @Override
    public void setCreateTime(LocalDateTime createTime){
        txtcreateTime= DateTimeUtil.getLocalDateTimeToStr(createTime,"");
        super.setCreateTime(createTime);
    }

    @Override
    public void setId(Long id) {
        txtId = id;
        super.setId(id);
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getCardNO() {
        return cardNO;
    }

    public void setCardNO(String cardNO) {
        this.cardNO = cardNO;
    }

    public Double getBouns() {
        return bouns;
    }

    public void setBouns(Double bouns) {
        this.bouns = bouns;
    }
}
