package com.jd.paas.custom.mp.contract.response.page;

import com.jd.paas.custom.mp.contract.base.BaseDTO;
import lombok.Data;

import java.util.List;

@Data
public class TemplateListResponse extends BaseDTO {


    private String configNo;

    /**
     * 配置名称
     */
    private String name;

    /**
     * 模板图片
     */
    private String templateImg;

    /**
     * 模块数量
     */
    private Integer moduleNum;

    /**
     * 模板状态
     * 0：初始
     * 1：草稿-上线
     * 2：上线
     * 3: 下线
     * 4: 草稿-下线
     */
    private Integer status;

    /**
     * 页面描述
     */
    private String description;
    private Boolean defaultTemplateImg;

    /**
     * 预览地址
     */
    private String previewLink;

    private Boolean offline;
}
