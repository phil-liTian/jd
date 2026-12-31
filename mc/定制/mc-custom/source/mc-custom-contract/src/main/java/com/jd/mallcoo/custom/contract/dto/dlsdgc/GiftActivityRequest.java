package com.jd.mallcoo.custom.contract.dto.dlsdgc;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;

/**
 * @author liupeng
 * @date 2022/1/7, 0007 16:20
 */
public class GiftActivityRequest extends BaseMallIDRequest {
    /**ID*/
    @ApiModelProperty(value = "ID")
    @NotNull(message = "ID不能为空！")
    @JsonProperty("ID")
    private Long id;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    ///**Bonus*/
    //@ApiModelProperty(value = "Bonus")
    //@JsonProperty("Bonus")
    //private Long bonus;

    //public Long getBonus() {
    //    return bonus;
    //}
    //
    //public void setBonus(Long bonus) {
    //    this.bonus = bonus;
    //}
}
