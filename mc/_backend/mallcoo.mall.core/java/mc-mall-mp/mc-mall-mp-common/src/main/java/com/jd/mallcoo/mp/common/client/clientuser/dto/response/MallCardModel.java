package com.jd.mallcoo.mp.common.client.clientuser.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * MallCardModel
 * 从 C# DTO 生成的 Java DTO
 */
@Data
@Accessors(chain = true)
public class MallCardModel {

    /** ID */
    private Long ID;

    /** MallID */
    private Long MallID;

    /** UID */
    private Long UID;

    /** CardTypeID */
    private Long CardTypeID;

    /** CardLevel */
    private Integer CardLevel;

    /** CardTitle */
    private String CardTitle;

    /** Bonus */
    private Double Bonus;

    /** TotalBonus */
    private Double TotalBonus;

    /** CardNo */
    private String CardNo;

    /** Mobile */
    private String Mobile;

    /** Status */
    private Integer Status;

}