package com.jd.mallcoo.custom.contract.request.gh;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

public class GHGetPetDetailRequest extends BaseUserIdRequest {

    @JsonProperty("PetId")
    @ApiModelProperty(value = "宠物ID")
    private Long petId;

    public Long getPetId() { return petId; }
    public void setPetId(Long petId) { this.petId = petId; }
}
