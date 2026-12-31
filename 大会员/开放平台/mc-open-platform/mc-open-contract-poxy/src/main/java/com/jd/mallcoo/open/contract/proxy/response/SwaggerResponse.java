package com.jd.mallcoo.open.contract.proxy.response;

import java.util.Map;

public class SwaggerResponse {

    // 接口入参和返回参数定义
    private Map paths;

    // 实体类定义
    private Map definitions;

    // 实体类定义
    private Map components;

    public Map getPaths() {
        return paths;
    }

    public void setPaths(Map paths) {
        this.paths = paths;
    }

    public Map getDefinitions() {
        return definitions;
    }

    public void setDefinitions(Map definitions) {
        this.definitions = definitions;
    }

    public Map getComponents() {
        return components;
    }

    public void setComponents(Map components) {
        this.components = components;
    }
}
