package com.jd.paas.custom.api.contract.response.experience;

import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/11/24 10:48
 * @Desc TODO
 */
public class MemberTagDTO {

    /**
     * 是否有业主标签
     */
    private boolean hasOwnerTag;

    /**
     * 业主标签
     */
    private String ownerTag;

    private List<String> tagList;


    public boolean isHasOwnerTag() {
        return hasOwnerTag;
    }

    public void setHasOwnerTag(boolean hasOwnerTag) {
        this.hasOwnerTag = hasOwnerTag;
    }

    public List<String> getTagList() {
        return tagList;
    }

    public void setTagList(List<String> tagList) {
        this.tagList = tagList;
    }

    public String getOwnerTag() {
        return ownerTag;
    }

    public void setOwnerTag(String ownerTag) {
        this.ownerTag = ownerTag;
    }
}
