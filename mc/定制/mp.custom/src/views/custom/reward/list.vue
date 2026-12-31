<template>
    <customLayout>
        <customTable ref="customTab" v-model="searchData" :SearchFun="searchList">
            <template #SearchContent>
                <el-form ref="form" label-width="170px" size="large">
                    <el-row>
                        <el-col :span="8">
                            <el-form-item label="奖励名称">
                                <el-input placeholder="请输入奖励名称" v-model="searchData.configName" clearable>
                                </el-input>
                            </el-form-item>
                        </el-col>
                    </el-row>
                </el-form>
            </template>

            <template #ActionBtn>
                <el-button plain size="small" @click="edit()" type="primary">新增</el-button>
            </template>

            <template #TableContent>
                <el-table-column prop="id" width="80" label="ID"></el-table-column>
                <el-table-column prop="configName" label="奖励名称"></el-table-column>
                <el-table-column prop="couponReward['hasReward']" label="积分奖励">
                    <template slot-scope="{ row }">
                        {{ row.pointReward.hasReward ? "有" : "无" }}
                    </template>
                </el-table-column>
                <el-table-column prop="configName" label="券奖励">

                    <template slot-scope="{ row }">
                        {{ row.couponReward.hasReward ? "有" : "无" }}
                    </template></el-table-column>
                <el-table-column prop="rewardDescription" label="奖励描述">

                    <template slot-scope="{ row }">
                        <el-popover placement="top-start" width="200" trigger="hover" :content="row.rewardDescription">
                            <span slot="reference">
                                {{ formatEllipsis(row.rewardDescription, 20) }}
                            </span>
                        </el-popover>
                    </template>

                </el-table-column>
                <el-table-column prop="bizStatus" width="280" label="状态">

                    <template slot-scope="{ row }">
                        {{ row.bizStatus | bizStatus }}
                    </template>
                </el-table-column>
                <el-table-column prop="id" width="280" label="最后修改人/修改时间">

                    <template slot-scope="{ row }">
                        <span> 【{{ row.updator }}】{{ row.updateTime }} </span>
                    </template>
                </el-table-column>
                <el-table-column prop="applyTimeStr" label="操作">

                    <template slot-scope="{ row }">
                        <el-button v-if="row.bizStatus == 2 || row.bizStatus == 0" @click="edit(row)" type="text"
                            size="small">编辑</el-button>
                        <el-button v-if="row.bizStatus == 2 || row.bizStatus == 0" @click="changeStatus(row.id, 1)"
                            type="text" size="small">启用</el-button>
                        <el-button v-if="row.bizStatus == 1" @click="changeStatus(row.id, 2)" type="text"
                            size="small">禁用</el-button>
                        <el-button @click="rewardList(row.id)" type="text" size="small">奖励详情</el-button>
                    </template>
                </el-table-column>
            </template>
        </customTable>
    </customLayout>
</template>

<script>
import customLayout from "@/components/customLayout"
import customTable from "@/components/customTableV2";
import { formatEllipsis } from "@/utils/formatEllipsis";

import { mapGetters } from "vuex";

import { searchRewardList, changeStatus } from "@/api/reward";

export default {
    components: {
        customTable,
        customLayout
    },
    data() {
        return {
            searchData: {
                configName: null
            }
        };
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    mounted() {
    },
    methods: {
        formatEllipsis: formatEllipsis,
        searchList: searchRewardList,
        async edit(row) {
            let query = { mallId: this.mallId, id: 0 }
            if (row) {
                query.id = row.id
            }
            this.$router.push({ path: "/a/custom/reward/edit", query });
        },
        changeStatus(id, status) {
            this.$confirm(`确认${status == 1 ? "启用" : "禁用"}该奖励？`, '提示', {
                confirmButtonText: '确定',
                cancelButtonText: '取消',
                type: 'warning'
            }).then(() => {
                changeStatus({ id, status }).then(res => {
                    if (res.m === 1 && res.d.data) {
                        this.$message.success("更新成功")
                        this.$refs.customTab.getList();
                    } else {
                        this.$message.error(res.e || res.d.msg)
                    }
                })
            })
        },
        rewardList(id) {
            let query = { mallId: this.mallId, id: id }
            this.$router.push({ path: "/a/custom/reward/rewardList", query });
        }
    },
    filters: {
        bizStatus: function (val) {
            switch (val) {
                case 1:
                    return "正常"
                case 2:
                    return "冻结"
                case 3:
                    return "删除"
                default:
                    return "未启用";
            }
        }
    }
};
</script>

<style lang="scss"></style>
