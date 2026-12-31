<template>
    <customLayout>
        <customTable ref="customTab" v-model="searchData" :SearchFun="searchList">
            <template #SearchContent>
                <el-form ref="form" label-width="170px" size="large">
                    <el-row>
                        <el-col :span="8">
                            <el-form-item label="营销方式">
                                <el-select v-model="searchData.type" clearable placeholder="请选择">
                                    <el-option label="周期步数" :value="0">
                                    </el-option>
                                    <el-option label="周期步数+消费" :value="1">
                                    </el-option>
                                </el-select>
                            </el-form-item>
                        </el-col>
                        <el-col :span="8">
                            <el-form-item label="活动状态">
                                <el-select v-model="searchData.status" clearable placeholder="请选择">
                                    <el-option label="下架" :value="0">
                                    </el-option>
                                    <el-option label="上架" :value="1">
                                    </el-option>
                                </el-select>
                            </el-form-item>
                        </el-col>
                    </el-row>
                </el-form>
            </template>

            <template #ActionBtn>
                <el-button plain @click="add()" size="small" type="primary">新增</el-button>
            </template>

            <template #TableContent>
                <el-table-column prop="id" width="80" label="ID"></el-table-column>
                <el-table-column prop="type" label="营销方式">
                    <template slot-scope="{ row }">
                        {{ row.type == 0 ? "周期步数" : "周期步数+消费" }}
                    </template>
                </el-table-column>
                <el-table-column prop="cardNO" label="结束时间">
                    <template slot-scope="{ row }">
                        {{ row.end }}
                    </template>
                </el-table-column>
                <el-table-column prop="cardNO" label="活动状态">
                    <template slot-scope="{ row }">
                        <span :class="'Status' + ((row.status === 1 && row.operationStatus === 1) ? 1 : 0)">·</span>{{
                            ((row.status === 1 && row.operationStatus === 1) ? 1 : 0) ? "上架" : "下架" }}
                    </template>
                </el-table-column>
                <el-table-column prop="startTime" label="启用时间"></el-table-column>
                <el-table-column prop="updator" label="最后操作人"></el-table-column>
                <el-table-column prop="updateTime" label="最后操作时间"></el-table-column>
                <el-table-column label="操作" width="260">
                    <template slot-scope="{ row }">
                        <el-link type="primary" @click="add(row)">查看详情</el-link>
                        <!-- <el-divider direction="vertical"></el-divider>
                        <el-link type="primary" @click="del(row)">删除</el-link>       -->
                        <el-divider direction="vertical"></el-divider>
                        <el-link type="primary" @click="setStartTime(row)">设置启用时间</el-link>
                        <el-divider v-if="row.status === 1" direction="vertical"></el-divider>
                        <el-link type="primary" v-if="(row.status === 1 && row.operationStatus === 0)"
                            @click="changeStatus(row.id, 1)">上架</el-link>
                        <el-link type="primary" v-if="(row.status === 1 && row.operationStatus === 1)"
                            @click="changeStatus(row.id, 0)">下架</el-link>
                    </template>
                </el-table-column>
            </template>
        </customTable>
        <el-dialog title="营销方式" :visible.sync="ShowEditConfig">
            <el-form :model="entity">
                <el-form-item label="营销方式" label-width="200">
                    <br />
                    <el-switch :disabled="showDetail" v-model="entity.type" active-color="#409eff" inactive-color="#17d21c" :active-value="1"
                        :inactive-value="0" active-text="营销方式2" inactive-text="营销方式1">
                    </el-switch>
                </el-form-item>

                <el-form-item label="结束时间" label-width="200">
                    <el-date-picker :disabled="showDetail" v-model="entity.end" value-format="yyyy-MM-dd HH:mm:ss" align="right" type="datetime"
                        placeholder="选择日期">
                    </el-date-picker>
                </el-form-item>

                <el-form-item label="营销规则" label-width="200">
                    <br />
                    <el-link :disabled="showDetail" type="primary" @click="$event => { showEditRule = true; ruleEntity = { isnew: true } }"
                        style="margin-bottom: 8px;">新增</el-link>
                    <el-table :data="entity.skMarketingRuleConfigs" style="width: 100%">
                        <el-table-column prop="ruleId" label="序号" width="180">
                        </el-table-column>
                        <el-table-column prop="steps" label="周期内累计步数" width="180">
                        </el-table-column>
                        <el-table-column v-if="entity.type" prop="amount" label="当日消费（元）" width="180">
                        </el-table-column>
                        <el-table-column prop="frequency" label="获得抽奖机会">
                        </el-table-column>
                        <el-table-column v-if="!showDetail" prop="weights" label="位置顺序">
                            <template slot-scope="{$index }">
                                <el-link type="primary" @click="spliceWeight($index + 1, $index)" :disabled="$index == 0"
                                    style=" margin-bottom: 8px;"><i class="el-icon-top"></i>
                                </el-link>
                                <el-divider direction="vertical"></el-divider>
                                <el-link type="primary"  @click="spliceWeight($index + 1, $index + 2)"
                                    :disabled="$index == entity.skMarketingRuleConfigs.length - 1"
                                    style=" margin-bottom: 8px;"><i class="el-icon-bottom"></i> </el-link>
                            </template>
                        </el-table-column>
                        <el-table-column label="操作">
                            <template slot-scope="{ row,$index }">
                                <el-link type="primary" :disabled="showDetail"
                                    @click="$event => { showEditRule = true; row.isnew = false; ruleEntity = row; }">编辑</el-link>
                                <el-divider direction="vertical"></el-divider>
                                <el-link type="primary" :disabled="showDetail"
                                    @click="entity.skMarketingRuleConfigs.splice($index, 1)">删除</el-link>
                            </template>

                        </el-table-column>
                    </el-table>
                </el-form-item>
                <el-form-item label="奖励配置" label-width="200">
                    <el-link type="primary" :disabled="showDetail" @click="showSelectGame = true">{{ entity.gameModel.gameName || "选择抽奖机会"
                    }}</el-link>
                </el-form-item>
                <el-form-item label="限制规则" label-width="200">
                    <el-row>
                        <el-col :span="24">
                            同一领取规则每天可领取
                            <el-input-number :disabled="showDetail" :min="1" :step="1" :step-strictly="true" v-model="entity.limitDay"
                                :controls="false"></el-input-number>次
                        </el-col>
                    </el-row>
                    <el-row>
                        <el-col :span="24">
                            同一领取规则每周可领取
                            <el-input-number :disabled="showDetail" :min="1" :step="1" :step-strictly="true" v-model="entity.limitWeek"
                                :controls="false"></el-input-number>次
                        </el-col>
                    </el-row>

                </el-form-item>
                <el-form-item label="活动说明" label-width="200">
                    <br />
                    <quill-editor :disabled="showDetail" ref="text" v-model="entity.description" class="myQuillEditor"
                        :height="220"></quill-editor>
                </el-form-item>
            </el-form>
            <div slot="footer" v-if="!entity.id" class="dialog-footer">
                <el-button @click="ShowEditConfig = false">取 消</el-button>
                <el-button type="primary" @click="save">确 定</el-button>
            </div>
            <el-dialog width="600px" title="营销规则" :visible.sync="showEditRule" append-to-body>
                <el-row>
                    <el-col :span="5">
                        <span>周期内累计</span>
                    </el-col>
                    <el-col :span="5">
                        <el-input-number :min="1" :step="1" :step-strictly="true" v-model="ruleEntity.steps"
                            :controls="false"></el-input-number>
                    </el-col>
                    <el-col :offset="1" :span="5">
                        <span>步</span>
                    </el-col>
                </el-row>

                <el-row v-if="entity.type">
                    <el-col :span="5">
                        <span>当日消费</span>
                    </el-col>
                    <el-col :span="5">
                        <el-input-number :min="0.01" v-model="ruleEntity.amount" :controls="false"></el-input-number>
                    </el-col>
                    <el-col :offset="1" :span="5">
                        <span>元</span>
                    </el-col>
                </el-row>

                <el-row>
                    <el-col :span="5">
                        <span>获得</span>
                    </el-col>
                    <el-col :span="5">
                        <el-input-number :min="1" :step="1" :step-strictly="true" v-model="ruleEntity.frequency"
                            :controls="false"></el-input-number>
                    </el-col>
                    <el-col :offset="1" :span="5">
                        <span>次抽奖机会</span>
                    </el-col>
                </el-row>
                <div slot="footer" class="dialog-footer">
                    <el-button @click="showEditRule = false">取 消</el-button>
                    <el-button type="primary" @click="saveEditRule">确 定</el-button>
                </div>
            </el-dialog>
            <select-game :dialogGameInfoVisible="showSelectGame" @gameSelected="gameSelected"
                @gameCancel="showSelectGame = false"></select-game>
        </el-dialog>
        <el-dialog title="设置启用时间" :visible.sync="showSetStartTime">
            <el-form :model="entity">
                <el-form-item label="启用时间" label-width="200">
                    <el-date-picker v-model="entity.startTime" value-format="yyyy-MM-dd HH:mm:ss" align="right"
                        type="datetime" placeholder="选择日期">
                    </el-date-picker>
                </el-form-item>

            </el-form>
            <div slot="footer" class="dialog-footer">
                <el-button @click="showSetStartTime = false">取 消</el-button>
                <el-button type="primary" @click="saveStartTime">确 定</el-button>
            </div>
        </el-dialog>
    </customLayout>
</template>
<script>
import customLayout from "@/components/customLayout"
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";
import QuillEditor from "@/components/QuillEditor";
import selectGame from "@/components/selectGame"

import { mapGetters } from "vuex";
import { sKMarketingActivitiesConfigList, saveSKMarketingActivitiesConfig, delSKMarketingActivitiesConfig, changeStartTime, changeStatus } from "@/api/sklongstreet"

export default {
    components: {
        customTable,
        customLayout,
        customDateTime,
        QuillEditor,
        selectGame
    },
    data() {
        return {
            searchData: {
                begin: null,
                end: null,
                userId: null,
                taskType: null
            },
            ShowEditConfig: false,
            showEditRule: false,
            showSelectGame: false,
            showSetStartTime: false,
            entity: {
                gameModel: {
                    gameName: null
                }
            },
            ruleEntity: {
                amount: 0,
                frequency: 0,
                ruleId: "",
                steps: 0,
                weights: 0
            },
            pickerOptions: {
                shortcuts: [{
                    text: '今天',
                    onClick(picker) {
                        picker.$emit('pick', new Date());
                    }
                }, {
                    text: '昨天',
                    onClick(picker) {
                        const date = new Date();
                        date.setTime(date.getTime() - 3600 * 1000 * 24);
                        picker.$emit('pick', date);
                    }
                }, {
                    text: '一周前',
                    onClick(picker) {
                        const date = new Date();
                        date.setTime(date.getTime() - 3600 * 1000 * 24 * 7);
                        picker.$emit('pick', date);
                    }
                }]
            },
            showDetail: false

        };
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    methods: {
        searchList: sKMarketingActivitiesConfigList,
        add(row) {
            this.ShowEditConfig = true
            this.showDetail = true
            if (!row) {
                this.showDetail = false
                row = {
                    begin: "",
                    description: "",
                    end: "",
                    gameModel: {
                        dailyCleared: true,
                        endTime: "",
                        lotteryID: 0,
                        lotteryName: "",
                        lotteryTime: "",
                        lotteryTypeName: "",
                        starTime: "",
                        url: ""
                    },
                    id: 0,
                    limitDay: 0,
                    limitWeek: 0,
                    skMarketingRuleConfigs: [
                    ],
                    type: 0
                }
            }
            this.entity = row;
        },
        save() {
            this.entity.skMarketingRuleConfigs.forEach((ele, index) => {
                ele.weights = this.entity.skMarketingRuleConfigs.length - index
            })
            saveSKMarketingActivitiesConfig(this.entity).then(res => {
                if (res.d.data) {
                    this.$refs.customTab.getList()
                    this.ShowEditConfig = false
                    this.$message({
                        type: 'success',
                        message: '保存成功!'
                    });
                } else {
                    this.$message({
                        type: 'error',
                        message: res.d.msg
                    });
                }
            })
        },
        saveEditRule() {
            if (this.ruleEntity.isnew) {
                this.entity.skMarketingRuleConfigs.push(this.ruleEntity)
            }
            this.showEditRule = false
        },
        spliceWeight(x, y, istop) {
            this.entity.skMarketingRuleConfigs.splice(x - 1, 1, ...this.entity.skMarketingRuleConfigs.splice(y - 1, 1, this.entity.skMarketingRuleConfigs[x - 1]))
        },
        gameSelected(game) {
            console.info(game)
            this.entity.gameModel = game
            this.showSelectGame = false
        },
        del(row) {
            this.$confirm(`确定删除此营销活动?`, '提示', {
                confirmButtonText: '确定',
                cancelButtonText: '取消',
                type: 'warning'
            }).then(() => {
                delSKMarketingActivitiesConfig({ id: row.id }).then(res => {
                    if (res.d.data) {
                        this.$refs.customTab.getList()
                        this.$message({
                            type: 'success',
                            message: '删除成功!'
                        });
                    } else {
                        this.$message({
                            type: 'error',
                            message: res.d.msg
                        });
                    }
                })
            }).catch(() => {
                this.$message({
                    type: 'info',
                    message: '已取消'
                });
            });
        },
        setStartTime(row) {
            this.entity = row
            this.showSetStartTime = true
        },
        saveStartTime() {
            changeStartTime(this.entity).then(res => {
                if (res.d.data) {
                    this.$refs.customTab.getList()
                    this.showSetStartTime = false
                    this.$message({
                        type: 'success',
                        message: '保存成功!'
                    });
                } else {
                    this.$message({
                        type: 'error',
                        message: res.d.msg
                    });
                }
            })
        },
        changeStatus(id, status) {
            changeStatus({ id: id, status: status }).then(res => {
                if (res.d.data) {
                    this.$refs.customTab.getList()
                    this.showSetStartTime = false
                    this.$message({
                        type: 'success',
                        message: status === 1 ? "上架成功！" : "下架成功！"
                    });
                } else {
                    this.$message({
                        type: 'error',
                        message: res.d.msg
                    });
                }
            })
        }
    }
};
</script>
<style scoped >
.el-row {
    margin-bottom: 6px;

    /* &:last-child {
        margin-bottom: 0;
    } */
}

.Status0 {
    font-size: 29px;
    position: absolute;
    top: 8px;
    left: 0px;
    color: red;
}

.Status1 {
    font-size: 29px;
    position: absolute;
    top: 8px;
    left: 0px;
    color: rgb(30, 240, 117);
}
</style>
