package com.jd.mallcoo.mp.pojo.entity;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;
import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 自研AI识别结果
 */
@Data
@Document(collection = "OcrBasic")
public class OcrBasic implements IAutoIncr<Long> {

    /**
     * 编号
     */
    @Id
    @AutoIncKey
    private Long id;

    /**
     * 商场id
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 流水号
     */
    @Field("TraceID")
    private String traceID;

    /**
     * 图片地址
     */
    @Field("ImageUrl")
    private String imageUrl;

    /**
     * 识别结果原数据
     */
    @Field("OcrRecognize")
    private String ocrRecognize;

    /**
     * 识别结果原数据
     */
    @Field("OcrEvaluationOrigin")
    private Object ocrEvaluationOrigin;

    /**
     * 识别返回结果
     */
    @Field("OcrEvaluationResult")
    private Object ocrEvaluationResult;

    /**
     * 耗时（毫秒）
     */
    @Field("Duration")
    private Long duration;

    /**
     * 耗时
     */
    @Field("DurationHuman")
    private String durationHuman;

    /**
     * 识别状态数据
     */
    @Field("StatusHistories")
    private Object statusHistories;

    /**
     * 状态
     */
    @Field("Status")
    private Integer status;

    /**
     * 数据来源(0:其他1:小程序，2:拍照积分一体机)
     */
    @Field("DataSource")
    private Integer dataSource;

    /**
     * 记录创建时间
     */
    @Field("CreatedOn")
    private LocalDateTime createdOn;

    /**
     * 记录更新时间
     */
    @Field("UpdatedOn")
    private LocalDateTime updatedOn;
}