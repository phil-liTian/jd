package com.jd.mallcoo.mall.pojo;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/26 10:13
 */
@Data
@Document(collection = "Maintenance")
public class Maintenance {

    /**
     * 主键
     */
    @Id
    @AutoIncKey(db = DBConsts.SP_MALL, sequenceTable = "_Sequence")
    private long id;

    /**
     * 商场ID
     */
    @Field("MallID")
    private long mallId;

    /**
     * 商场名称
     */
    @Field("MallName")
    private String mallName;

    /**
     * 区域ID值
     */
    @Field("AreaID")
    private long areaId;

    /**
     * 城市
     */
    @Field("City")
    private String city;

    /**
     * 地址
     */
    @Field("Address")
    private String address;

    /**
     * 维保开始时间
     */
    @Field("StartTime")
    private LocalDateTime startTime;
    /**
     * 维保结束时间【非正常续保时间增加都是这个】
     */
    @Field("EndTime")
    private LocalDateTime endTime;

    /**
     * 下一期维保开始时间【正常时:当期结束时间；维保期结束一段时间再续保可以选择续保开始时间】
     * 【当前时间小于等于维保结束时间[EndTime],不让修改这个字段,否则可以修改】
     */
    @Field("NextActualStartTime")
    private LocalDateTime nextActualStartTime;

    /**
     * 结束时间
     */
    @Field("NextActualEndTime")
    private LocalDateTime nextActualEndTime;

    /**
     * 当期实际维保结束时间
     */
    @Field("ActualEndTime")
    private LocalDateTime actualEndTime;

    /**
     * 上线时间
     */
    @Field("OnlineTime")
    private LocalDateTime onlineTime;

    /**
     * 维保周期【手动填写】
     */
    @Field("Period")
    private long period;

    /**
     * 联系人
     */
    @Field("LinkMan")
    private String linkMan;

    /**
     * 联系人手机号
     */
    @Field("Mobile")
    private String mobile;

    /**
     * 联系人邮箱
     */
    @Field("Email")
    private String email;

    /**
     * 项目等级
     */
    @Field("Grade")
    private String grade;

    /**
     * 维保金额
     */
    @Field("Amount")
    private long amount;

    /**
     * 运维人员
     */
    @Field("Maintenancer")
    private String maintenancer;

    /**
     * 运营人员
     */
    @Field("Operator")
    private String operator;

    /**
     * 是否开启紧急延期
     */
    @Field("IsEmergencyDelay")
    private Boolean emergencyDelay;

    /**
     * 是否强制停用
     */
    @Field("IsForcedDisuse")
    private Boolean forcedDisuse;

    /**
     * 维保是否不关联开始时间【false:关联;True:不关联】
     */
    @Field("IsNotRelationStartTime")
    private Boolean notRelationStartTime;

    /**
     * 维保状态 MaintenanceStatusEnum
     */
    @Field("Status")
    private int status;

    /**
     * 备注
     */
    @Field("Desc")
    private String desc;

    /**
     * 合同编号
     */
    @Field("ContractNumber")
    private String contractNumber;

    /**
     * 执行时间【用于执行任务判断】
     */
    @Field("ExecuteTime")
    private long executeTime;

    /**
     * 商场状态 StatusEnum
     */
    @Field("MallStatus")
    private int mallStatus;

    /**
     * 商场类型（1.正式，2.测试）
     */
    @Field("MallType")
    private int mallType;


    /**
     * 记录创建者id
     */
    @Field("CreatorID")
    private long creatorId;

    /**
     * 记录创建者用户名
     */
    @Field("Creator")
    private String creator;

    /**
     * 记录创建时间
     */
    @Field("Createtime")
    private LocalDateTime createTime;

    /**
     * 记录更新者id
     */
    @Field("UpdatorID")
    private long updatorId;

    /**
     * 记录更新者用户名
     */
    @Field("Updator")
    private String updator;

    /**
     * 记录更新时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 构造函数
     */
    private Maintenance() {
        forcedDisuse = false;
        emergencyDelay = false;
        notRelationStartTime = false;//false关联的意思
        setCreateTime(LocalDateTime.now());
        setUpdateTime(LocalDateTime.now());
    }
}
