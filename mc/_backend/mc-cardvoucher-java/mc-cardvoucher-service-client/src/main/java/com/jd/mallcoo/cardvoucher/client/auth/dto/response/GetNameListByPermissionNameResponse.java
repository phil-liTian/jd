package com.jd.mallcoo.cardvoucher.client.auth.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;
import java.util.List;

/**
 * 根据权限名获取用户名列表响应
 */
@Data
@Accessors(chain = true)
public class GetNameListByPermissionNameResponse {
    private List<String> userNameList;
}