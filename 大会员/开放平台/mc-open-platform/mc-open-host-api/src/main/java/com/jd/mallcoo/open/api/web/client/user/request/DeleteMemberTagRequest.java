package com.jd.mallcoo.open.api.web.client.user.request;

import lombok.Data;

/**
 * 删除会员标签请求
 *
 * @author converted from C#
 */
@Data
public class DeleteMemberTagRequest {
    /** 商场ID */
    private Long mallID;
    /** 手机号 */
    private String mobile;
    /** 标签ID列表 */
    private java.util.List<Long> memberTagIDList;
    /** 备注 */
    private String remark;
}
