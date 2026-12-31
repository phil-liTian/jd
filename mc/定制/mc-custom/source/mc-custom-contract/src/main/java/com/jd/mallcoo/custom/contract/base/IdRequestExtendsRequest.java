package com.jd.mallcoo.custom.contract.base;

import com.jd.mallcoo.custom.contract.dto.comm.SaveModuleRequest;

import java.util.HashMap;
import java.util.Map;

public class IdRequestExtendsRequest extends IdRequest {
    public IdRequestExtendsRequest(){
        Extends=new HashMap<>();
    }
    private Map<String,String> Extends;
    private SaveModuleRequest source;
    private SaveModuleRequest  newModule;

    public SaveModuleRequest getSource() {
        return source;
    }

    public void setSource(SaveModuleRequest source) {
        this.source = source;
    }

    public SaveModuleRequest getNewModule() {
        return newModule;
    }

    public void setNewModule(SaveModuleRequest newModule) {
        this.newModule = newModule;
    }

    public Map<String, String> getExtends() {
        return Extends;
    }

    public void setExtends(Map<String, String> anExtends) {
        Extends = anExtends;
    }
}
