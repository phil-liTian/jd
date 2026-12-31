package com.jd.paas.custom.api.core.client.biopen.dto;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2023-04-07
 */
public class UserTagsResponse {
    private int status;
    private List<TagItem> tags;


    private String msg;

    public  static  class TagItem{
        private  String tag_name;

        private  String tag_group;

        private  String tag_category;

        public String getTag_name() {
            return tag_name;
        }

        public void setTag_name(String tag_name) {
            this.tag_name = tag_name;
        }

        public String getTag_group() {
            return tag_group;
        }

        public void setTag_group(String tag_group) {
            this.tag_group = tag_group;
        }

        public String getTag_category() {
            return tag_category;
        }

        public void setTag_category(String tag_category) {
            this.tag_category = tag_category;
        }
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public List<TagItem> getTags() {
        return tags;
    }

    public void setTags(List<TagItem> tags) {
        this.tags = tags;
    }

    public String getMsg() {
        return msg;
    }

    public void setMsg(String msg) {
        this.msg = msg;
    }
}
