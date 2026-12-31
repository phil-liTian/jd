package com.jd.mallcoo.open.contract.mpapi.dto;

import java.util.List;

/**
 * @author zhangzhiheng19
 */
public class AuthorityClassifyDTO {

    /**
     * 主键，权限分类ID
     */
    private long id;

    /**
     * 等级ID(一级这里存0，如果是二级这里就存放一级的ID)
     */
    private int level;

    /**
     * 权限分类名称
     */
    private String name;

    /**
     * 接口权限列表
     */
    private List<AuthorityDTO> authorityDTOList;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public int getLevel() {
        return level;
    }

    public void setLevel(int level) {
        this.level = level;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public List<AuthorityDTO> getAuthorityDTOList() {
        return authorityDTOList;
    }

    public void setAuthorityDTOList(List<AuthorityDTO> authorityDTOList) {
        this.authorityDTOList = authorityDTOList;
    }
}
