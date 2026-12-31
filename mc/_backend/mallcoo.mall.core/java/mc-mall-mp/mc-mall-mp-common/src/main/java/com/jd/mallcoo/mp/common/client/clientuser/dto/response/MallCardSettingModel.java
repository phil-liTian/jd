package com.jd.mallcoo.mp.common.client.clientuser.dto.response;

import java.util.List;
import lombok.Data;
import lombok.experimental.Accessors;

/**
 * MallCardSettingModel
 * 从 C# DTO 生成的 Java DTO
 */
@Data
@Accessors(chain = true)
public class MallCardSettingModel {

    /** ID */
    private String ID;

    /** MallID */
    private Long MallID;

    /** HaveAppPassword */
    private Boolean HaveAppPassword;

    /** LoginType */
    private List<Integer> LoginType;

    /** IsChangeMallCard */
    private Boolean IsChangeMallCard;

    /** IsOpenCard */
    private Boolean IsOpenCard;

    /** IsBingCard */
    private Boolean IsBingCard;

    /** IsWXOpenCard */
    private Boolean IsWXOpenCard;

    /** IsCardAutoUpgrade */
    private Boolean IsCardAutoUpgrade;

    /** IsCardAutoDegrade */
    private Boolean IsCardAutoDegrade;

    /** IsRegisterOpenCard */
    private Boolean IsRegisterOpenCard;

    /** IsThirdCRM */
    private Boolean IsThirdCRM;

    /** CRMType */
    private Integer CRMType;

}