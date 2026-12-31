package com.jd.mallcoo.open.api.web.model.user.param;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 更新会员等级接口参数
 */
@Data
public class UpdateMemberGradeInfoParam {
    /**
     * 会员卡号（与手机号二选一）
     */
    @JsonProperty("MallCardNo")
    private String mallCardNo;

    /**
     * 手机号（与会员卡号二选一）
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 变更后卡等级（卡代码），若使用中文命名，需UTF8编码（二选一）
     */
    @JsonProperty("CardCode")
    private String cardCode;

    /**
     * 变更后卡等级（猫酷会员卡类型ID）（二选一）
     */
    @JsonProperty("MallCardTypeID")
    private Long mallCardTypeID;

    /**
     * 变更备注，UTF8编码
     */
    @JsonProperty("Remark")
    private String remark;

    /**
     * 业务参数：变更方式为自动升降且变更类型为升级时，记录为内部订单id即RefId,非自动升降的均由业务自行传参，非必填，UTF8编码
     */
    @JsonProperty("BusinessParameter")
    private String businessParameter;
}
