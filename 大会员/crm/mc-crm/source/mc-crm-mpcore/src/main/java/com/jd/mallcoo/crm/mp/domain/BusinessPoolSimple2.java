package com.jd.mallcoo.crm.mp.domain;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-03
 */
public class BusinessPoolSimple2 {
    /**
     * 业务池id
     */
    private Long id;
    /**
     * 集团id
     */
    private Long groupId;
    /**
     * 业务池类型，对应 BusinessPoolTypeEnum
     */
    private Integer businessType;
    /**
     * 业务池名称
     */
    private String name;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Integer getBusinessType() {
        return businessType;
    }

    public void setBusinessType(Integer businessType) {
        this.businessType = businessType;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }
}
