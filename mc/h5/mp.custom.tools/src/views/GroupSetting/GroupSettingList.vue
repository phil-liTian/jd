<template>
    <customLayout>
        <customTable ref="customTab" v-model="searchData" :SearchFun="queryList">
            <template #SearchContent>
                <el-form ref="form" label-width="120px" size="large">
                    <el-row>
                        <el-col :span="6">
                            <el-form-item label="集团Key">
                                <el-input v-model="searchData.groupKey" placeholder="请输入接口名称"> </el-input>
                            </el-form-item>
                        </el-col>
                        <el-col :span="6">
                            <el-form-item label="集团名称">
                                <el-input v-model="searchData.groupName" placeholder="请输入接口名称"> </el-input>
                            </el-form-item>
                        </el-col>
                    </el-row>
                </el-form>
            </template>
            <template #ActionBtn>
                <el-button plain size="small" @click="edit()"
                    type="primary">新增</el-button>
            </template>
            <template #TableContent>
                <el-table-column width="200" prop="id" label="序号">
                    <template slot-scope="{ $index }">
                        {{ $index + 1 }}
                    </template>
                </el-table-column>
                <el-table-column prop="GroupKey" label="集团Key"></el-table-column>
                <el-table-column prop="GroupName" label="集团名称"></el-table-column>
                <el-table-column prop="CreateTime" label="创建时间"></el-table-column>
                <el-table-column prop="Creator" label="创建人"></el-table-column>
                <el-table-column prop="UpdateTime" label="修改时间"></el-table-column>
                <el-table-column prop="Updator" label="修改人"></el-table-column>
                <el-table-column prop="operation" label="操作">
                    <template slot-scope="{ row }">
                        <el-button type="text" size="small" @click="edit(row)">编辑</el-button>
                        <el-button type="text" size="small" @click="goTo('/GroupSetting/GroupMallSettingList', { GroupKey: row.GroupKey })">集团商场管理</el-button>
                    </template>
                </el-table-column>
            </template>
        </customTable>
        <el-dialog width="600px" title="集团配置" :visible.sync="showGlobal">
            <el-form :model="editGlobal">
                <el-form-item label="集团Key" label-width="100px">
                    <el-input v-model="editGlobal.GroupKey" autocomplete="off"></el-input>
                </el-form-item>
                <el-form-item label="集团名称" label-width="100px">
                    <el-input v-model="editGlobal.GroupName" autocomplete="off"></el-input>
                </el-form-item>
                <el-form-item label="备注" label-width="100px">
                    <el-input v-model="editGlobal.Desc" autocomplete="off"></el-input>
                </el-form-item>
            </el-form>
            <div slot="footer" class="dialog-footer">
                <el-button @click="showGlobal = false">取 消</el-button>
                <el-button type="primary" @click="save">确 定</el-button>
            </div>
        </el-dialog>
    </customLayout>
</template>

<script>
import customLayout from "@/components/customLayout";
import customTable from "@/components/customTableV2";
import { formatEllipsis } from "@/utils/formatEllipsis";
import {
    GroupSettingList, saveGroupSetting
} from "@/api/interface";

import { goTo } from "@/utils"

import {
    mapGetters
} from "vuex";

export default {
    components: {
        customTable,
        customLayout
    },
    mounted: function () {
    },
    data() {
        return {
            searchData: {
                groupKey: null,
                groupName: null
            },
            showGlobal: false,
            editGlobal: {
                ID: null,
                GroupKey: null,
                GroupName: null,
                Desc: null
            }
        };
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    methods: {
        queryList: GroupSettingList,
        formatEllipsis: formatEllipsis,
        goTo: goTo,
        changeStatus(id, status) {
            changeMessageConfigStatus({ ID: id, status: status }).then(res => {
                if (res.d) {
                    this.$message.success("状态调整成功")
                    this.$refs.customTab.getList()
                } else {
                    this.$message.console.error(res.e)
                }
            })
        },
        del(id) {
            this.$confirm("此操作将会删除该配置吗, 是否确认删除?", "提示", {
                confirmButtonText: "确定",
                cancelButtonText: "取消",
                type: "warning"
            }).then(() => {
                delMessageConfig({ ID: id }).then(res => {
                    if (res.d) {
                        this.$message.success("删除成功")
                        this.$refs.customTab.getList()
                    } else {
                        this.$message.console.error(res.e)
                    }
                })
            })


        },
        clone(id) {
            Clone({ ID: id }).then(res => {
                if (res.d) {
                    this.$message.success("克隆成功")
                    this.$refs.customTab.getList()
                } else {
                    this.$message.console.error(res.e)
                }
            })
        },
        edit(row) {
            this.showGlobal = true
            if (row) {
                this.editGlobal = row
            } else {
                this.editGlobal = {
                    ID: null,
                    GroupKey: null,
                    GroupName: null,
                    Desc: null
                }
            }
        },
        save() {
            saveGroupSetting(this.editGlobal).then(res => {
                if (res.m == 1 && res.d) {
                    this.$message.success("保存成功")
                    this.showGlobal = false
                    this.$refs.customTab.getList();
                }
            })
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