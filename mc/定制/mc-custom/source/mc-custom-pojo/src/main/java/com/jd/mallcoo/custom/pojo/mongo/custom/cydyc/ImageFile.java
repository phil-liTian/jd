package com.jd.mallcoo.custom.pojo.mongo.custom.cydyc;

import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.io.Serializable;

@Document(collection = "ImageFile")
public class ImageFile implements Serializable {
    public ImageFile() {
    }
    public ImageFile(String name, String url) {
        this.setName(name);
        this.setUrl(url);
    }
    /**
     * name
     */
    @Field(value = "Name")
    private String name;
    /**
     * url
     */
    @Field(value = "Url")
    private String url;

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }
}
