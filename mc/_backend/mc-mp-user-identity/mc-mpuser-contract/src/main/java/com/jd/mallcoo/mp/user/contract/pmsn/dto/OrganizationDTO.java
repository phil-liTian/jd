package com.jd.mallcoo.mp.user.contract.pmsn.dto;

import com.jd.mallcoo.mp.user.contract.dto.BaseDTO;
import lombok.Data;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/9/27 14:10
 */
@Data
public class OrganizationDTO extends BaseDTO {

    /**
     * 所属集团ID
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
    private Long parentId;

    /**
     * 排序值
     */
    private Integer sortNum;

    /**
     * 描述
     */
    private String desc;

    /**
     * 删除状态 1删除，0正常
     */
    private Integer isDel;
}
