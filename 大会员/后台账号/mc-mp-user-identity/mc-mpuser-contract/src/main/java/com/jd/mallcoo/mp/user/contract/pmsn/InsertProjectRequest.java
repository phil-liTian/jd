package com.jd.mallcoo.mp.user.contract.pmsn;

import lombok.Data;

import javax.validation.constraints.Min;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/9/28 17:00
 */
@Data
public class InsertProjectRequest {
    /**
     * 所属集团
     */
    private Long groupId;

    /**
     * 组织编号
     */
    private Long code;

    /**
     * 组织名称
     */
    private String name;

    /**
     * 组织类别：1.集团，2.项目组,3.项目
     */
    private Integer type;

    /**
     * 父级ID
     */
    @Min(1L)
    private Long parentId;

    /**
     * 排序值
     */
    private Integer sortNum;

    /**
     * 描述
     */
    private String desc;

}
