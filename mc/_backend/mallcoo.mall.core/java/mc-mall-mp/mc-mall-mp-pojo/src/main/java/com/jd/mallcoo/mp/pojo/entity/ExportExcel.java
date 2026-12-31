package com.jd.mallcoo.mp.pojo.entity;

import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * Excel导出记录
 */
@Data
@Document(collection = "ExportExcel")
public class ExportExcel {

    /**
     * 主键
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 后台用户ID
     */
    @Field("UID")
    private Long uid;

    /**
     * 后台用户名/开放平台APPID (注：通过开放写入的数据为AppID)
     */
    @Field("UserName")
    private String userName;

    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 集团ID
     */
    @Field("GroupID")
    private Long groupID;

    /**
     * 导出类型
     */
    @Field("ExportType")
    private Integer exportType;

    /**
     * 查询条件
     */
    @Field("FilterExp")
    private String filterExp;

    /**
     * 下载地址
     */
    @Field("DownloadUrl")
    private String downloadUrl;

    /**
     * 导出状态
     * <p>枚举类型: ExportExcelStatus</p>
     */
    @Field("ExportExcelStatus")
    private Integer exportExcelStatus;

    /**
     * 返回结果
     */
    @Field("Desc")
    private String desc;

    /**
     * 创建日期
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 开始导出时间
     */
    @Field("ExportInTime")
    private LocalDateTime exportInTime;

    public ExportExcel() {
        this.exportExcelStatus = 0; // ExportExcelStatus.Queue
        this.createTime = LocalDateTime.now();
    }
}
