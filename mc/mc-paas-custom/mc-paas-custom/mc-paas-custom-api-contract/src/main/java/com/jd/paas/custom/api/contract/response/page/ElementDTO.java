package com.jd.paas.custom.api.contract.response.page;


import lombok.Data;

import java.util.HashMap;
import java.util.List;


@Data
public class ElementDTO {
    /**
     * 元素名称
     */
    private String name;
    /**
     * 元素权重
     */
    private Integer weight;
    /**
     * 元素包含的属性
     */
    private HashMap<String, MetaDataDTO> property;
    /**
     * 元素的扩展数据
     */
    private List<String> expand;
    /**
     * 链接配置
     */
    private LinkConfigDTO linkConfig;
}