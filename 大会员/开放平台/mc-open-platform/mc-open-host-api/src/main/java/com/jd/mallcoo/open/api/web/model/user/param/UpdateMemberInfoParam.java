package com.jd.mallcoo.open.api.web.model.user.param;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;
import java.util.Map;

/**
 * 更新会员信息参数
 */
@Data
public class UpdateMemberInfoParam {
    /**
     * 第三方会员ID（crm会员ID）
     */
    @JsonProperty("ThirdPartyCardID")
    private String thirdPartyCardID;

    /**
     * 更新字典 {当前等级:VipGrade;当前积分:Bonus;会员卡ID:ThirdPartyCardID;会员卡号:ThirdPartyCardNo}
     */
    @JsonProperty("UpdateDic")
    private Map<String, String> updateDic;
}
