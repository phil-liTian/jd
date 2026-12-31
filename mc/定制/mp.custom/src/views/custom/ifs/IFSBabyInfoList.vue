<template>
    <customLayout>
        <customTable ref="customTab" downloadUrl="/IFS/babyListExport" v-model="searchData" :SearchFun="searchList">
            <template #SearchContent>
                <el-form ref="form" label-width="170px" size="large">
                    <el-row>
                        <el-col :span="8">
                            <el-form-item label="会员手机号">
                                <el-input style="width:55%" type="configName" v-model="searchData.mobile"
                                    placeholder="请输入会员手机号"></el-input>
                            </el-form-item>
                        </el-col>
                    </el-row>
                </el-form>
            </template>

            <template #TableContent>
                <el-table-column prop="id" width="80" label="ID"></el-table-column>
                <el-table-column prop="mobile" label="会员手机号"></el-table-column>
                <el-table-column prop="babyNeikName"  label="宝贝昵称"></el-table-column>
                <el-table-column prop="babyBirthDay"  label="宝贝生日"></el-table-column>
                <el-table-column prop="babySex" width="180" label="宝贝性别">
                    <template slot-scope="{ row }">
                        {{ row.babySex==0?"女":"男" }}
                    </template>
                </el-table-column>
            </template>
        </customTable>
    </customLayout>
</template>
<script>
import customLayout from "@/components/customLayout"
import customTable from "@/components/customTableV2";

import { mapGetters } from "vuex";
import { babyList } from "@/api/ifs-api";

export default {
    components: {
        customTable,
        customLayout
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
        searchList: babyList,
    }
};
</script>
<style lang="scss" scoped></style>
