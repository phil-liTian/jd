package com.jd.mallcoo.mp.common.client.mall.dto.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.experimental.Accessors;

import java.util.List;

/**
 * 系统功能选项视图模型
 * 对应 C#: SysFuncOptionVM
 */
@Data
@Accessors(chain = true)
public class SysFuncOptionModel {


    @JsonProperty("MSysfunction")
    public Integer mSysfunction ;

    @JsonProperty("Name")
    public String name;

    @JsonProperty("Code")
    public String code ;

    @JsonProperty("OptionType")
    public Integer optionType ;

    @JsonProperty("url")
    public String url ;

    @JsonProperty("JsEvent")
    public Integer  jsEvent ;


    @JsonProperty("Site")
    public Integer site ;

    @JsonProperty("ChildrenList")
    public List<SysFuncOptionModel> childrenList ;

}