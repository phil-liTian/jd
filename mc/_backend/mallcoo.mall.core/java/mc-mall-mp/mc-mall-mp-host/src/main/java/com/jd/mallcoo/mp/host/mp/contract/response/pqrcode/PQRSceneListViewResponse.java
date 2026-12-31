package com.jd.mallcoo.mp.host.mp.contract.response.pqrcode;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.pojo.dto.PQRLocationDto;
import com.jd.mallcoo.mp.common.enums.pqrcode.PQRBusinessType;
import com.jd.mallcoo.mp.pojo.dto.PQRSceneDTO;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 场景列表视图响应
 * 对应 .NET: PQRSceneListView视图
 *
 * @author mallcoo
 * @since 2026-03-22
 */
@Data
public class PQRSceneListViewResponse {

    /**
     * 场景列表
     */
    @JsonProperty("List")
    private List<PQRSceneDto> list;

    /**
     * 业务类型
     */
    @JsonProperty("BusinessType")
    private PQRBusinessType businessType;

    @JsonProperty("LocList")
    private List<PQRLocationDto> locList;

    /**
     * 分页信息
     */
    @JsonProperty("Pager")
    private PagerDto pager;

    /**
     * 分页DTO
     */
    @Data
    public static class PagerDto {
        /**
         * 当前页码
         */
        @JsonProperty("PageIndex")
        private Integer pageIndex;

        /**
         * 每页记录数
         */
        @JsonProperty("PageSize")
        private Integer pageSize;

        /**
         * 总记录数
         */
        @JsonProperty("TotalCount")
        private Long totalCount;

        /**
         * 总页数
         */
        @JsonProperty("TotalPages")
        private Integer totalPages;

        /**
         * 分页HTML
         */
        @JsonProperty("PagerHtml")
        private String pagerHtml;
    }

    /**
     * 场景DTO
     */
    @Data
    public static class PQRSceneDto {
        @JsonProperty("ID")
        private String ID;
        @JsonProperty("MallID")
        private Long mallID;
        @JsonProperty("MallName")
        private String mallName;
        @JsonProperty("Scene")
        private String scene;
        @JsonProperty("BusinessType")
        private Integer businessType;
        @JsonProperty("BusinessTypeDesc")
        private String businessTypeDesc;
        @JsonProperty("Desc")
        private String desc;
        @JsonProperty("ReplyTitle")
        private String replyTitle;
        @JsonProperty("ReplyContent")
        private String replyContent;
        @JsonProperty("ReplyPhoto")
        private String replyPhoto;
        @JsonProperty("ReplyType")
        private Integer replyType;
        @JsonProperty("ReplyTypeDesc")
        private String replyTypeDesc;
        @JsonProperty("Url")
        private String url;
        @JsonProperty("Remarks")
        private String remarks;
        @JsonProperty("Status")
        private Integer status;
        @JsonProperty("StatusDesc")
        private String statusDesc;
        @JsonProperty("Creator")
        private String creator;
        @JsonProperty("CreatorID")
        private Long creatorID;
        @JsonProperty("Updator")
        private String updator;
        @JsonProperty("UpdatorID")
        private Long updatorID;
        @JsonProperty("CreateTime")
        private LocalDateTime createTime;
        @JsonProperty("UpdateTime")
        private LocalDateTime updateTime;
        @JsonProperty("ActivityID")
        private Long activityID;
        @JsonProperty("ActivityName")
        private String activityName;
        @JsonProperty("ActivityStartTime")
        private LocalDateTime activityStartTime;
        @JsonProperty("ActivityEndTime")
        private LocalDateTime activityEndTime;
        @JsonProperty("ActivityType")
        private Integer activityType;
        @JsonProperty("ActivityTypeDesc")
        private String activityTypeDesc;
        @JsonProperty("WeAppID")
        private String weAppID;
        @JsonProperty("WeAppName")
        private String weAppName;
        @JsonProperty("WeAppType")
        private Integer weAppType;
        @JsonProperty("WeAppTypeDesc")
        private String weAppTypeDesc;
        @JsonProperty("OpenModeType")
        private Integer openModeType;
        @JsonProperty("ArticleRefID")
        private Long articleRefID;
        @JsonProperty("SysfunctionResID")
        private Long sysfunctionResID;
        @JsonProperty("QrCodeStatus")
        private Integer qrCodeStatus;
        @JsonProperty("LocationList")
        private List<PQRLocationDto> locationList;

        @JsonProperty("PQRType")
        private Integer pqrType;
    }
}