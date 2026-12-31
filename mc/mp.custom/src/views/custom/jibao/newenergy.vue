<template>
    <customLayout>
        <customTable ref="customTab" v-model="searchData" :SearchFun="searchList">
            <template #SearchContent>
                <el-form ref="form" label-width="170px" size="large">
                    <el-row>
                        <el-col :span="8">
                            <el-form-item label="用户id">
                                <el-input v-model="searchData.userId" placeholder="用户id"></el-input>
                            </el-form-item>
                        </el-col>
                       
                        <el-col :span="8">
                            <el-form-item label="消费时间">
                                <custom-date-time ref="showTimeStr" v-model="searchData" beginKey="consumerBegin"
                                    endKey="consumerEnd"></custom-date-time>
                            </el-form-item>
                        </el-col>
                        <el-col :span="8">
                            <el-form-item label="交易流水号">
                                <el-input v-model="searchData.consumerNo" placeholder="交易流水号"></el-input>
                            </el-form-item>
                        </el-col>
                    </el-row>
                    <el-row>
                        <el-col :span="8">
                            <el-form-item label="停车缴费单号">
                                <el-input v-model="searchData.parkOrderNo" placeholder="停车缴费单号"></el-input>
                            </el-form-item>
                        </el-col>
                       
                        <el-col :span="8">
                            <el-form-item label="停车缴费时间">
                                <custom-date-time ref="showTimeStr" v-model="searchData" beginKey="parkOrderTimeBegin"
                                    endKey="parkOrderTimeEnd"></custom-date-time>
                            </el-form-item>
                        </el-col>
                        <el-col :span="8">
                            <el-form-item label="车牌号">
                                <el-input v-model="searchData.carNo" placeholder="车牌号"></el-input>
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
                <el-table-column prop="consumerAmount" label="消费金额">
                    <!-- <template slot-scope="{ row }">
                        <span>{{ row.taskType == 1 ? "微信步数" : "新能源消费" }} </span>
                    </template> -->
                </el-table-column>
                <el-table-column prop="consumerBouns" label="消费积分"></el-table-column>
                <el-table-column prop="consumerNo" label="交易流水号"></el-table-column>
                <el-table-column prop="consumerTime" label="消费时间"></el-table-column>
                <el-table-column prop="parkOrderNo" label="停车缴费单号"></el-table-column>
                <el-table-column prop="carNo" label="车牌号"></el-table-column>
                <el-table-column prop="parkAmount" label="停车缴费金额"></el-table-column>
                <el-table-column prop="parkOrderTime" label="停车缴费时间"></el-table-column>
                <!-- <el-table-column prop="begin" label="领取时间 "></el-table-column> -->
            </template>
        </customTable>
    </customLayout>
</template>
<script>
import customLayout from "@/components/customLayout"
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";

import { mapGetters } from "vuex";
import { NewEnergyResult } from "@/api/jibao"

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
        searchList: NewEnergyResult,
    }
};
</script>
