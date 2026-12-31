package com.jd.mallcoo.custom.mp.contract.request.gh.pet;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class GHImportBreedsRequest extends BaseMallIDRequest {

    @JsonProperty("List")
    @ApiModelProperty(value = "品种导入列表")
    private List<BreedImportItem> list;

    public List<BreedImportItem> getList() { return list; }
    public void setList(List<BreedImportItem> list) { this.list = list; }

    public static class BreedImportItem {
        @JsonProperty("Name")
        private String name;
        @JsonProperty("Type")
        private String type;

        public String getName() { return name; }
        public void setName(String name) { this.name = name; }
        public String getType() { return type; }
        public void setType(String type) { this.type = type; }
    }
}
