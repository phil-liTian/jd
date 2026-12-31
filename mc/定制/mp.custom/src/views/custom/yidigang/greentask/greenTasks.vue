<template>
<customLayout>
    <customTable ref="customTab" v-model="searchData" :SearchFun="queryList">
        <template #SearchContent>
            <el-form ref="form" label-width="170px" size="large">
                <el-row>
                    <el-col :span="8">
                        <el-form-item label="任务名称">
                            <el-input placeholder="任务名称" v-model="searchData.name" clearable></el-input>
                        </el-form-item>
                    </el-col>
                    <el-col :span="8">
                        <el-form-item label="任务类型">
                            <el-select v-model="searchData.taskType" style="width: 100%" clearable placeholder="请选择">
                                <el-option v-for="item in taskType.filter(x => (x.id >= 1 && x.id <= 6)||x.id>=100)" :key="item.id" :label="item.name" :value="item.id">
                                </el-option>
                            </el-select>
                        </el-form-item>
                    </el-col>
                </el-row>
            </el-form>
        </template>
        <template #ActionBtn>
            <el-button plain size="small" @click="edit()" type="primary">添加任务</el-button>
            <el-button plain size="small" @click="globalConfigEdit()" type="primary">全局配置</el-button>
            <el-button plain size="small" @click="goTo('/a/custom/yidigang/greenValueRecord')" type="primary">绿意值明细</el-button>
            <el-button plain size="small" @click="goTo('/a/custom/yidigang/UserGreenValue')" type="primary">用户绿意值</el-button>
            <el-button plain size="small" @click="goTo('/a/custom/yidigang/UserTaskRecord')" type="primary">用户任务完成情况</el-button>
        </template>

        <template #TableContent>
            <el-table-column prop="id" label="id"></el-table-column>
            <el-table-column prop="name" label="任务类型">
                <template slot-scope="{ row }"> {{ row.taskType | task_type }} </template>
            </el-table-column>
            <el-table-column prop="name" label="任务名称"></el-table-column>
            <el-table-column prop="begin" label="开始时间"></el-table-column>
            <el-table-column prop="end" label="结束时间"></el-table-column>

            <el-table-column prop="bizStatus" label="状态">
                <template slot-scope="{ row }">
                    {{ row.bizStatus ? "启用" : "禁用" }}
                </template>
            </el-table-column>
            <el-table-column prop="operation" label="操作">
                <template slot-scope="{ row }">
                    <el-button type="text" size="small" @click="edit(row, true)">查看</el-button>
                    <el-button v-if="row.bizStatus == 0" type="text" size="small" @click="edit(row)">编辑</el-button>
                    <el-button type="text" size="small" @click="changeStaut(row.id, row.bizStatus == 1 ? 0 : 1)">
                        {{ row.bizStatus == 1 ? "禁用" : "启用" }}</el-button>
                    <el-button v-if="row.taskType == 5" type="text" size="small" @click="exportPoint(row.id)">导出打卡点</el-button>
                </template>
            </el-table-column>
        </template>
    </customTable>

    <el-dialog @open="globalConfigOpen" :visible.sync="globalConfig.show" width="40%" title="全局配置">
        <el-form label-position="right" :model="globalConfig.data">
            <el-form-item v-if="checkPermission('YDG_globalConfig_amountRatios')" label="绿意值兑换金额比例:" label-width="200px">
                <el-input type="number" v-model="globalConfig.data.amountRatios" autocomplete="off" style="width: 70%">
                </el-input>
                <span>兑换1元</span>
            </el-form-item>
            <el-form-item label="绿意值兑换积分比例:" label-width="200px">
                <el-input type="number" v-model="globalConfig.data.bounsRatios" autocomplete="off" style="width: 70%">
                </el-input>
                <span>兑换1积分</span>
            </el-form-item>
            <el-form-item label="兑换门槛:" label-width="200px">
                <el-input type="number" v-model="globalConfig.data.leastGreenValue" autocomplete="off" style="width: 70%">
                </el-input>
                <span>绿意值</span>
            </el-form-item>
            <el-form-item label="每日兑换上限:" label-width="200px">
                <el-input type="number" v-model="globalConfig.data.maxBounsDay" autocomplete="off" style="width: 70%">
                </el-input>
                <span>积分</span>
            </el-form-item>
            <el-form-item label="每日兑换次数上限:" label-width="200px">
                <el-input type="number" v-model="globalConfig.data.maxTimesDay" autocomplete="off" style="width: 70%">
                </el-input>
                <span>次</span>
            </el-form-item>
            <el-form-item label="完成任意任务赠送勋章:" label-width="200px">
                <el-select v-model="globalConfig.data.medalId" style="width: 70%" clearable placeholder="请选择">
                    <el-option v-for="item in globalConfig.MedalList" :key="item.id" :label="item.name" :value="item.id">
                    </el-option>
                </el-select>
            </el-form-item>
            <el-form-item label="每日完成5个任务赠送:" label-width="200px">
                <el-input type="number" v-model="globalConfig.data.taskFDayGreenValue" autocomplete="off" style="width: 70%">
                </el-input>
                <span>绿意值</span>
            </el-form-item>
            <el-form-item label="未领取绿意值保留:" label-width="200px">
                <el-input type="number" v-model="globalConfig.data.daysLapsed" autocomplete="off" style="width: 70%">
                </el-input>
                <span>天</span>
            </el-form-item>
        </el-form>
        <span slot="footer" class="dialog-footer">
            <el-button type="primary" @click="saveGlobalConfig()">确认</el-button>
            <el-button @click="globalConfig.show = false">取消</el-button>
        </span>
    </el-dialog>
</customLayout>
</template>

<script>
import customLayout from "@/components/customLayout";
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";
import {
    SaveGlobalGreenValue,
    getGlobalGreenValue,
    greenTasks,
    changeStatus
} from "@/api/yidifangCompany";
import {
    getMedalListByMallID
} from "@/api/common";

import {
    mapGetters
} from "vuex";
import taskType from "./taskType.json";

export default {
    components: {
        customTable,
        customDateTime,
        customLayout
    },
    mounted: function () {
        getMedalListByMallID({}).then(res => {
            this.globalConfig.MedalList = res.d;
        });
    },
    data() {
        return {
            searchData: {
                name: null,
                taskType: null
            },
            globalConfig: {
                show: false,
                MedalList: [],
                data: {
                    id: 0,
                    amountRatios: null,
                    bounsRatios: null,
                    leastGreenValue: null,
                    maxBounsDay: null,
                    maxTimesDay: null,
                    medalId: null,
                    medalName: null,
                    taskFDayGreenValue: null,
                    daysLapsed: null
                }
            },
            taskType: taskType
        };
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    methods: {
        queryList: greenTasks,
        changeStaut(id, status) {
            changeStatus({
                id: id,
                status: status
            }).then(res => {
                if (res.d.data) {
                    this.$refs.customTab.getList();
                }
            });
        },
        globalConfigEdit() {
            this.globalConfig.show = true;
        },
        globalConfigOpen() {
            getGlobalGreenValue({}).then(res => {
                this.globalConfig.data = res.d.data;
            });
        },
        saveGlobalConfig() {
            if (this.globalConfig.data.medalId) {
                let medal = this.globalConfig.MedalList.find(x => x.id == this.globalConfig.data.medalId);
                if (medal) {
                    this.globalConfig.data.medalName = medal.name;
                }
            }
            SaveGlobalGreenValue(this.globalConfig.data).then(res => {
                if (res.d.data) {
                    this.$message.success("保存成功");
                    this.globalConfig.show = false;
                } else {
                    this.$message.error(res.e || res.d.msg);
                }
            });
        },
        edit(row, isLook) {
            let id = 0;
            if (row) {
                id = row.id;
            }
            let query = {
                mallId: this.mallId,
                id: id,
                isLook: isLook
            };
            this.$router.push({
                path: "/a/custom/yidigang/greenTaskUpdate",
                query
            });
        },
        exportPoint(id) {
            window.open(
                `${process.env.VUE_APP_CustomV3}/YiDiGangMp/downloadPoint?id=${id}&MallID=${this.mallId}`,
                "_blank"
            );
        },
        goTo(path) {
            const routeData = this.$router.resolve({
                path: path
            });
            window.open(`${routeData.href}?mallId=${this.mallId}`, "_blank");
        }
    },
    filters: {
        task_type(value) {
            return taskType.find(x => x.id == value).name;
        }
    }
};
</script>

<style scoped>
.upload-demo {
    display: inline-block;
    margin: 0 10px;
}
</style>
