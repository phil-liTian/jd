package com.jd.mallcoo.custom.contract.response.tgl.vic;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/10/14 14:38
 * @Desc TODO
 */
public class VicTableOccupyRes {
    /**
     * 响应码
     */
    @JsonProperty("code")
    private Integer code;

    /**
     * 响应数据
     */
    @JsonProperty("data")
    private List<TableOccupyResult> data;

    /**
     * 响应消息
     */
    @JsonProperty("msg")
    private String msg;

    public static class TableOccupyResult {

        /**
         * 桌台ID
         */
        @JsonProperty("id")
        private Long id;

        /**
         * 分类名称
         */
        @JsonProperty("cateName")
        private String cateName;

        /**
         * 桌台标题/名称
         */
        @JsonProperty("title")
        private String title;

        /**
         * 桌台状态
         */
        @JsonProperty("status")
        private int status = 0;

        /**
         * 桌台状态
         */
        @JsonProperty("statusStr")
        private String statusStr;

        /**
         * 就餐人数
         */
        @JsonProperty("people")
        private Integer people;

        public Long getId() {
            return id;
        }

        public void setId(Long id) {
            this.id = id;
        }

        public String getCateName() {
            return cateName;
        }

        public void setCateName(String cateName) {
            this.cateName = cateName;
        }

        public String getTitle() {
            return title;
        }

        public void setTitle(String title) {
            this.title = title;
        }

        public int getStatus() {
            return status;
        }

        public void setStatus(int status) {
            this.status = status;
        }

        public Integer getPeople() {
            return people;
        }

        public void setPeople(Integer people) {
            this.people = people;
        }
    }

    public Integer getCode() {
        return code;
    }

    public void setCode(Integer code) {
        this.code = code;
    }

    public List<TableOccupyResult> getData() {
        return data;
    }

    public void setData(List<TableOccupyResult> data) {
        this.data = data;
    }

    public String getMsg() {
        return msg;
    }

    public void setMsg(String msg) {
        this.msg = msg;
    }
}



