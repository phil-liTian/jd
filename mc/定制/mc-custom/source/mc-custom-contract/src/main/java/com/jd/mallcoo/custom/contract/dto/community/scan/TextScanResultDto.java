package com.jd.mallcoo.custom.contract.dto.community.scan;

import java.util.List;

public class TextScanResultDto {
    private Integer code;
    private String msg;
    private String dataId;
    private String taskId;
    private String content;
    private String filteredContent;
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
        /**
         * 命中该风险的上下文信息。具体结构描述见hintWordsInfo
         */
        private List<HintWordsInfo> hintWordsInfos;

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

        public List<HintWordsInfo> getHintWordsInfos() {
            return hintWordsInfos;
        }

        public void setHintWordsInfos(List<HintWordsInfo> hintWordsInfos) {
            this.hintWordsInfos = hintWordsInfos;
        }
    }
    public static class HintWordsInfo {
        /**
         * 检测文本命中的风险内容上下文内容。如果命中了您自定义的风险文本库，则会返回命中的文本内容（关键词或相似文本）
         */
        private String context;
        /**
         * 命中自定义词库时，才有本字段。取值为创建词库时填写的词库名称
         */
        private String libName;
        /**
         * 命中您自定义文本库时，才会返回该字段，取值为创建风险文本库后系统返回的文本库code
         */
        private String libCode;

        public String getContext() {
            return context;
        }

        public void setContext(String context) {
            this.context = context;
        }

        public String getLibName() {
            return libName;
        }

        public void setLibName(String libName) {
            this.libName = libName;
        }

        public String getLibCode() {
            return libCode;
        }

        public void setLibCode(String libCode) {
            this.libCode = libCode;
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

    public String getContent() {
        return content;
    }

    public void setContent(String content) {
        this.content = content;
    }

    public String getFilteredContent() {
        return filteredContent;
    }

    public void setFilteredContent(String filteredContent) {
        this.filteredContent = filteredContent;
    }

    public List<ResultItem> getResults() {
        return results;
    }

    public void setResults(List<ResultItem> results) {
        this.results = results;
    }
}
