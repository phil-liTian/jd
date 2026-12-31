<template>
    <customLayout>
        <customTable ref="customTab" v-model="searchData" :SearchFun="searchList">
            <template #SearchContent>
                <el-form ref="form" label-width="170px" size="large">
                    <el-row>
                        <el-col :span="8">
                            <el-form-item label="MallId">
                                <el-input v-model="searchData.MallID" placeholder="MallId"></el-input>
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
                <el-table-column prop="ChannelName" label="渠道名称"></el-table-column>
                <el-table-column prop="ChannelTypeFullName" label="实现类"></el-table-column>
                <el-table-column prop="MallID" label="商场id"></el-table-column>
                <el-table-column width="220" prop="applyTimeStr" label="操作">
                    <template slot-scope="{ row }">
                        <el-button @click="edit(row.MallID);" type="text" size="small">编辑
                        </el-button>

                    </template>
                </el-table-column>
            </template>
        </customTable>
    </customLayout>
</template>
<script>
import customLayout from "@/components/customLayout"
import customTable from "@/components/customTableV2";
import customDateTime from "@/components/customDateTimeV2";

import { mapGetters } from "vuex";
import { GetChannelDescriptions, GetMallMethodsConfigs, GetMallMethodsConfig, EditMallMethodsConfig, DelMallMethodsConfig } from "@/api/common"

export default {
    components: {
        customTable,
        customLayout,
        customDateTime,
    },
    data() {
        return {
            searchData: {
                MallID: null
            }
        };
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    methods: {
        searchList: GetMallMethodsConfigs,
        edit(MallID) {
            MallID = MallID | 0
            let link=this.$router.resolve({ path: "/a/custom/common/Edittrdchannel", query: { id: MallID } });
            window.open(link.href,"_blank")
        }
    }
};
</script>
