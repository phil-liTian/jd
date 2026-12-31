package com.jd.mallcoo.custom.contract.response.tgl.vic;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

/**
 * @Author penghaiqing3
 * @Date 2025/10/14 14:38
 * @Desc 点餐系统所有的台桌
 */
public class VicTableListRes {
    /**
     * 响应码
     */
    @JsonProperty("code")
    private Integer code;

    /**
     * 响应数据
     */
    @JsonProperty("data")
    private List<TableListResult> data;

    /**
     * 响应消息
     */
    @JsonProperty("msg")
    private String msg;

    public static class TableListResult {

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
         * 状态：1=启用，0=禁用
         */
        @JsonProperty("status")
        private Integer status;

        /**
         * 就餐人数
         */
        @JsonProperty("people")
        private Integer people;

        /**
         * 编号
         */
        @JsonProperty("number")
        private String number;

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

        public Integer getStatus() {
            return status;
        }

        public void setStatus(Integer status) {
            this.status = status;
        }

        public String getNumber() {
            return number;
        }

        public void setNumber(String number) {
            this.number = number;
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


    public String getMsg() {
        return msg;
    }

    public void setMsg(String msg) {
        this.msg = msg;
    }

    public List<TableListResult> getData() {
        return data;
    }

    public void setData(List<TableListResult> data) {
        this.data = data;
    }
}



