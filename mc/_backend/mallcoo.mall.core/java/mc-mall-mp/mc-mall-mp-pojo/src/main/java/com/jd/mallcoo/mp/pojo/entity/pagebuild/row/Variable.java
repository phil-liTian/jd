package com.jd.mallcoo.mp.pojo.entity.pagebuild.row;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.pojo.entity.pagebuild.Attribute;
import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 内容项参数，控制存在哪些编辑项，编辑项默认值、约束（如可图片尺寸）
 */
@Data
public class Variable {

    /**
     * 内容项，Title/SubTitle/Remark/Img等等
     *
     * <p>枚举类型: VariableType</p>
     */
    @Field("VarType")
    @JsonProperty("VarType")
    private Integer varType;

    /**
     * 内容项CSS属性集
     */
    @Field("Attributes")
    @JsonProperty("Attributes")
    private List<Attribute> attributes;

    /**
     * 图片约束
     */
    @Field("ImgConstraint")
    @JsonProperty("ImgConstraint")
    private ImgConstraint imgConstraint;
}
