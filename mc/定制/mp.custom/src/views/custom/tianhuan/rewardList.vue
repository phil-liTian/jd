<template>
    <customLayout>
        <customTable ref="customTab" downloadUrl="/THGreenActive/DownloadGreenActiveRewardlist" v-model="searchData"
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
                            <el-form-item label="任务类型">
                                <el-select v-model="searchData.taskType" clearable placeholder="请选择">
                                    <el-option label="绿色消费" :value="1">
                                    </el-option>
                                    <el-option label="绿动有礼" :value="2">
                                    </el-option>
                                    <el-option label="低碳出行" :value="3">
                                    </el-option>
                                </el-select>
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
                <el-table-column prop="id" width="80" label="ID"></el-table-column>
                <el-table-column prop="activeName" label="活动名称"></el-table-column>
                <el-table-column prop="taskType" label="任务类型">
                    <template slot-scope="{ row }">
                        {{ row.taskType | taskType }}
                    </template>
                </el-table-column>
                <el-table-column prop="rewardType" label="奖励类型">
                    <template slot-scope="{ row }">
                        {{ row.rewardType | rewardType }}
                    </template>
                </el-table-column>
                <el-table-column prop="userId" label="用户id"></el-table-column>
                <el-table-column prop="mobile" label="手机号"></el-table-column>
                <el-table-column prop="cardNo" label="会员卡号"></el-table-column>
                <el-table-column prop="bonus" label="积分值"></el-table-column>
                <el-table-column prop="couponCode" label="券码"></el-table-column>
                <el-table-column prop="couponName" label="券名称"></el-table-column>
                <el-table-column prop="grantTime" label="发放时间"></el-table-column>
                <el-table-column prop="amount" label="消费金额"></el-table-column>
                <el-table-column prop="shopName" label="商户名称"></el-table-column>
                <el-table-column prop="txtTimesReward" label="奖励标识"></el-table-column>

                <el-table-column prop="txtStatus" label="发放状态">
                    <template slot-scope="{ row }">
                        <el-popover v-if="row.status==-1" placement="top-start" width="200" trigger="hover" :content="row.msg">
                            <span slot="reference">
                                {{ row.txtStatus }}
                            </span>
                        </el-popover>
                        <span v-else>
                            {{ row.txtStatus }}
                        </span>
                    </template>
                </el-table-column>
                <!-- <el-table-column prop="bonus" label="积分值"></el-table-column> -->
                <!-- <el-table-column prop="id" width="280" label="最后修改人/修改时间">
                    <template slot-scope="{ row }">
                        <span> 【{{ row.updator }}】{{ row.updateTime }} </span>
                    </template>
                </el-table-column> -->
                <!-- <el-table-column prop="applyTimeStr" label="操作">

                    <template slot-scope="{ row }">
                        <el-button v-if="row.bizStatus == 2 || row.bizStatus == 0" @click="edit(row)" type="text"
                            size="small">编辑</el-button>
                        <el-button v-if="row.bizStatus == 2 || row.bizStatus == 0" @click="changeStatus(row.id, 1)"
                            type="text" size="small">启用</el-button>
                        <el-button v-if="row.bizStatus == 1" @click="changeStatus(row.id, 2)" type="text"
                            size="small">禁用</el-button>
                        <el-button @click="rewardList(row.id)" type="text" size="small">查看奖励</el-button>
                    </template>
                </el-table-column> -->
            </template>

        </customTable>
    </customLayout>
</template>

<script>
import customLayout from "@/components/customLayout"
import customTable from "@/components/customTableV2";
import { formatEllipsis } from "@/utils/formatEllipsis";

import { mapGetters } from "vuex";

import { GreenActiveRewardlist } from "@/api/tianhuan-api";

export default {
    components: {
        customTable,
        customLayout
    },
    async created() {
        this.searchData.activeId = this.$route.query.id || 0;
    },
    data() {
        return {
            searchData: {
                activeId: 0,
                taskType: null,
                rewardType: null,
                mobile: null
            }
        };
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    methods: {
        formatEllipsis: formatEllipsis,
        searchList: GreenActiveRewardlist,
        // async edit(row) {
        //     let query = { mallId: this.mallId, id: 0 }
        //     if (row) {
        //         query.id = row.id
        //     }
        //     this.$router.push({ path: "/a/custom/tianhuan/THGreenActiveEdit", query });
        // },
        // changeStatus(id, status) {
        //     this.$confirm(`确认${status == 1 ? "启用" : "禁用"}该奖励？`, '提示', {
        //         confirmButtonText: '确定',
        //         cancelButtonText: '取消',
        //         type: 'warning'
        //     }).then(() => {
        //         changeStatus({ id, status }).then(res => {
        //             if (res.m === 1 && res.d.data) {
        //                 this.$message.success("更新成功")
        //                 this.$refs.customTab.getList();
        //             } else {
        //                 this.$message.error(res.e || res.d.msg)
        //             }
        //         })
        //     })
        // },
        // rewardList(id){
        //     let query = { mallId: this.mallId, id:id }
        //     this.$router.push({ path: "/a/custom/tianhuan/THGreenActiveEdit", query });
        // }
    },
    filters: {
        taskType: function (val) {
            switch (val) {
                case 1:
                    return "绿色消费"
                case 2:
                    return "绿动有礼"
                case 3:
                    return "低碳出行"
                default:
                    return "";
            }
        },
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
