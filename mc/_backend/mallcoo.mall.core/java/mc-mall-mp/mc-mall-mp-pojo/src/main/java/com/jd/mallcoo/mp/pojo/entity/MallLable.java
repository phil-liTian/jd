package com.jd.mallcoo.mp.pojo.entity;

import com.jd.mallcoo.mp.common.entity.IAutoIncr;

import com.jd.mallcoo.mp.common.enums.Status;
import lombok.Data;
import org.springframework.data.annotation.Id;
import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 商场标签
 */
@Data
@Document(collection = "MallLable")
public class MallLable implements IAutoIncr<Long> {

    /**
     * 自增主键
     */
    @Id
    @AutoIncKey
    private Long id;
    /**
     * 获取ID
     *
     * @return ID
     */
    @Override
    public Long getId() {
        return id;
    }

    /**
     * 设置ID
     *
     * @param id ID
     */
    @Override
    public void setId(Long id) {
        this.id = id;
    }


    /**
     * 商场ID
     */
    @Field("MallID")
    private Long mallID;

    /**
     * 标签名称
     */
    @Field("LableName")
    private String lableName;

    /**
     * 添加时间
     */
    @Field("CreateTime")
    private LocalDateTime createTime;

    /**
     * 修改时间 - 删除时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 操作人ID
     */
    @Field("UpdatorID")
    private Long updatorID;

    /**
     * 状态
     */
    @Field("Status")
    private Integer status;

    public MallLable() {
        this.status = Status.Normal.getCode();
    }
}
