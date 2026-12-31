package com.jd.mallcoo.custom.mp.contract.desensitizeds;

public class DesensitizedModel {
    private Object object;
    private String regex;
    private String replacement;

    public Object getObject() {
        return object;
    }

    public void setObject(Object object) {
        this.object = object;
    }

    public String getRegex() {
        return regex;
    }

    public void setRegex(String regex) {
        this.regex = regex;
    }

    public String getReplacement() {
        return replacement;
    }

    public void setReplacement(String replacement) {
        this.replacement = replacement;
    }
}
