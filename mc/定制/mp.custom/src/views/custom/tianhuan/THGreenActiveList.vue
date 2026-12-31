<template>
    <customLayout>
        <customTable ref="customTab" v-model="searchData" :SearchFun="searchList">
            <template #SearchContent>
                <el-form ref="form" label-width="170px" size="large">
                    <el-row>
                        <el-col :span="8">
                            <el-form-item label="活动名称">
                                <el-input placeholder="请输入活动名称" v-model="searchData.name" clearable>
                                </el-input>
                            </el-form-item>
                        </el-col>
                    </el-row>
                </el-form>
            </template>

            <template #ActionBtn>
                <el-button plain size="small" @click="edit(null,1)" type="primary">新增</el-button>
            </template>

            <template #TableContent>
                <el-table-column prop="id" width="80" label="ID"></el-table-column>
                <el-table-column prop="name" label="活动名称"></el-table-column>
                <el-table-column prop="begin" label="开始时间"></el-table-column>
                <el-table-column prop="end" label="结束时间"></el-table-column>
                <el-table-column prop="txtActiveStatus" label="活动状态"></el-table-column>
                <el-table-column prop="id" width="280" label="最后修改人/修改时间">

                    <template slot-scope="{ row }">
                        <span> 【{{ row.updator }}】{{ row.updateTime }} </span>
                    </template>
                </el-table-column>
                <el-table-column prop="applyTimeStr" label="操作">

                    <template slot-scope="{ row }">
                        <el-button v-if="row.bizStatus == 2 || row.bizStatus == 0" @click="edit(row, 1)" type="text"
                            size="small">编辑</el-button>
                        <el-button @click="edit(row, 0)" type="text" size="small">查看</el-button>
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

import { searchTHGreenActiveList, changeStatus } from "@/api/tianhuan-api";

export default {
    components: {
        customTable,
        customLayout
    },
    data() {
        return {
            searchData: {
                name: null
            }
        };
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    methods: {
        formatEllipsis: formatEllipsis,
        searchList: searchTHGreenActiveList,
        async edit(row, look) {
            let query = { mallId: this.mallId, id: 0, look: look }
            if (row) {
                query.id = row.id
            }
            this.$router.push({ path: "/a/custom/tianhuan/THGreenActiveEdit", query });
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
            this.$router.push({ path: "/a/custom/tianhuan/rewardList", query });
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
