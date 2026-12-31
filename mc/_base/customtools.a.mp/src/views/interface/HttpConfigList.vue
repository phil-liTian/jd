<template>
    <customLayout>
        <customTable ref="customTab" v-model="searchData" :SearchFun="queryList">
            <template #SearchContent>
                <el-form ref="form" label-width="120px" size="large">
                    <el-row>
                        <el-col :span="6">
                            <el-form-item label="配置名称">
                                <el-input v-model="searchData.Name" placeholder="请输入配置名称"> </el-input>
                            </el-form-item>
                        </el-col>
                        <el-col :span="6">
                            <el-form-item label="描述">
                                <el-input v-model="searchData.Description" placeholder="请输入描述"> </el-input>
                            </el-form-item>
                        </el-col>
                    </el-row>
                </el-form>
            </template>
            <template #ActionBtn>
                <el-button plain size="small" @click="editConfig(null)" type="primary">新增</el-button>
                <el-button plain size="small" @click="cloneByName" type="primary">克隆</el-button>
            </template>

            <template #TableContent>
                <el-table-column prop="ID" label="ID">
                </el-table-column>
                <el-table-column prop="Name" label="名称"></el-table-column>
                <el-table-column prop="ProdcutValue" label="值">
                </el-table-column>
                <el-table-column prop="end" label="创建人/创建时间">
                    <template slot-scope="{ row }">
                        {{ row.Creator }}【{{ row.CreateTime }}】
                    </template>
                </el-table-column>
                <el-table-column prop="end" label="修改人/修改时间">
                    <template slot-scope="{ row }">
                        {{ row.Updator }}【{{ row.UpdateTime }}】
                    </template>
                </el-table-column>
                <el-table-column fixed="right" width="250" prop="operation" label="操作">
                    <template slot-scope="{ row }">
                        <el-button type="text" size="small" @click="editConfig(row)">编辑</el-button>
                        <el-button type="text" size="small" @click="cloneById(row)">克隆</el-button>
                    </template>
                </el-table-column>
            </template>
        </customTable>
        <el-dialog title="配置" width="30%" :visible.sync="showDialogEdit">
            <el-form :model="edit">
                <el-form-item label="活动名称" label-width="100px">
                    <el-input style="width: 80%;" v-model="edit.Name" autocomplete="off"></el-input>
                </el-form-item>
                <el-form-item label="值" label-width="100px">
                    <el-input style="width: 80%;" v-model="edit.ProdcutValue" autocomplete="off"></el-input>
                </el-form-item>
                <el-form-item label="描述" label-width="100px">
                    <el-input style="width: 80%;" v-model="edit.Description" autocomplete="off"></el-input>
                </el-form-item>
            </el-form>
            <div slot="footer" class="dialog-footer">
                <el-button @click="showDialogEdit = false">取 消</el-button>
                <el-button type="primary" @click="save">确 定</el-button>
            </div>
        </el-dialog>
    </customLayout>
</template>

<script>
import customLayout from "@/components/customLayout";
import customTable from "@/components/customTableV2";
import { httpConfigList, saveHttpConfig, CloneHttpConfig, batchCloneHttpConfig } from "@/api/interface";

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
                Name: null,
                Description: null
            },
            showDialogEdit: false,
            edit: {
                ID: null,
                Name: null,
                ProdcutValue: null,
                Description: null
            }
        };
    },
    computed: {
    },
    methods: {
        queryList: httpConfigList,
        editConfig(row) {
            if (row) {
                this.edit = row;
            }
            this.showDialogEdit = true;
        },
        save() {
            saveHttpConfig(this.edit).then(res => {
                if (res.m == 1) {
                    this.$refs.customTab.getList()
                    this.$message.success("保存成功")
                    this.showDialogEdit = false
                    this.edit = {
                        ID: null,
                        Name: null,
                        ProdcutValue: null,
                        Description: null
                    }
                } else {
                    this.$message.success(res.e)
                }
            })
        },
        cloneById(row) {
            this.$confirm(`按已配置${row.ID}查询，克隆该<span style='color:red;'>${row.Name}</span>下HttpConfig?`, "提示", {
                dangerouslyUseHTMLString: true,
                confirmButtonText: "确定",
                cancelButtonText: "取消",
                type: "warning"
            })
                .then(() => {
                    CloneHttpConfig({ ID: row.ID }).then(res => {
                        if (res.m == 1) {
                            this.$refs.customTab.getList()
                            this.$message.success("保存成功")
                        }
                    })
                })
                .catch(() => { });
        },
        cloneByName(row) {
            this.$confirm(`按已配置${row.ID}查询，克隆该<span style='color:red;'>${row.Name}</span>下HttpConfig?`, "提示", {
                dangerouslyUseHTMLString: true,
                confirmButtonText: "确定",
                cancelButtonText: "取消",
                type: "warning"
            })
                .then(() => {
                    CloneHttpConfig({ ID: row.ID }).then(res => {
                        if (res.m == 1) {
                            this.$refs.customTab.getList()
                            this.$message.success("保存成功")
                        }
                    })
                })
                .catch(() => { });
        },
        cloneByName() {
            this.$confirm(`按已配置<span style='color:red;'>${this.searchData.Name}</span>名称查询，克隆该配置下HttpConfig?`, "提示", {
                dangerouslyUseHTMLString: true,
                confirmButtonText: "确定",
                cancelButtonText: "取消",
                type: "warning"
            }).then(() => {
                batchCloneHttpConfig({ Name: this.searchData.Name }).then(res => {
                    if (res.m == 1) {
                        this.$refs.customTab.getList()
                        this.$message.success("保存成功")
                    }
                })
            })
                .catch(() => { });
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