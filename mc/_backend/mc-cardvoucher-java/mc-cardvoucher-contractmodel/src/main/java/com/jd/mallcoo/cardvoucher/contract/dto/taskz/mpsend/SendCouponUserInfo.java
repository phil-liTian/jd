package com.jd.mallcoo.cardvoucher.contract.dto.taskz.mpsend;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 发送用户基本信息
 */
@Data
@NoArgsConstructor
@Schema(description = "发送用户基本信息")
public class SendCouponUserInfo {

    /**
     * 用户ID
     */
    @JsonProperty("UserID")
    @Schema(description = "用户ID")
    private Long userID;

    /**
     * 昵称
     */
    @JsonProperty("NickName")
    @Schema(description = "昵称")
    private String nickName;

    /**
     * 会员卡号
     */
    @JsonProperty("CardNo")
    @Schema(description = "会员卡号")
    private String cardNo;

    /**
     * 手机号码
     */
    @JsonProperty("Mobile")
    @Schema(description = "手机号码")
    private String mobile;

    /**
     * 投放ID
     */
    @JsonProperty("PICMID")
    @Schema(description = "投放ID")
    private Long picmid;

    /**
     * 构造函数
     *
     * @param userID   用户ID
     * @param nickName 用户昵称
     * @param cardNo   会员卡号
     * @param mobile   手机号
     * @param picmID   投放ID
     */
    public SendCouponUserInfo(Long userID, String nickName, String cardNo, String mobile, Long picmID) {
        this.userID = userID;
        this.nickName = nickName;
        this.cardNo = cardNo;
        this.mobile = mobile;
        this.picmid = picmID;
    }
}
