package com.jd.mallcoo.open.api.web.model.customization.user;

import lombok.Data;
import lombok.NoArgsConstructor;
import lombok.AllArgsConstructor;

/**
 * 会员卡信息模型
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class GetMemberCardByMobileModel {

    /**
     * 会员卡名称
     */
    private String mallCardName;

    /**
     * 会员卡类型ID
     */
    private Long mallCardTypeID;
}
