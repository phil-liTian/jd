package com.jd.paas.custom.mp.contract.request.page;

import com.jd.paas.custom.mp.contract.base.GetByIdAndMallIdRequest;
import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.util.StringUtils;

@Data
@EqualsAndHashCode(callSuper = true)
public class SaveTemplateRequest extends GetByIdAndMallIdRequest {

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

    private String description;

    private Boolean defaultTemplateImg;

    /**
     * 预览地址
     */
    private String previewLink;

    public String validate() {
        if(StringUtils.isEmpty(configNo)){
            return "模板编号不能为空";
        }
        if(StringUtils.isEmpty(name)){
            return "模板名称不能为空";
        }
        if(moduleNum==null||moduleNum==0){
            return "模块数量必须大于0";
        }
        return "";
    }
}
