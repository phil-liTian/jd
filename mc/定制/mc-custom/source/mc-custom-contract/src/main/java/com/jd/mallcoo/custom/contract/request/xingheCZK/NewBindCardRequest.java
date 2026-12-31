package com.jd.mallcoo.custom.contract.request.xingheCZK;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

public class NewBindCardRequest extends BaseUserIdRequest {
    /**
     * 绑定卡号
     */
    @ApiModelProperty(value = "CardNo")
    private String cardNo;

    /**
     * 卡密码
     */
    @ApiModelProperty(value = "CardPwd")
    private String cardPwd;

//    /**
//     * 类型
//     */
//    @ApiModelProperty(value = "BindType")
//    private String bindType;
//
//    /**
//     * 真实姓名
//     */
//    @ApiModelProperty(value = "RealName")
//    private String realName;

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getCardPwd() {
        return cardPwd;
    }

    public void setCardPwd(String cardPwd) {
        this.cardPwd = cardPwd;
    }

//    public String getBindType() {
//        return bindType;
//    }
//
//    public void setBindType(String bindType) {
//        this.bindType = bindType;
//    }
//
//    public String getRealName() {
//        return realName;
//    }
//
//    public void setRealName(String realName) {
//        this.realName = realName;
//    }
}
