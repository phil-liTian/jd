<template>
    <customLayout>
        <customTable ref="customTab" downloadUrl="/RewardConfig/DownloadRewardConfigList" v-model="searchData"
            :SearchFun="searchList">
            <template #SearchContent>
                <el-form ref="form" label-width="170px" size="large">
                    <el-row>
                        <el-col :span="8">
                            <el-form-item label="手机号">
                                <el-input placeholder="请输入手机号" v-model="searchData.mobile" clearable>
                                </el-input>
                            </el-form-item>
                        </el-col>
                        <el-col :span="8">
                            <el-form-item label="订单id">
                                <el-input placeholder="请输入订单id" v-model="searchData.orderId" clearable>
                                </el-input>
                            </el-form-item>
                        </el-col>
                        <el-col :span="8">
                            <el-form-item label="奖励类型">
                                <el-select v-model="searchData.rewardType" clearable placeholder="请选择">
                                    <el-option label="积分" :value="1">
                                    </el-option>
                                    <el-option label="券" :value="2">
                                    </el-option>
                                </el-select>
                            </el-form-item>
                        </el-col>
                    </el-row>
                </el-form>
            </template>
            <template #TableContent>
                <!-- <el-table-column prop="id" width="80" label="ID"></el-table-column> -->
                <el-table-column prop="rewardConfigId" label="奖励配置id"></el-table-column>
                <el-table-column prop="rewardConfigName" label="奖励名称"></el-table-column>
                <el-table-column prop="orderId" label="订单id"></el-table-column>
                <el-table-column prop="strRewardType" label="奖励类型"></el-table-column>
                <el-table-column prop="point" label="积分"></el-table-column>

                <el-table-column prop="couponName" label="券名称"></el-table-column>
                <el-table-column prop="ruleNo" label="券规则编号"></el-table-column>
                <el-table-column prop="vcode" label="券码"></el-table-column>
                <el-table-column prop="strSuccess" label="发放状态"></el-table-column>
                <el-table-column prop="errMsg" label="信息"></el-table-column>


                <el-table-column prop="userId" label="用户id"></el-table-column>
                <el-table-column prop="mobile" label="手机号"></el-table-column>
                <el-table-column prop="cardNo" label="会员卡号"></el-table-column>
            </template>

        </customTable>
    </customLayout>
</template>

<script>
import customLayout from "@/components/customLayout"
import customTable from "@/components/customTableV2";

import { mapGetters } from "vuex";

import { RewardConfigList } from "@/api/reward";

export default {
    components: {
        customTable,
        customLayout
    },
    async created() {
        this.searchData.rewardConfigId = this.$route.query.id || 0;
    },
    data() {
        return {
            searchData: {
                orderId: null,
                mobile: null,
                rewardConfigId: null,
                rewardType: null
            }
        };
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    methods: {
        searchList: RewardConfigList,
    },
    filters: {
        rewardType: function (val) {
            switch (val) {
                case 1:
                    return "积分"
                case 2:
                    return "券"
                default:
                    return "";
            }
        }
    }
}
</script>

<style lang="scss"></style>
