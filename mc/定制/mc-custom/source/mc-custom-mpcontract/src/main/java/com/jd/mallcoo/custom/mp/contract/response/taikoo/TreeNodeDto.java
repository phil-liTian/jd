package com.jd.mallcoo.custom.mp.contract.response.taikoo;

/**
 * @Author penghaiqing3
 * @Date 2024/12/30 14:56
 * @Desc
 */
public class TreeNodeDto {

    public TreeNodeDto(){}

    public TreeNodeDto(String id,String label){
        this.id = id;
        this.label = label;
    }

    public TreeNodeDto(String id,String label,String pid){
        this.id = id;
        this.label = label;
        this.parentId = pid;
    }

    /**
     * 节点id
     */
    private String id;

    /**
     * 节点名称
     */
    private String label;

    /**
     * 父级ID
     */
    private String parentId;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getLabel() {
        return label;
    }

    public void setLabel(String label) {
        this.label = label;
    }

    public String getParentId() {
        return parentId;
    }

    public void setParentId(String parentId) {
        this.parentId = parentId;
    }
}
