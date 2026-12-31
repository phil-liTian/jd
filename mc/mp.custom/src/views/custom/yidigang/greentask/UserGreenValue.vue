<template>
<customLayout>
    <customTable downloadUrl="/YiDiGangMp/DownloadGetUserGreenValue" ref="customTab" v-model="searchData" :SearchFun="queryList">
        <template #SearchContent>
            <el-form ref="form" label-width="170px" size="large">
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
                </el-row>
            </el-form>
        </template>

        <template #TableContent>
            <el-table-column prop="id" label="id"></el-table-column>
            <el-table-column prop="userId" label="用户id"></el-table-column>
            <el-table-column prop="userName" label="用户名"></el-table-column>
            <el-table-column prop="cardNo" label="会员卡号"></el-table-column>
            <el-table-column prop="mobile" label="手机号"></el-table-column>
            <el-table-column prop="value" label="可用绿意值"></el-table-column>
            <el-table-column prop="cumulativelyValue" label="累计绿意值"></el-table-column>
            <el-table-column prop="monthCumulativelyValue" label="自然月绿意值"></el-table-column>
        </template>
    </customTable>

</customLayout>
</template>

    
<script>
import customLayout from "@/components/customLayout";
import customTable from "@/components/customTableV2";
import {
    getUserGreenValue
} from "@/api/yidifangCompany";

import {
    mapGetters
} from "vuex";
import taskType from "./taskType.json";

export default {
    components: {
        customTable,
        customLayout
    },
    mounted: function () {},
    data() {
        return {
            searchData: {
                mobile: null,
                cardNo: null,
                userId: null
            },
            taskType: taskType
        };
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    methods: {
        queryList: getUserGreenValue,
    },
    filters: {
        task_type(value) {
            return taskType.find(x => x.id == value).name;
        }
    }
};
</script>

    
<style scoped>
.upload-demo {
    display: inline-block;
    margin: 0 10px;
}
</style>
