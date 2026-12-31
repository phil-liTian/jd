<template>
    <customLayout>
        <customTable ref="customTab" v-model="searchData" :SearchFun="searchList">
            <template #SearchContent>
                <el-form ref="form" label-width="170px" size="large">
                    <el-row>
                        <el-col :span="8">
                            <el-form-item label="营销活动ID">
                                <el-input-number style="width:100%" :step="1" :step-strictly="true"
                                    v-model="searchData.configId" :controls="false"
                                    placeholder="请输入营销活动ID"></el-input-number>
                            </el-form-item>
                        </el-col>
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
                            <el-form-item label="兑换规则编号">
                                <el-input v-model="searchData.ruleId" placeholder="请输入兑换规则编号"></el-input>
                            </el-form-item>
                        </el-col>
                    </el-row>
                    <el-row>
                        <el-col :span="8">
                            <el-form-item label="领取时间">
                                <custom-date-time ref="orderTime" v-model="searchData" beginKey="begin"
                                    endKey="end"></custom-date-time>
                            </el-form-item>
                        </el-col>

                    </el-row>
                </el-form>
            </template>

            <!-- <template #ActionBtn>
                <el-button plain @click="add()" size="small" type="primary">新增</el-button>
            </template> -->

            <template #TableContent>
                <el-table-column prop="id" width="80" label="ID"></el-table-column>
                <el-table-column prop="configId" label="营销活动id"></el-table-column>
                <el-table-column prop="type" label="营销方式">
                    <template slot-scope="{ row }">
                        {{ row.type == 0 ? "周期步数" : "周期步数+消费" }}
                    </template></el-table-column>
                <el-table-column prop="ruleId" label="兑换规则编号"></el-table-column>
                <el-table-column prop="steps" label="领取时的累计步数"></el-table-column>
                <el-table-column prop="amount" label="领取当天的累计消费金额(元）"></el-table-column>
                <el-table-column prop="frequency" label="领取的抽奖机会次数"></el-table-column>
                <el-table-column prop="mobile" label="领取会员手机号"></el-table-column>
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
import { sKLongReceiveRecordsList } from "@/api/sklongstreet"

export default {
    components: {
        customTable,
        customLayout,
        customDateTime
    },
    data() {
        return {
            searchData: {
                begin: null,
                end: null,
                type: null,
                ruleId: null
            }
        };
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    methods: {
        searchList: sKLongReceiveRecordsList,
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
</style>
