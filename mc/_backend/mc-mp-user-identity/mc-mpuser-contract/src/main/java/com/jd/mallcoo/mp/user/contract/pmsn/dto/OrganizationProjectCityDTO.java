package com.jd.mallcoo.mp.user.contract.pmsn.dto;

import lombok.Data;

import java.util.List;

@Data
public class OrganizationProjectCityDTO {


    private Long id;

    private String name;

    private boolean check;

    private  Long groupId;
    /**
     * 层级 0 代表城市 1代表项目
     */
    private  int level;
    /**
     * 项目
     */
    private List<OrganizationProjectCityDTO> children;
}
