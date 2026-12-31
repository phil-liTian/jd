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
                            <el-form-item label="日期">
                                <el-date-picker value-format="yyyy-MM-dd HH:mm:ss" v-model="searchData.date" type="date" placeholder="选择日期">
                                </el-date-picker>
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
                <el-table-column prop="steps" label="微信步数">
                    <!-- <template slot-scope="{ row }">
                        <span>{{ row.taskType == 1 ? "微信步数" : "新能源消费" }} </span>
                    </template> -->
                </el-table-column>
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
import { WeChatStepResult } from "@/api/jibao"

export default {
    components: {
        customTable,
        customLayout,
        customDateTime,
    },
    data() {
        return {
            searchData: {
            }
        };
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    methods: {
        searchList: WeChatStepResult,
    }
};
</script>
