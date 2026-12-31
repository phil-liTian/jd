<template>
    <div class="app-container">
        <div class="mg-box">
            <!-- title -->
            <div class="mg-tit-bar">
                <h1>{{ $route.meta.title }}</h1>
            </div>
            <div class="mg-con-box">
                <el-form ref="configForm" :rules="rules" :model="config" label-width="200px" size="large">

                    <!-- 有效期类型 -->
                    <el-form-item label="有效期类型：" prop="validType">
                        <el-radio-group v-model="config.validType">
                            <el-radio :label="1">长期优惠</el-radio>
                            <el-radio :label="2">定期优惠</el-radio>
                        </el-radio-group>
                    </el-form-item>

                    <!-- 优惠时间段 -->
                    <el-form-item label="优惠时间段：" v-if="config.validType === 2" prop="startDate">
                        <custom-date-time :useTime="false" ref="custombeginEnd" style="width: 400px;" v-model="config"
                            beginKey="startDate" endKey="endDate"></custom-date-time>
                    </el-form-item>

                    <!-- 可用时间 -->
                    <el-form-item label="可用时间：" prop="partTimeList">
                        <div class="available-time-config">
                            <!-- 星期选择 -->
                            <div class="week-selection">
                                <el-checkbox-group v-model="config.partTimeList">
                                    <el-checkbox :label="1">周一</el-checkbox>
                                    <el-checkbox :label="2">周二</el-checkbox>
                                    <el-checkbox :label="3">周三</el-checkbox>
                                    <el-checkbox :label="4">周四</el-checkbox>
                                    <el-checkbox :label="5">周五</el-checkbox>
                                    <el-checkbox :label="6">周六</el-checkbox>
                                    <el-checkbox :label="7">周日</el-checkbox>
                                </el-checkbox-group>
                            </div>

                            <!-- 设置每日可用时间段 -->
                            <div class="daily-time-config">
                                <el-checkbox v-model="config.enableDailyTimeLimit">设置每日可用时间段</el-checkbox>
                                <el-button type="primary" size="small" @click="showTimeConfigDialog"
                                    v-if="config.enableDailyTimeLimit">配置</el-button>
                                <div class="time-periods-display"
                                    v-if="config.enableDailyTimeLimit && config.dptList && config.dptList.length > 0">
                                    <div class="time-hint-header">每天可使用时间段：</div>
                                    <div class="time-periods">
                                        <span v-for="(period, index) in config.dptList" :key="index"
                                            class="time-period-item">
                                            {{ period.timeBegin }} - {{ period.timeEnd }}
                                        </span>
                                    </div>
                                </div>
                                <div class="time-hint" v-else-if="config.enableDailyTimeLimit">
                                    全天可使用时间段为 00:00:00-23:59:59
                                </div>
                            </div>
                        </div>
                    </el-form-item>

                    <!-- 会员权益配置 -->
                    <el-form-item
                        v-for="(benefit, index) in config.memberLevelBenefitList"
                        :key="benefit.cardTypeID || index"
                        :label="benefit.cardTitle + '会员权益配置：'">
                        <div class="member-benefit-config">
                            <el-switch v-model="benefit.enabled" active-text="启用" inactive-text="禁用">
                            </el-switch>
                            <div v-if="benefit.enabled" class="benefit-details">
                                <div class="benefit-row">
                                    <span class="benefit-label">金额优惠</span>
                                    <el-input-number v-model="benefit.discountAmount" :min="0"
                                        :precision="2" size="small">
                                    </el-input-number>
                                    <span class="unit">元</span>
                                </div>
                                <div class="benefit-row">
                                    <span class="benefit-label">权益获得周期：</span>
                                    <span class="benefit-text">会员每日可获得</span>
                                    <el-input-number v-model="benefit.dailyQuota" :min="1" :max="100" size="small">
                                    </el-input-number>
                                    <span class="benefit-text">份此权益</span>
                                </div>
                                <div class="benefit-row">
                                    <span class="benefit-note">注：未使用权益次日重置，每次可多份使用进行减免；若配置发生修改，仅对修改后查询获取权益的用户生效，已查询权益用户当日仍按原配置校验</span>
                                </div>
                            </div>
                        </div>
                    </el-form-item>

                    <el-form-item>
                        <el-button type="primary" @click="saveConfig">保存配置</el-button>
                        <el-button @click="resetConfig">重置</el-button>
                    </el-form-item>
                </el-form>
            </div>
        </div>

        <!-- 时间配置弹窗 -->
        <el-dialog title="配置每日可用时间段" :visible.sync="timeConfigDialogVisible" width="600px">
            <div class="time-config-content">
                <div class="time-periods-list">
                    <div v-for="(period, index) in tempTimePeriods" :key="index" class="time-period-row">
                        <el-time-picker v-model="period.timeBegin" format="HH:mm:ss" value-format="HH:mm:ss"
                            placeholder="开始时间" class="time-picker">
                        </el-time-picker>
                        <span class="time-separator">至</span>
                        <el-time-picker v-model="period.timeEnd" format="HH:mm:ss" value-format="HH:mm:ss"
                            placeholder="结束时间" class="time-picker">
                        </el-time-picker>
                        <el-button type="danger" size="small" icon="el-icon-delete" @click="removeTimePeriod(index)"
                            :disabled="tempTimePeriods.length <= 1">
                            删除
                        </el-button>
                    </div>
                </div>
                <div class="add-period-section">
                    <el-button type="primary" size="small" icon="el-icon-plus" @click="addTimePeriod">
                        添加时间段
                    </el-button>
                </div>
            </div>
            <div slot="footer" class="dialog-footer">
                <el-button @click="cancelTimeConfig">取 消</el-button>
                <el-button type="primary" @click="confirmTimeConfig">确 定</el-button>
            </div>
        </el-dialog>
    </div>
</template>

<script>
import { GetParkPromotionConfig, UpdateParkPromotionConfig } from "@/api/yishidan-api";
import customDateTime from "@/components/customDateTimeV2";

export default {
    components: {
        customDateTime
    },
    name: "ParkingBenefitConfig",
    data() {
        return {
            config: {
                // 有效期类型
                validType: null, // effective: 有效期类型, 1: 长期优惠, 2: 定期优惠
                startDate: "", // 优惠开始日期
                endDate: "", // 优惠结束日期
                partTimeList:[], // 可用星期数组，格式：[1,2,3]，1-周一，2-周二，...,7-周日
                // 可用时间配置
                dptList: [], // 时间段数组，格式：[{timeBegin:"02:30:00", timeEnd:"10:30:00"}]
                enableDailyTimeLimit: false,
                // 会员权益配置列表
                memberLevelBenefitList: []
            },
            originalConfig: {},

            // 时间配置弹窗
            timeConfigDialogVisible: false,
            tempTimePeriods: [],
            rules: {
                validType: [{ required: true, message: "请选择有效期类型", trigger: "blur" }],
                startDate: [{ required: true, message: "请选择优惠时段", trigger: "blur" }],
                partTimeList: [{ required: true, message: "请选择可用时间", trigger: "blur" }]
            }
        };
    },
    methods: {
        getConfig() {
            GetParkPromotionConfig({}).then(res => {
                if (res.m == 1) {
                    if (res.d.bizCode == 1 && res.d.data) {
                        // 合并配置数据，保持默认值
                        this.config = { ...this.config, ...res.d.data };
                        this.originalConfig = JSON.parse(JSON.stringify(this.config));
                    }
                } else {
                    this.$message.error(res.e);
                }
            });
        },

        saveConfig() {
            // 数据验证
            if (this.config.validType == 2 && ( this.config.startDate == null || this.config.endDate == null)) {
                this.$message.error("请选择优惠时间段");
                return;
            }

            if (!this.config.partTimeList || this.config.partTimeList.length === 0) {
                this.$message.error("请至少选择一个可用星期");
                return;
            }

            UpdateParkPromotionConfig(this.config).then(res => {
                if (res.m == 1) {
                    if (res.d.bizCode == 1) {
                        this.$message.success("配置保存成功");
                        // 重新获取配置数据而不是刷新整个页面
                        this.getConfig();
                    } else {
                        this.$message.error(res.d.msg || "配置保存失败");
                    }
                } else {
                    this.$message.error(res.e);
                }
            });
        },

        resetConfig() {
            this.config = JSON.parse(JSON.stringify(this.originalConfig));
            this.$message.info("已重置为上次保存的配置");
        },

        showTimeConfigDialog() {
            // 初始化临时时间段数组
            if (this.config.dptList && this.config.dptList.length > 0) {
                this.tempTimePeriods = JSON.parse(JSON.stringify(this.config.dptList));
            } else {
                this.tempTimePeriods = [{ timeBegin: "09:00:00", timeEnd: "18:00:00" }];
            }
            this.timeConfigDialogVisible = true;
        },

        addTimePeriod() {
            this.tempTimePeriods.push({ timeBegin: "09:00:00", timeEnd: "18:00:00" });
        },

        removeTimePeriod(index) {
            if (this.tempTimePeriods.length > 1) {
                this.tempTimePeriods.splice(index, 1);
            }
        },

        cancelTimeConfig() {
            this.timeConfigDialogVisible = false;
        },

        confirmTimeConfig() {
            // 验证时间段
            for (let i = 0; i < this.tempTimePeriods.length; i++) {
                const period = this.tempTimePeriods[i];
                if (!period.timeBegin || !period.timeEnd) {
                    this.$message.error(`第${i + 1}个时间段不能为空`);
                    return;
                }
                if (period.timeBegin >= period.timeEnd) {
                    this.$message.error(`第${i + 1}个时间段的开始时间必须小于结束时间`);
                    return;
                }
            }

            // 检查时间段是否重叠
            for (let i = 0; i < this.tempTimePeriods.length; i++) {
                for (let j = i + 1; j < this.tempTimePeriods.length; j++) {
                    const period1 = this.tempTimePeriods[i];
                    const period2 = this.tempTimePeriods[j];
                    if (this.isTimeOverlap(period1, period2)) {
                        this.$message.error(`第${i + 1}个和第${j + 1}个时间段存在重叠`);
                        return;
                    }
                }
            }

            // 按开始时间排序
            this.tempTimePeriods.sort((a, b) => a.timeBegin.localeCompare(b.timeBegin));

            this.config.dptList = JSON.parse(JSON.stringify(this.tempTimePeriods));
            this.timeConfigDialogVisible = false;
            // this.$message.success("时间配置已更新");
        },

        isTimeOverlap(period1, period2) {
            return period1.timeBegin < period2.timeEnd && period2.timeBegin < period1.timeEnd;
        }
    },

    mounted() {
        this.getConfig();
    }
};
</script>

<style scoped>
.unit {
    margin-left: 10px;
    color: #909399;
}

.available-time-config {
    width: 100%;
}

.week-selection {
    margin-bottom: 15px;
}

.week-selection .el-checkbox {
    margin-right: 15px;
}

.daily-time-config {
    display: flex;
    align-items: flex-start;
    flex-direction: column;
    gap: 10px;
}

.time-periods-display {
    margin-top: 10px;
    padding: 10px;
    background-color: #f5f7fa;
    border-radius: 4px;
    border: 1px solid #e4e7ed;
}

.time-hint-header {
    font-weight: 500;
    color: #606266;
    margin-bottom: 8px;
}

.time-periods {
    display: flex;
    flex-wrap: wrap;
    gap: 8px;
}

.time-period-item {
    display: inline-block;
    padding: 4px 8px;
    background-color: #4b8ed1;
    color: white;
    border-radius: 4px;
    font-size: 15px;
}

.time-hint {
    color: #909399;
    font-size: 12px;
    margin-top: 5px;
}

.time-config-content {
    max-height: 400px;
    overflow-y: auto;
}

.time-periods-list {
    margin-bottom: 20px;
}

.time-period-row {
    display: flex;
    align-items: center;
    gap: 10px;
    margin-bottom: 15px;
    padding: 10px;
    background-color: #f8f9fa;
    border-radius: 4px;
    border: 1px solid #e9ecef;
}

.time-picker {
    width: 140px;
}

.time-separator {
    color: #606266;
    font-weight: 500;
}

.add-period-section {
    text-align: center;
    padding: 10px;
    border-top: 1px dashed #dcdfe6;
}

.member-benefit-config {
    width: 100%;
}

.benefit-details {
    margin-top: 15px;
    padding: 15px;
    background-color: #f8f9fa;
    border-radius: 4px;
}

.benefit-row {
    display: flex;
    align-items: center;
    margin-bottom: 10px;
    gap: 8px;
}

.benefit-row:last-child {
    margin-bottom: 0;
}

.benefit-label {
    font-weight: 500;
    color: #333;
}

.benefit-text {
    color: #666;
}

.benefit-note {
    color: #909399;
    font-size: 12px;
    margin-left: 10px;
}

.el-input-number {
    width: 120px;
}

.dialog-footer {
    text-align: right;
}

/* 响应式布局 */
@media (max-width: 768px) {
    .benefit-row {
        flex-wrap: wrap;
    }

    .daily-time-config {
        flex-direction: column;
        align-items: flex-start;
    }
}
</style>