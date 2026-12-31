<template>
    <customLayout>
        <customTable ref="customTab" v-model="searchData" :SearchFun="GetMallMapperList">
            <template #SearchContent>
                <el-form ref="form" label-width="120px" size="large">
                    <el-row>
                        <el-col :span="8">
                            <el-form-item label="自定义项目ID">
                                <el-input v-model="searchData.MallID" placeholder="请输入自定义项目ID"> </el-input>
                            </el-form-item>
                        </el-col>
                        <el-col :span="8">
                            <el-form-item label="自定义项目名称">
                                <el-input v-model="searchData.MallName" placeholder="请输入自定义项目名称"> </el-input>
                            </el-form-item>
                        </el-col>
                    </el-row>
                </el-form>
            </template>
            <template #ActionBtn>
                <el-button plain size="small" @click="add" type="primary">新增</el-button>
            </template>

            <template #TableContent>
                <el-table-column width="140" prop="id" label="自定义项目ID">
                    <template slot-scope="{ row }">
                        {{ row.MallID }}
                    </template>
                </el-table-column>
                <el-table-column prop="Name" label="自定义项目名称"></el-table-column>
                <el-table-column prop="Creator" label="创建人"></el-table-column>
                <el-table-column prop="CreateTime" label="创建时间"></el-table-column>
                <el-table-column prop="Updator" label="修改人"></el-table-column>
                <el-table-column prop="UpdateTime" label="修改时间"></el-table-column>
                <el-table-column width="260" prop="operation" label="操作">
                    <template slot-scope="{ row }">
                        <el-button v-if="row.Status != 1" type="text" size="small" @click="del(row.ID)">删除</el-button>
                    </template>
                </el-table-column>
            </template>
        </customTable>
        <el-dialog width="600px" title="项目映射" :visible.sync="showMap">
            <el-form :model="map">
                <el-form-item label="MallID" label-width="100px">
                    <el-input v-model="map.MallID" autocomplete="off"></el-input>
                </el-form-item>
                <el-form-item label="项目名称" label-width="100px">
                    <el-input v-model="map.Name" autocomplete="off"></el-input>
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
import { GetMallMapperList, saveMallMap, delMallMap } from "@/api/interface"
import customTable from "@/components/customTableV2";
import customLayout from "@/components/customLayout";

export default {
    components: {
        customLayout,
        customTable
    },
    data() {
        return {
            searchData: {
                MallID: null,
                MallName: ""
            },
            showMap: false,
            map: {
                ID: null,
                Name: null,
                MallID: null
            }
        };
    },
    mounted() {
    },
    methods: {
        GetMallMapperList: GetMallMapperList,
        del(id) {
            this.$confirm("此操作将会删除该配置吗, 是否确认删除?", "提示", {
                confirmButtonText: "确定",
                cancelButtonText: "取消",
                type: "warning"
            }).then(() => {
                delMallMap({ ID: id }).then(res => {
                    if (res.d) {
                        this.$message.success("删除成功")
                        this.$refs.customTab.getList();
                    } else {
                        this.$message.console.error(res.e)
                    }
                })
            })
        },
        add() {
            this.map = {
                ID: null,
                Name: null,
                MallID: null
            }
            this.showMap = true
        },
        save() {
            saveMallMap(this.map).then(res => {
                if (res.m == 1 && res.d) {
                    this.$refs.customTab.getList();
                    this.$message.success("保存成功")
                    this.showMap = false
                }
            })
        }
    },
    watch: {
    }
};
</script>

<style>
.div {
    width: 80%;
    text-align: center;
    margin-left: 10%;
}

.el-row {
    margin-top: 10px;
}

.el-input {
    width: 80%;
}
</style>