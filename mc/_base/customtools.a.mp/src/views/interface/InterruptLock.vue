<template>
    <customLayout>
        <customTable ref="customTab" v-model="searchData" :SearchFun="queryList">
            <template #SearchContent>
                <el-form ref="form" label-width="120px" size="large">
                    <el-row>
                        <el-col :span="6">
                            <el-form-item label="项目">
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
                <el-button plain size="small" @click="edit(0, true)" type="primary">新增</el-button>
                <el-button plain size="small" @click="edit(0)" type="primary">默认配置</el-button>
            </template>

            <template #TableContent>
                <el-table-column prop="id" label="项目">
                    <template slot-scope="{ row }">
                        [{{ row.MallID }}]{{ mallList.some(x => x.MallID == row.MallID) ? mallList.find(x => x.MallID ==
            row.MallID).MallName : '' }}
                    </template>
                </el-table-column>
                <el-table-column prop="LockList" label="熔断锁">
                    <template slot-scope="{ row }">
                        <p v-for="item in row.LockList" :key="`${item.ID}_${item.ErrorCount}_${item.LockMinutes}`">第{{
            item.ErrorCount }}次,锁定{{ item.LockMinutes }}分钟
                        </p>
                    </template>
                </el-table-column>
                <el-table-column prop="LockLimit" label="熔断恢复次数限制">
                    <template slot-scope="{ row }">
                        <p>{{ row.LockLimit > 0 ? `${row.LockLimit}次` : '不限制' }}</p>
                    </template>
                </el-table-column>
                <el-table-column prop="Updator" label="修改人"></el-table-column>
                <el-table-column prop="UpdateTime" label="修改时间"></el-table-column>
                <el-table-column prop="operation" label="操作">
                    <template slot-scope="{ row }">
                        <el-button type="text" size="small" @click="edit(row.MallID)">编辑</el-button>
                        <el-button type="text" size="small" @click="del(row.ID)">删除</el-button>
                    </template>
                </el-table-column>
            </template>
        </customTable>
        <el-dialog width="800px" title="熔断锁定时间配置" :visible.sync="ShowLockConfig">
            <el-form :model="LockConfig">
                <el-form-item v-if="LockConfig.MallID != 0 || LockConfig.ID == null" label="项目" label-width="100px">
                    <el-select style="width: 220px;" :disabled="LockConfig.ID != null" v-model="LockConfig.MallID"
                        placeholder="请选择" clearable filterable>
                        <el-option v-for="item in mallList" :key="item.MallID"
                            :label="'[' + item.MallID + ']' + item.MallName" :value="item.MallID">
                        </el-option>
                    </el-select>
                </el-form-item>
                <el-form-item label="熔断恢复限制" label-width="100px">
                    <el-input style="width: 220px;" v-model="LockConfig.LockLimit" autocomplete="off"></el-input>
                </el-form-item>
                <el-form-item label="配置信息" label-width="100px">
                    <el-button type="primary" @click="addConfig">新增</el-button>
                </el-form-item>
                <el-form-item label="" label-width="100px">
                    <el-row>
                        <el-col :span="10">熔断次数</el-col>
                        <el-col :span="10">锁定时间（分钟）</el-col>
                        <el-col :span="4">操作</el-col>
                    </el-row>
                    <el-row v-for="i, index in LockConfig.LockList" :key="index">
                        <el-col :span="10"><el-input v-model="i.ErrorCount"></el-input></el-col>
                        <el-col :span="10"><el-input v-model="i.LockMinutes"></el-input></el-col>
                        <el-col :span="4"> <el-button type="text" size="small"
                                @click="delLockList(index)">删除</el-button></el-col>
                    </el-row>
                </el-form-item>
            </el-form>
            <div slot="footer" class="dialog-footer">
                <el-button @click="ShowLockConfig = false">取 消</el-button>
                <el-button type="primary" @click="save">确 定</el-button>
            </div>
        </el-dialog>
    </customLayout>
</template>

<script>
import customLayout from "@/components/customLayout";
import customTable from "@/components/customTableV2";
import {
    InterruptLockConfigList, saveInterruptLockConfig, InterruptLockConfigDetail, delInterruptLockConfig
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
            LockConfig: {
                ID: null,
                MallID: 0,
                LockLimit: 0,
                LockList: []
            },
            ShowLockConfig: false
        };
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    methods: {
        queryList: InterruptLockConfigList,
        edit(id, isAdd) {
            InterruptLockConfigDetail({ MallID: id }).then(res => {
                if (isAdd) {
                    res.d.ID = null;
                }
                this.LockConfig = res.d
                this.ShowLockConfig = true
            })
        },
        del(id) {
            this.$confirm("此操作将会删除该配置吗, 是否确认删除?", "提示", {
                confirmButtonText: "确定",
                cancelButtonText: "取消",
                type: "warning"
            }).then(() => {
                delInterruptLockConfig({ ID: id }).then(res => {
                    if (res.d) {
                        this.$message.success("删除成功")
                        this.$refs.customTab.getList()
                    } else {
                        this.$message.console.error(res.e)
                    }
                })
            })


        },
        save() {
            saveInterruptLockConfig(this.LockConfig).then(res => {
                if (res.d) {
                    this.$message.success("保存成功")
                    this.ShowLockConfig = false
                    this.$refs.customTab.getList()
                }
            })
        },
        addConfig() {
            this.LockConfig.LockList.push({
                ErrorCount: null,
                LockMinutes: null
            })
        },
        delLockList(index) {
            this.LockConfig.LockList.splice(index, 1);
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