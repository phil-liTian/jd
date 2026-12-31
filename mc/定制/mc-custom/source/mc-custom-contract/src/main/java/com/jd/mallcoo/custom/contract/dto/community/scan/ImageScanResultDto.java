package com.jd.mallcoo.custom.contract.dto.community.scan;

import java.util.List;

public class ImageScanResultDto {
    private Integer code;
    private String msg;
    private String dataId;
    private String taskId;
    private String url;
    private List<ResultItem> results;
    public static class ResultItem{
        /**
         * 检测场景，和调用请求中的场景对应
         */
        private String scene;
        /**
         * 检测结果的分类，与具体的scene对应。取值范围参考scene 和 label说明
         */
        private String label;
        /**
         * 结果为该分类的概率，取值范围为0.00-100.00。值越高，表示越有可能属于该分类subLabel
         */
        private Float score;
        /**
         * 建议用户执行的操作，取值范围pass：文本正常，无需进行其余操作，或者未识别出目标对象review：检测结果不确定，需要进行人工审核，或识别出目标对象block：图片违规，建议执行进一步操作（如直接删除或做限制处理）
         */
        private String suggestion;

        public String getScene() {
            return scene;
        }

        public void setScene(String scene) {
            this.scene = scene;
        }

        public String getLabel() {
            return label;
        }

        public void setLabel(String label) {
            this.label = label;
        }

        public Float getScore() {
            return score;
        }

        public void setScore(Float score) {
            this.score = score;
        }

        public String getSuggestion() {
            return suggestion;
        }

        public void setSuggestion(String suggestion) {
            this.suggestion = suggestion;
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

    public String getDataId() {
        return dataId;
    }

    public void setDataId(String dataId) {
        this.dataId = dataId;
    }

    public String getTaskId() {
        return taskId;
    }

    public void setTaskId(String taskId) {
        this.taskId = taskId;
    }

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }

    public List<ResultItem> getResults() {
        return results;
    }

    public void setResults(List<ResultItem> results) {
        this.results = results;
    }
}
