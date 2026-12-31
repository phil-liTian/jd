package com.jd.mallcoo.mp.host.mp.contract.response.pqrcode;

import com.jd.mallcoo.mp.pojo.dto.PQRLocationDto;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 场景列表 DTO
 * 对应 .NET: PQRSceneListView 视图模型
 */
@Data
public class PQRSceneDto {

    private String id;
    private Long mallId;
    private String mallName;
    private String scene;
    private Integer businessType;
    private String businessTypeDesc;
    private String desc;
    private String replyTitle;
    private String replyContent;
    private String replyPhoto;
    private Integer replyType;
    private String replyTypeDesc;
    private String url;
    private String remarks;
    private Integer status;
    private String statusDesc;
    private String creator;
    private Long creatorId;
    private String updator;
    private Long updatorId;
    private LocalDateTime createTime;
    private LocalDateTime updateTime;
    private Long activityId;
    private String activityName;
    private LocalDateTime activityStartTime;
    private LocalDateTime activityEndTime;
    private Integer activityType;
    private String activityTypeDesc;
    private String weAppId;
    private String weAppName;
    private Integer weAppType;
    private String weAppTypeDesc;
    private Integer openModeType;
    private Long articleRefId;
    private Long sysfunctionResId;
    private Integer qrCodeStatus;
    private List<PQRLocationDto> locationList;
    private Integer pqrType;
}
