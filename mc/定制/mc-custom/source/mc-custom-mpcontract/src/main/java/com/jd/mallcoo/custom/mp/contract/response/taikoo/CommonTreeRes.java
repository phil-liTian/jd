package com.jd.mallcoo.custom.mp.contract.response.taikoo;

import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2024/12/30 15:01
 * @Desc
 */
public class CommonTreeRes extends TreeNodeDto{

    /**
     * 是否关联商场（一级分类设置，二级分类使用一级分类设置）
     */
    private boolean relatedMall = false;

    /**
     * 子节点
     */
    private List<TreeNodeDto> children;

    public List<TreeNodeDto> getChildren() {
        return children;
    }

    public void setChildren(List<TreeNodeDto> children) {
        this.children = children;
    }

    public boolean isRelatedMall() {
        return relatedMall;
    }

    public void setRelatedMall(boolean relatedMall) {
        this.relatedMall = relatedMall;
    }
}
