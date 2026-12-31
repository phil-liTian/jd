package com.jd.mallcoo.crm.contract.request;

import com.baomidou.mybatisplus.annotation.TableField;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.ArrayList;
import java.util.List;

/**
 * @author zzc
 * 会员更新请求
 */
@ApiModel(value = "会员更新请求")
public class UpdateMemberRequest {

    public UpdateMemberRequest() {
        this.tagIdList = new ArrayList<>();
    }

    /**
     * 项目Id
     */
    @ApiModelProperty(value = "项目Id")
    public long projectId;
    /**
     * 会员Id
     */
    @ApiModelProperty(value = "会员Id")
    public long userId;

    /**
     * 用户外部编号
     */
    @ApiModelProperty(value = "用户外部编号")
    public String userRefId;

    /**
     * 用户信息
     */
    @ApiModelProperty(value = "用户信息")
    public String userInfo;

    /**
     * openId
     */
    @ApiModelProperty(value = "openId")
    public String openId;
    /**
     * 平台类型
     */
    @ApiModelProperty(value = "平台类型")
    public int snsType;
    /**
     * 卡样类型ID
     */
    @ApiModelProperty(value = "卡样类型ID")
    public Long memberCardConfigId;
    /**
     * 会员标签ID
     */
    @ApiModelProperty(value = "会员标签ID")
    public List<Long> tagIdList;
    /**
     * 状态
     */
    @ApiModelProperty(value = "状态")
    public Integer status;
    /**
     * 修改状态备注
     */
    @ApiModelProperty(value = "修改状态备注")
    public String remark;
    /**
     * 修改等级备注
     */
    @ApiModelProperty(value = "修改等级备注")
    public String gradeRecordRemark;
    /**
     * 升降级变更类型：1代表自动升降级，2代表手工调整
     */
    @ApiModelProperty(value = "升降级变更类型：1代表自动升降级，2代表手工调整")
    public int gradeChangeType;

    /**
     * 操作人id
     */
    @ApiModelProperty(value = "操作人id")
    public long operateId;

    /**
     * 操作人姓名
     */
    @ApiModelProperty(value = "操作人姓名")
    public String operator;

    /**
     * 变更来源
     */
    @ApiModelProperty(value = "变更来源")
    public Integer modifySource;

    /**
     * 修改等级业务类型：1-传统升降级，2-成长值，3-MP后台，4-CRM后台，5-开放平台，6-接口，7-其他
     */
    @ApiModelProperty("修改等级业务类型：1-传统升降级，2-成长值，3-MP后台，4-CRM后台，5-开放平台，6-接口，7-其他")
    public Integer businessType;

    /**
     * 业务名称：自动升级：积分、消费、成长值，当为手动调整的时候则有：MP后台、CRM后台、开放平台，无法归类的为：其他，业务名称可自定义
     */
    @ApiModelProperty("业务名称：自动升级：积分、消费、成长值，当为手动调整的时候则有：MP后台、CRM后台、开放平台，无法归类的为：其他，业务名称可自定义")
    public String businessName;

    /**
     * 业务参数：变更方式为自动升降且变更类型为升级时，记录为内部订单id即RefId,非自动升降的均由业务自行传参，非必填
     */
    @ApiModelProperty("业务参数：变更方式为自动升降且变更类型为升级时，记录为内部订单id即RefId,非自动升降的均由业务自行传参，非必填")
    public String businessParameter;
}
