<template>
    <customLayout>
        <customTable ref="customTab" downloadUrl="/THGreenActive/DownloadGreenCheckPointRecordlist" v-model="searchData"
            :SearchFun="searchList">
            <template #SearchContent>
                <el-form ref="form" label-width="170px" size="large">
                    <el-row>
                        <el-col :span="6">
                            <el-form-item label="活动id">
                                <el-input placeholder="请输入活动id" v-model="searchData.activeId" clearable>
                                </el-input>
                            </el-form-item>
                        </el-col>
                        <el-col :span="6">
                            <el-form-item label="用户id">
                                <el-input placeholder="请输入用户id" v-model="searchData.userId" clearable>
                                </el-input>
                            </el-form-item>
                        </el-col>
                        <el-col :span="6">
                            <el-form-item label="打卡点id">
                                <el-input placeholder="请输入打卡点id" v-model="searchData.pointId" clearable>
                                </el-input>
                            </el-form-item>
                        </el-col>
                        <el-col :span="6">
                            <el-form-item label="用户手机号">
                                <el-input placeholder="请输入用户手机号" v-model="searchData.mobile" clearable>
                                </el-input>
                            </el-form-item>
                        </el-col>
                    </el-row>
                </el-form>
            </template>
            <template #TableContent>
                <el-table-column prop="id" width="80" label="ID"></el-table-column>
                <el-table-column prop="activeId" label="活动id"></el-table-column>
                <el-table-column prop="activeName" label="活动名称"></el-table-column>
                <el-table-column prop="pointId" label="打卡点id"></el-table-column>
                <el-table-column prop="pointName" label="打卡点名称"></el-table-column>
                <el-table-column prop="userId" label="用户id"></el-table-column>
                <el-table-column prop="mobile" label="手机号"></el-table-column>
                <el-table-column prop="createTime" label="打卡时间"></el-table-column>

            </template>

        </customTable>
    </customLayout>
</template>

<script>
import customLayout from "@/components/customLayout"
import customTable from "@/components/customTableV2";
import { formatEllipsis } from "@/utils/formatEllipsis";

import { mapGetters } from "vuex";

import { GreenCheckPointRecordlist } from "@/api/tianhuan-api";

export default {
    components: {
        customTable,
        customLayout
    },
    async created() {
        this.searchData.activeId = this.$route.query.id || 0;
        this.searchData.pointId = this.$route.query.pointId || null
    },
    data() {
        return {
            searchData: {
                activeId: 0,
                userId: null,
                pointId: null,
                mobile: null
            }
        };
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    methods: {
        formatEllipsis: formatEllipsis,
        searchList: GreenCheckPointRecordlist
    }
}
</script>

<style lang="scss"></style>
