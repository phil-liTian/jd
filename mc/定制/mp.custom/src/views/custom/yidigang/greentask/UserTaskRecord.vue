<template>
    <customLayout>
        <customTable downloadUrl="/YiDiGangMp/DownloadGetUserTaskRecorde" ref="customTab" v-model="searchData"
            :SearchFun="queryList">
            <template #SearchContent>
                <el-form ref="form" label-width="170px" size="large">
                    <el-row>
                        <el-col :span="8">
                            <el-form-item label="任务名称">
                                <el-input placeholder="任务名称" v-model="searchData.taskName" clearable></el-input>
                            </el-form-item>
                        </el-col>
                        <el-col :span="8">
                            <el-form-item label="任务类型">
                                <el-select v-model="searchData.taskType" style="width: 100%" clearable
                                    placeholder="请选择">
                                    <el-option v-for="item in taskType.filter(x => x.id >= 1 && x.id <= 6)" :key="item.id"
                                        :label="item.name" :value="item.id">
                                    </el-option>
                                </el-select>
                            </el-form-item>
                        </el-col>
                        <el-col :span="8">
                            <el-form-item label="任务状态">
                                <el-select v-model="searchData.status" style="width: 100%" clearable placeholder="请选择">
                                    <el-option v-for="item in StatusList" :key="item.id" :label="item.txt"
                                        :value="item.id">
                                    </el-option>
                                </el-select>
                            </el-form-item>
                        </el-col>
                    </el-row>
                    <el-row>
                        <el-col :span="8">
                            <el-form-item label="会员手机号">
                                <el-input placeholder="会员手机号" v-model="searchData.mobile" clearable></el-input>
                            </el-form-item>
                        </el-col>
                        <el-col :span="8">
                            <el-form-item label="会员卡号">
                                <el-input placeholder="会员卡号" v-model="searchData.cardNo" clearable></el-input>
                            </el-form-item>
                        </el-col>
                        <el-col :span="8">
                            <el-form-item label="领取时间">
                                <custom-date-time ref="orderTime" v-model="searchData" beginKey="begin"
                                    endKey="end"></custom-date-time>
                            </el-form-item>
                        </el-col>
                    </el-row>
                </el-form>
            </template>

            <template #TableContent>
                <el-table-column prop="id" label="id"></el-table-column>
                <el-table-column prop="userId" label="用户id"></el-table-column>
                <el-table-column prop="cardNo" label="会员卡号"></el-table-column>
                <el-table-column prop="mobile" label="手机号"></el-table-column>
                <el-table-column prop="taskId" label="任务id"></el-table-column>
                <el-table-column prop="taskName" label="任务名称"></el-table-column>
                <el-table-column prop="taskName" label="任务类型">
                    <template slot-scope="{ row }"> {{ row.taskType | task_type }} </template></el-table-column>
                <el-table-column prop="status" label="完成状态">
                    <template slot-scope="{ row }"> {{ row.status | Status }} </template>
                </el-table-column>
                <el-table-column prop="completionTime" label="完成时间"></el-table-column>
            </template>
        </customTable>

    </customLayout>
</template>

<script>
import customLayout from "@/components/customLayout";
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";
import {
    getUserTaskRecord
} from "@/api/yidifangCompany";

import {
    mapGetters
} from "vuex";
import taskType from "./taskType.json";
var StatusList = [{
    id: 0,
    txt: "未开始"
},
{
    id: 1,
    txt: "进行中"
},
{
    id: 2,
    txt: "已完成"
},
]

export default {
    components: {
        customTable,
        customLayout,
        customDateTime
    },
    mounted: function () { },
    data() {
        return {
            searchData: {
                mobile: null,
                cardNo: null,
                userId: null,
                taskName: null,
                taskType: null,
                status: null,
                begin: null,
                end: null
            },
            taskType: taskType,
            StatusList: StatusList
        };
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    methods: {
        queryList: getUserTaskRecord,
    },
    filters: {
        task_type(value) {
            let temp = taskType.find(x => x.id == value);
            if (temp) {
                return temp.name;
            }
            return "";
        },
        Status(value) {
            let temp = StatusList.find(x => x.id == value)
            if (temp) {
                return temp.txt
            }
            return ""
        }
    }
};
</script>

<style scoped></style>
