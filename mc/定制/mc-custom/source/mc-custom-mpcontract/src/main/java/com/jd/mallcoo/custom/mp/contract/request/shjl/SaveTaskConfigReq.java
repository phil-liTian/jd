package com.jd.mallcoo.custom.mp.contract.request.shjl;

import com.jd.mallcoo.custom.common.enums.SHJLEnum;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.common.jsonDto.shjl.OnlineRetailersConfig;
import com.jd.mallcoo.custom.common.jsonDto.shjl.RegCardOrBonusPointsConfig;
import io.swagger.annotations.ApiModelProperty;
import org.apache.commons.lang3.StringUtils;
import org.springframework.util.CollectionUtils;

import java.util.List;

/**
 * @Autor： ygm
 * @date： 2022/2/24
 * @description：
 */
public class SaveTaskConfigReq extends BaseMallIDRequest {

    /**
     * 任务名称类型
     */
    @ApiModelProperty(value = "任务名称类型")
    private Integer taskNameType;

    /**
     * 任务名称
     */
    @ApiModelProperty(value = "任务名称")
    private String taskName;

    /**
     * 注册开卡/消费积分基础信息
     */
    @ApiModelProperty(value = "注册开卡/消费积分基础信息")
    private RegCardOrBonusPointsConfig regCardOrBonusPointsConfig;

    @ApiModelProperty(value = "电商基础信息")
    private OnlineRetailersConfig onlineRetailersConfig;

    /**
     * 任务周期开始时间
     */
    @ApiModelProperty(value = "任务周期开始时间")
    private String taskStartTime;

    /**
     * 任务周期结束时间
     */
    @ApiModelProperty(value = "任务周期结束时间")
    private String taskEndTime;

    /**
     * 任务审核周期 每月几号
     */
    @ApiModelProperty(value = "任务审核周期")
    private Integer examineMonthDay;

    /**
     * 参与商家
     */
    @ApiModelProperty(value = "参与商家")
    private List<Long> storeIds;

    /**
     * 推广话术设置
     */
    @ApiModelProperty(value = "推广话术设置")
    private String spreadSpeech;

    /**
     * 任务步骤说明
     */
    @ApiModelProperty(value = "任务步骤说明")
    private String taskStep;

    /**
     * 推广海报底图
     */
    @ApiModelProperty(value = "推广海报底图")
    private String posterUrl;

    @Override
    public String validate() {
        if (getMallID() == null) {
            throw new BizException(-1, "商场ID不能为空");
        }
        if (taskNameType == null) {
            throw new BizException(-1, "商户名称不能为空");
        }
        if (SHJLEnum.SHJLTaskNameEnum.REGISTER_OPENCARD.getType() == taskNameType
                || SHJLEnum.SHJLTaskNameEnum.CONSUMPTION_POINTS.getType() == taskNameType) {
            if (regCardOrBonusPointsConfig == null){
                throw new BizException(-1, "基础信息不能为空");
            }
            if (CollectionUtils.isEmpty(regCardOrBonusPointsConfig.getRewardType())) {
                throw new BizException(-1, "奖励条件不能为空");
            }
            if (regCardOrBonusPointsConfig.getTaskPrice() == null) {
                throw new BizException(-1, "任务单价不能为空");
            }
            if (regCardOrBonusPointsConfig.getTaskQuota() == null) {
                throw new BizException(-1, "任务额度不能为空");
            }
            if (regCardOrBonusPointsConfig.getTaskTotalPrice() == null) {
                throw new BizException(-1, "任务预算不能为空");
            }
        }
        if (SHJLEnum.SHJLTaskNameEnum.ONLINE_RETAILERS.getType() == taskNameType) {
            if (onlineRetailersConfig == null) {
                throw new BizException(-1, "基础信息不能为空");
            }
            if (CollectionUtils.isEmpty(onlineRetailersConfig.getRewardType())) {
                throw new BizException(-1, "奖励条件不能为空");
            }
            if (onlineRetailersConfig.getRewardWay() == null) {
                throw new BizException(-1, "奖励方式不能为空");
            }
            if (onlineRetailersConfig.getOnlineProductInfo() == null
                    || onlineRetailersConfig.getOnlineProductInfo().getProductId() == null) {
                throw new BizException(-1, "奖励商品信息或者商品ID不能为空");
            }
            if (SHJLEnum.SHJLReWardWayEnum.FIXED_AMOUNT_REWARD.getType() == onlineRetailersConfig.getRewardWay().get(0)) {
                if (onlineRetailersConfig.getTaskPrice() == null) {
                    throw new BizException(-1, "任务单价不能为空");
                }
                if (onlineRetailersConfig.getTaskQuota() == null) {
                    throw new BizException(-1, "任务额度不能为空");
                }
                if (onlineRetailersConfig.getTaskTotalPrice() == null) {
                    throw new BizException(-1, "任务预算不能为空");
                }
            }
            if (SHJLEnum.SHJLReWardWayEnum.SALES_SHARE.getType() == onlineRetailersConfig.getRewardWay().get(0)) {
                if (onlineRetailersConfig.getRewardDivide() == null) {
                    throw new BizException(-1, "分成比例不能为空");
                }
                if (onlineRetailersConfig.getTaskTotalPriceType() == null) {
                    throw new BizException(-1, "任务预算类型不能为空");
                }
                if (SHJLEnum.SHJLOnlineRetailersBudgetEnum.LIMITED.getType() == onlineRetailersConfig.getTaskTotalPriceType().get(0)
                        && onlineRetailersConfig.getTaskTotalPrice() == null) {
                    throw new BizException(-1, "预算上限不能为空");
                }
            }
        }
        if (StringUtils.isBlank(taskStartTime)) {
            throw new BizException(-1, "任务周期开始时间不能为空");
        }
        if (StringUtils.isBlank(taskEndTime)) {
            throw new BizException(-1, "任务周期结束时间不能为空");
        }
        if (examineMonthDay == null) {
            throw new BizException(-1, "任务审核时间不能为空");
        }
        if (StringUtils.isBlank(spreadSpeech)) {
            throw new BizException(-1, "推广话术设置不能为空");
        }
        if (spreadSpeech.length() > 300) {
            throw new BizException(-1, "推广话术设置不能大于300字");
        }
        if (StringUtils.isBlank(taskStep)) {
            throw new BizException(-1, "任务步骤说明不能为空");
        }
        if (taskStep.length() > 700) {
            throw new BizException(-1, "任务步骤说明不能大于700字");
        }
        /*if (StringUtils.isBlank(posterUrl)) {
            throw new BizException(-1, "推广海报不能为空");
        }*/
        return null;
    }

    public OnlineRetailersConfig getOnlineRetailersConfigReq() {
        return onlineRetailersConfig;
    }

    public void setOnlineRetailersConfigReq(OnlineRetailersConfig onlineRetailersConfig) {
        this.onlineRetailersConfig = onlineRetailersConfig;
    }

    public Integer getTaskNameType() {
        return taskNameType;
    }

    public void setTaskNameType(Integer taskNameType) {
        this.taskNameType = taskNameType;
    }

    public String getTaskName() {
        return taskName;
    }

    public void setTaskName(String taskName) {
        this.taskName = taskName;
    }

    public RegCardOrBonusPointsConfig getRegCardOrBonusPointsConfigReq() {
        return regCardOrBonusPointsConfig;
    }

    public void setRegCardOrBonusPointsConfigReq(RegCardOrBonusPointsConfig regCardOrBonusPointsConfig) {
        this.regCardOrBonusPointsConfig = regCardOrBonusPointsConfig;
    }

    public RegCardOrBonusPointsConfig getRegCardOrBonusPointsConfig() {
        return regCardOrBonusPointsConfig;
    }

    public void setRegCardOrBonusPointsConfig(RegCardOrBonusPointsConfig regCardOrBonusPointsConfig) {
        this.regCardOrBonusPointsConfig = regCardOrBonusPointsConfig;
    }

    public OnlineRetailersConfig getOnlineRetailersConfig() {
        return onlineRetailersConfig;
    }

    public void setOnlineRetailersConfig(OnlineRetailersConfig onlineRetailersConfig) {
        this.onlineRetailersConfig = onlineRetailersConfig;
    }

    public String getTaskStartTime() {
        return taskStartTime;
    }

    public void setTaskStartTime(String taskStartTime) {
        this.taskStartTime = taskStartTime;
    }

    public String getTaskEndTime() {
        return taskEndTime;
    }

    public void setTaskEndTime(String taskEndTime) {
        this.taskEndTime = taskEndTime;
    }

    public Integer getExamineMonthDay() {
        return examineMonthDay;
    }

    public void setExamineMonthDay(Integer examineMonthDay) {
        this.examineMonthDay = examineMonthDay;
    }

    public List<Long> getStoreIds() {
        return storeIds;
    }

    public void setStoreIds(List<Long> storeIds) {
        this.storeIds = storeIds;
    }

    public String getSpreadSpeech() {
        return spreadSpeech;
    }

    public void setSpreadSpeech(String spreadSpeech) {
        this.spreadSpeech = spreadSpeech;
    }

    public String getTaskStep() {
        return taskStep;
    }

    public void setTaskStep(String taskStep) {
        this.taskStep = taskStep;
    }

    public String getPosterUrl() {
        return posterUrl;
    }

    public void setPosterUrl(String posterUrl) {
        this.posterUrl = posterUrl;
    }
}
