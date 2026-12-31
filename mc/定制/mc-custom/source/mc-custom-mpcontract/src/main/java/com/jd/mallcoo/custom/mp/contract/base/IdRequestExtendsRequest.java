package com.jd.mallcoo.custom.mp.contract.base;

import com.jd.mallcoo.custom.mp.contract.dto.comm.SaveTemplateModuleRequest;

import java.util.HashMap;
import java.util.Map;

public class IdRequestExtendsRequest extends IdRequest {
    public IdRequestExtendsRequest(){
        Extends=new HashMap<>();
    }
    private SaveTemplateModuleRequest.Module  source;
    private SaveTemplateModuleRequest.Module  newModule;

    public SaveTemplateModuleRequest.Module getSource() {
        return source;
    }

    public void setSource(SaveTemplateModuleRequest.Module source) {
        this.source = source;
    }

    public SaveTemplateModuleRequest.Module getNewModule() {
        return newModule;
    }

    public void setNewModule(SaveTemplateModuleRequest.Module newModule) {
        this.newModule = newModule;
    }

    private Map<String,String> Extends;

    public Map<String, String> getExtends() {
        return Extends;
    }

    public void setExtends(Map<String, String> anExtends) {
        Extends = anExtends;
    }
}
