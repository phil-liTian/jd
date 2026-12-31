package com.jd.mallcoo.cardvoucher.contract.dto.api.catmanager;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.ArrayList;
import java.util.List;

/**
 * 扫码返回结果
 */
@Data
@Schema(description = "扫码返回结果")
public class WXCallbackToCatManagerModel {

    /**
     * 冻结表
     */
    @JsonProperty("ID")
    @Schema(description = "冻结表")
    private Long id;

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 用户ID
     */
    @JsonProperty("UserID")
    @Schema(description = "用户ID")
    private Long userID;

    /**
     * 用户昵称(真实姓名)用于前端显示
     */
    @JsonProperty("UserName")
    @Schema(description = "用户昵称(真实姓名)用于前端显示")
    private String userName;

    /**
     * 用户昵称
     */
    @JsonProperty("NickName")
    @Schema(description = "用户昵称")
    private String nickName;

    /**
     * 用户手机号
     */
    @JsonProperty("UserMobile")
    @Schema(description = "用户手机号")
    private String userMobile;

    /**
     * 会员等级描述
     */
    @JsonProperty("UserCardTitle")
    @Schema(description = "会员等级描述")
    private String userCardTitle;

    /**
     * 会员卡号
     */
    @JsonProperty("UserCard")
    @Schema(description = "会员卡号")
    private String userCard;

    /**
     * 选择的券记录
     */
    @JsonProperty("CouponRecordList")
    @Schema(description = "选择的券记录")
    private List<SelCouponRecord> couponRecordList;

    /**
     * 构造函数
     */
    public WXCallbackToCatManagerModel() {
        this.couponRecordList = new ArrayList<>();
    }

}
