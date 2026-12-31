package com.jd.mallcoo.mp.common.client.clientuser.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * UserModel
 * 从 C# DTO 生成的 Java DTO
 */
@Data
@Accessors(chain = true)
public class UserModel {

    /** ID */
    private Long ID;

    /** Name */
    private String Name;

    /** NickName */
    private String NickName;

    /** Avatar */
    private String Avatar;

    /** Mobile */
    private String Mobile;

    /** MallcooNo */
    private Long MallcooNo;

    /** CreateTime */
    private String CreateTime;

    /** Status */
    private Integer Status;

    /** Gender */
    private Integer Gender;

    /** Birthday */
    private String Birthday;

    /** Email */
    private String Email;

    /** Address */
    private String Address;

    /** OpenID */
    private String OpenID;

    /** AppID */
    private String AppID;

}