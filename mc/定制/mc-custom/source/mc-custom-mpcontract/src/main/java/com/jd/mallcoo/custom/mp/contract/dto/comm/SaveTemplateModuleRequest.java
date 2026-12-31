package com.jd.mallcoo.custom.mp.contract.dto.comm;

import cn.hutool.core.util.StrUtil;
import com.fasterxml.jackson.annotation.JsonInclude;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.ICustomValidate;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.base.LinkConfig;

import java.io.Serializable;
import java.util.*;
import java.util.stream.Collectors;

public class SaveTemplateModuleRequest extends IdRequest {
    private List<Module> modules;

    public List<Module> getModules() {
        return modules;
    }

    public void setModules(List<Module> modules) {
        this.modules = modules;
    }

    public static  class  Module extends IdRequest implements Serializable {
        private Integer index;
        private String moduleId;
        private String name;
        @JsonInclude(JsonInclude.Include.NON_NULL)
        private List<Element> elementList;
        private Boolean isShow;
        private Boolean showLink;

        private Boolean showDelEle;

        private Boolean showAddEle;
        private String moduleImg;

        public String getModuleImg() {
            return moduleImg;
        }

        public void setModuleImg(String moduleImg) {
            this.moduleImg = moduleImg;
        }

        public Boolean getShowAddEle() {
            if(showAddEle==null){
                return true;
            }
            return showAddEle;
        }

        public void setShowAddEle(Boolean showAddEle) {
            this.showAddEle = showAddEle;
        }

        public Boolean getShowDelEle() {
            if(showDelEle==null){
                return true;
            }
            return showDelEle;
        }

        public void setShowDelEle(Boolean showDelEle) {
            this.showDelEle = showDelEle;
        }

        public Boolean getShowLink() {
            if(showLink==null){
                return true;
            }
            return showLink;
        }

        public void setShowLink(Boolean showLink) {
            this.showLink = showLink;
        }

        public String getModuleId() {
            return moduleId;
        }

        public void setModuleId(String moduleId) {
            this.moduleId = moduleId;
        }

        public String getName() {
            return name;
        }

        public void setName(String name) {
            this.name = name;
        }

        public List<Element> getElementList() {
            elementList.sort(Comparator.comparingInt(Element::getWeight).reversed());
            return elementList;
        }

        public void setElementList(List<Element> elementList) {
            this.elementList = elementList;
        }

        public Boolean getShow() {
            return isShow;
        }

        public void setShow(Boolean show) {
            isShow = show;
        }

        public Integer getIndex() {
            return index;
        }

        public void setIndex(Integer index) {
            this.index = index;
        }

        @Override
        public String validate() {
            if(StrUtil.isEmpty(moduleId)){
                return "模块ID错误";
            }
            if(StrUtil.isEmpty(name)){
                return String.format("ID为%s的模块名称不能为空",moduleId);
            }
            for (Element element : elementList) {
                String msg=element.validate();
                if(!StrUtil.isEmpty(msg)){
                    return msg;
                }
            }
            return super.validate();
        }
    }
    public static class Element implements Serializable, ICustomValidate {
        private String name;
        private Integer weight;
        @JsonInclude(JsonInclude.Include.NON_NULL)
        private HashMap<String, MetaData> property;
        private List<String> expand;
        private LinkConfig linkConfig;

        private String dtoErrMsg="";

        public String getName() {
            return name;
        }

        public void setName(String name) {
            this.name = name;
        }

        public Integer getWeight() {
            return weight;
        }

        public void setWeight(Integer weight) {
            this.weight = weight;
        }

        public HashMap<String, MetaData> getProperty() {
            return property;
        }

        public void setProperty(HashMap<String, MetaData> property) {
            this.property = property;
        }

        public List<MetaData> getMetaDatas() {
            List<MetaData> temp=new ArrayList<>();
            for (String s : property.keySet()) {
                temp.add(property.get(s));
            }
            return temp.stream().sorted(Comparator.comparingInt(x -> x.en_name.hashCode())).collect(Collectors.toList());
        }

        public void setMetaDatas(List<MetaData> metaDatas) {
            property = new HashMap<>();
            for (var item : metaDatas) {
                if(StrUtil.isEmpty(item.getEn_name())){
                    dtoErrMsg="英文名不能为空";
                    return;
                }
                if(metaDatas.stream().filter(x->x.en_name.equals(item.getEn_name())).count()>1){
                    dtoErrMsg="属性英文名不能重复";
                    return;
                }
                property.put(item.getEn_name(), item);
            }
        }

        public List<String> getExpand() {
            return expand;
        }

        public void setExpand(List<String> expand) {
            this.expand = expand;
        }

        public LinkConfig getLinkConfig() {
            return linkConfig;
        }

        public void setLinkConfig(LinkConfig linkConfig) {
            this.linkConfig = linkConfig;
        }

        @Override
        public String validate() {
            if(!StrUtil.isEmpty(dtoErrMsg)){
                return dtoErrMsg;
            }
            if(StrUtil.isEmpty(name)){
                return "元素名不能为空";
            }
            if(weight==null) {
                weight = 0;
            }
            return null;
        }
    }
    public static class MetaData implements Serializable {
        private String en_name;
        private String name;
        private Integer type;
        private String value;
        private String explain;

        private Boolean hasPermission;

        public Boolean getHasPermission() {
            return hasPermission;
        }

        public void setHasPermission(Boolean hasPermission) {
            if(hasPermission==null){
                hasPermission=false;
            }
            this.hasPermission = hasPermission;
        }

        public String getEn_name() {
            return en_name;
        }

        public void setEn_name(String en_name) {
            this.en_name = en_name;
        }

        public String getName() {
            return name;
        }

        public void setName(String name) {
            this.name = name;
        }

        public Integer getType() {
            return type;
        }

        public void setType(Integer type) {
            this.type = type;
        }

        public String getValue() {
            return value;
        }

        public void setValue(String value) {
            this.value = value;
        }

        public String getExplain() {
            return explain;
        }

        public void setExplain(String explain) {
            this.explain = explain;
        }

    }
    public static class Miniprogram implements Serializable {
        private String AppID ;
        private String Path;
        private String ExtraData ;

        @JsonProperty("AppID")
        public String getAppID() {
            return AppID;
        }

        public void setAppID(String appID) {
            AppID = appID;
        }

        @JsonProperty("Path")
        public String getPath() {
            return Path;
        }

        public void setPath(String path) {
            Path = path;
        }

        @JsonProperty("ExtraData")
        public String getExtraData() {
            return ExtraData;
        }

        public void setExtraData(String extraData) {
            ExtraData = extraData;
        }
    }

    @Override
    public String validate() {
        for (Module item : modules) {
            String msg=item.validate();
            if(!StrUtil.isEmpty(msg)){
                return  msg;
            }
        }
        
        return super.validate();
    }
}
