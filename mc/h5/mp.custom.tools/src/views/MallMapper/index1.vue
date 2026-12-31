<template>
    <customLayout>
        <div class="div">
            <el-row>
                <el-col :span="3"><el-button type="primary" @click="add">添加</el-button></el-col>
            </el-row>
            <el-row>
                <el-col :span="10">映射商场</el-col>
                <el-col :span="5">映射ID</el-col>
                <el-col :span="4">操作</el-col>
            </el-row>
            <el-row v-for="i in MallMapperList" :key="`${i.ID}`">
                <el-col :span="10">{{ i.Name }}</el-col>
                <el-col :span="5">{{ i.MallID }}</el-col>
                <el-col :span="4"> <el-button type="text" size="small" @click="del(i.ID)">删除</el-button></el-col>
            </el-row>
            <el-row>
            </el-row>

        </div>
        <el-dialog width="600px" title="商场映射" :visible.sync="showMap">
            <el-form :model="map">
                <el-form-item label="MallID" label-width="100px">
                    <el-input v-model="map.MallID" autocomplete="off"></el-input>
                </el-form-item>
                <el-form-item label="商场名称" label-width="100px">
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
import customLayout from "@/components/customLayout";

export default {
    components: {
        customLayout
    },
    data() {
        return {
            MallMapperList: [],
            showMap: false,
            map: {
                ID: null,
                Name: null,
                MallID: null
            }
        };
    },
    mounted() {
        this.load()
    },
    methods: {
        load() {
            GetMallMapperList({}).then(response => {
                if (response.m == 1) {
                    this.MallMapperList = response.d;
                }
            });
        },
        del(id) {
            this.$confirm("此操作将会删除该配置吗, 是否确认删除?", "提示", {
                confirmButtonText: "确定",
                cancelButtonText: "取消",
                type: "warning"
            }).then(() => {
                delMallMap({ ID: id }).then(res => {
                    if (res.d) {
                        this.$message.success("删除成功")
                        this.load()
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
                    this.load()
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