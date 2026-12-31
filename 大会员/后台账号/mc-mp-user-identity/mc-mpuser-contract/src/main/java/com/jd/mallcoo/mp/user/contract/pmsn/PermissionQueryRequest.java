package com.jd.mallcoo.mp.user.contract.pmsn;

import lombok.Data;

import java.util.List;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/9/22 10:32
 */
@Data
public class PermissionQueryRequest {

    private List<Integer> siteIds;

    private long roleId;
}
