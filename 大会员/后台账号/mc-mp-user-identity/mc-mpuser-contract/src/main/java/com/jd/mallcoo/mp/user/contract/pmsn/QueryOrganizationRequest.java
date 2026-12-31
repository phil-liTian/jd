package com.jd.mallcoo.mp.user.contract.pmsn;

import com.jd.mallcoo.framework.validators.annotation.InList;
import com.jd.mallcoo.mp.user.contract.BasePageRequest;
import lombok.Data;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/9/27 19:19
 */
@Data
public class QueryOrganizationRequest extends BasePageRequest {

    /**
     * 项目名称
     */
    private String projectName;

    /**
     * 1集团，2项目组，3商场
     */
    @InList({1,2,3})
    private Integer projectType;
}
