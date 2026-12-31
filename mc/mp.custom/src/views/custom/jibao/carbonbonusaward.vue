<template>
    <customLayout>
        <customTable ref="customTab" downloadUrl="/jibao/exportCarbonBonusAwardResult" v-model="searchData" :SearchFun="searchList">
            <template #SearchContent>
                <el-form ref="form" label-width="170px" size="large">
                    <el-row>
                        <el-col :span="8">
                            <el-form-item label="用户id">
                                <el-input v-model="searchData.userId" placeholder="用户id"></el-input>
                            </el-form-item>
                        </el-col>
                        <el-col :span="8">
                            <el-form-item label="任务类型">
                                <el-select style="width:100%" clearable v-model="searchData.taskType" placeholder="请选择">
                                    <el-option label="微信步数" :value="1"></el-option>
                                    <el-option label="新能源消费" :value="2"></el-option>
                                </el-select>
                            </el-form-item>
                        </el-col>
                        <el-col :span="8">
                            <el-form-item label="领取时间">
                                <custom-date-time ref="showTimeStr" v-model="searchData" beginKey="begin"
                                    endKey="end"></custom-date-time>
                            </el-form-item>
                        </el-col>
                    </el-row>
                    <el-row>
                        <el-col :span="8">
                            <el-form-item label="会员卡号">
                                <el-input v-model="searchData.cardNo" placeholder="会员卡号"></el-input>
                            </el-form-item>
                        </el-col>
                    </el-row>
                </el-form>
            </template>

            <template #ActionBtn>
                <!-- <el-button plain size="small" @click="edit()" type="primary">新增</el-button> -->
            </template>

            <template #TableContent>
                <el-table-column prop="id" width="80" label="ID"></el-table-column>
                <el-table-column prop="date" label="日期"></el-table-column>
                <el-table-column prop="userId" label="用户id"></el-table-column>
                <el-table-column prop="cardNo" label="会员卡号"></el-table-column>
                <el-table-column prop="txtLevel" label="会员卡等级"></el-table-column>
                <el-table-column prop="taskName" label="任务名称"></el-table-column>
                <el-table-column prop="bouns" label="积分值"></el-table-column>
                <el-table-column prop="description" label="奖励说明"></el-table-column>
                <el-table-column prop="createTime" label="领取时间"></el-table-column>
            </template>
        </customTable>
    </customLayout>
</template>
<script>
import customLayout from "@/components/customLayout"
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";

import { mapGetters } from "vuex";
import { CarbonBonusAwardResult } from "@/api/jibao"

export default {
    components: {
        customTable,
        customLayout,
        customDateTime,
    },
    data() {
        return {
            searchData: {
                begin: null,
                end: null,
                userId: null,
                taskType: null
            }
        };
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    methods: {
        searchList: CarbonBonusAwardResult,
    }
};
</script>
