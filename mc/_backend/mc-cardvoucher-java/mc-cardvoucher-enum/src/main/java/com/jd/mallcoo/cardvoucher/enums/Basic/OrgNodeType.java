package com.jd.mallcoo.cardvoucher.enums.Basic;

import com.jd.mallcoo.cardvoucher.enums.CommonEnum;

/**
 * 组织节点类型
 */
public enum OrgNodeType implements CommonEnum {

    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    None(0, ""),

    /**
     * 集团
     */
    Group(1, "集团"),

    /**
     * 项目组
     */
    ProjectGroup(2, "项目组"),

    /**
     * 项目
     */
    Project(3, "项目"),

    /**
     * 项目子节点
     */
    ProjectSubNode(4, "项目子节点");

    private final int code;
    private final String desc;

    OrgNodeType(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    @Override
    public int getCode() {
        return code;
    }

    @Override
    public String getDesc() {
        return desc;
    }
}
