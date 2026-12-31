<template>
    <customLayout>
        <customTable @selection-change="selectionchange" ref="customTab" v-model="searchData" :SearchFun="queryList">
            <template #SearchContent>
                <el-form ref="form" label-width="120px" size="large">
                    <el-row>
                        <el-col :span="6">
                            <el-form-item label="商场">
                                <el-select style="width: 100%" v-model="searchData.MallID" placeholder="请选择" clearable
                                    filterable>
                                    <el-option v-for="item in mallList" :key="item.MallID"
                                        :label="'[' + item.MallID + ']' + item.MallName" :value="item.MallID">
                                    </el-option>
                                </el-select>
                            </el-form-item>
                        </el-col>

                    </el-row>
                </el-form>
            </template>
            <template #ActionBtn>
                <el-button plain size="small" @click="edit" type="primary">接口启用</el-button>
            </template>

            <template #TableContent>
                <el-table-column type="selection" width="55">
                </el-table-column>
                <el-table-column prop="id" label="商场">
                    <template slot-scope="{ row }">
                        [{{ row.MallID }}]{{ mallList.some(x => x.MallID == row.MallID) ? mallList.find(x => x.MallID ==
            row.MallID).MallName : '' }}
                    </template>
                </el-table-column>
                <el-table-column prop="Method" label="接口名称"></el-table-column>
                <el-table-column prop="Status" label="接口状态">
                    <template slot-scope="{ row }">
                        <span style="color: red;" v-if="row.Status == 2">禁用</span>
                        <span style="color: orange;" v-if="row.Status==0">冻结</span>
                    </template>
                </el-table-column>
                <el-table-column prop="txtInterfaceType" label="接口类型"></el-table-column>
                <el-table-column prop="txtHttpMessageType" label="接口用途"></el-table-column>
                <el-table-column prop="Description" label="描述"></el-table-column>
                <el-table-column prop="UpdateTime" label="修改时间"></el-table-column>
            </template>
        </customTable>
    </customLayout>
</template>

<script>
import customLayout from "@/components/customLayout";
import customTable from "@/components/customTableV2";
import {
    GetFreezHttpMessageList, BatchResumption
} from "@/api/interface";
import { GetMallList } from "@/api/customtools";

import {
    mapGetters
} from "vuex";

export default {
    components: {
        customTable,
        customLayout
    },
    mounted: function () {
        GetMallList({}).then(response => {
            if (response.m == 1) {
                this.mallList = response.d;
            }
        })
    },
    data() {
        return {
            mallList: [],
            searchData: {
                MallID: null,
            },
            selectIds: []
        };
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    methods: {
        queryList: GetFreezHttpMessageList,
        edit() {
            BatchResumption({ ResumptionIds: this.selectIds }).then(res => {
                if(res.d){
                    this.$message.success("操作成功")
                    this.$refs.customTab.getList()
                }
            })
        },
        selectionchange(val) {
            this.selectIds = val.map(x => x.ID)
        }
    },
    filters: {
    }
};
</script>

<style scoped>
.upload-demo {
    display: inline-block;
    margin: 0 10px;
}
</style>