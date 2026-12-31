package com.jd.mallcoo.custom.mp.contract.response.jinguanghua;

import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

public class StoredCardLogResponse {

    /**
     * 创建人Id
     */
    @ApiModelProperty(value = "创建人Id", required = true)
    private Long creatorId;

    /**
     * 创建人
     */
    @ApiModelProperty(value = "创建人", required = true)
    private String creator;

    /**
     * 创建时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ApiModelProperty(value = "创建时间", required = true)
    private LocalDateTime createTime;

    /**
     * 版本号
     */
    @ApiModelProperty(value = "版本号")
    private Integer version;

    public Integer getVersion() {
        return version;
    }

    public void setVersion(Integer version) {
        this.version = version;
    }


    @ApiModelProperty(value = "操作内容", required = true)
    private List<StoredCardLogModel> logModels;

    public Long getCreatorId() {
        return creatorId;
    }

    public void setCreatorId(Long creatorId) {
        this.creatorId = creatorId;
    }

    public String getCreator() {
        return creator;
    }

    public void setCreator(String creator) {
        this.creator = creator;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public List<StoredCardLogModel> getLogModels() {
        return logModels;
    }

    public void setLogModels(List<StoredCardLogModel> logModels) {
        this.logModels = logModels;
    }

    public static class StoredCardLogModel{

        /**
         * 1：普通文本
         * 2：图片
         * 3：富文本
         */
        @ApiModelProperty(value = "值类型")
        private Integer type;

        @ApiModelProperty(value = "操作字段名")
        private String key;

        @ApiModelProperty(value = "操作字段值")
        private String value;

        public Integer getType() {
            return type;
        }

        public void setType(Integer type) {
            this.type = type;
        }

        public String getKey() {
            return key;
        }

        public void setKey(String key) {
            this.key = key;
        }

        public String getValue() {
            return value;
        }

        public void setValue(String value) {
            this.value = value;
        }
    }


}
