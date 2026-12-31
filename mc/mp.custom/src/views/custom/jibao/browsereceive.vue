<template>
    <customLayout>
        <customTable ref="customTab" downloadUrl="/jibao/exportBrowseReceiveResult" v-model="searchData" :SearchFun="searchList">
            <template #SearchContent>
                <el-form ref="form" label-width="170px" size="large">
                    <el-row>
                        <el-col :span="8">
                            <el-form-item label="用户id">
                                <el-input v-model="searchData.userId" placeholder="用户id"></el-input>
                            </el-form-item>
                        </el-col>
                        <el-col :span="8">
                            <el-form-item label="会员卡号">
                                <el-input v-model="searchData.cardNO" placeholder="会员卡号"></el-input>
                            </el-form-item>
                        </el-col>
                        <el-col :span="8">
                            <el-form-item label="领取时间">
                                <custom-date-time v-model="searchData" beginKey="begin"
                                    endKey="end"></custom-date-time>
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
                <el-table-column prop="userId" label="用户id"></el-table-column>
                <el-table-column prop="cardNO" label="会员卡号"></el-table-column>
                <el-table-column prop="createTime" label="领取时间"></el-table-column>
                <el-table-column prop="bouns" label="积分值"></el-table-column>
            </template>
        </customTable>
    </customLayout>
</template>
<script>
import customLayout from "@/components/customLayout"
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";

import { mapGetters } from "vuex";
import { BrowseReceiveResult } from "@/api/jibao"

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
        searchList: BrowseReceiveResult,
    }
};
</script>
