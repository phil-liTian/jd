<template>
    <customLayout>
        <div class="div">
            <el-row>
                <el-col :span="7">测试环境后台MallID</el-col>
                <el-col :span="7">虚拟MallID</el-col>
                <el-col :span="7">备注 </el-col>
                <el-col :span="3">操作</el-col>
            </el-row>
            <el-row v-for="i, index in MallMapConfig.XmlConfigNameValues"
                :key="index">
                <el-col :span="7"><el-input v-model="i.Name"></el-input></el-col>
                <el-col :span="7"><el-input v-model="i.Value"></el-input></el-col>
                <el-col :span="7"><el-input v-model="i.Description"></el-input> </el-col>
                <el-col :span="3"> <el-button type="text" size="small" @click="del(index)">删除</el-button></el-col>
            </el-row>
            <el-row>
                <el-button style="width: 40%;" round @click="add">添加</el-button>
                <el-button style="width: 40%;" round @click="save">保存</el-button>
            </el-row>
            <el-row>
            </el-row>

        </div>
    </customLayout>
</template>

<script>
import { MallIDMapperList, saveMallIDMapper } from "@/api/interface"
import customLayout from "@/components/customLayout";

export default {
    components: {
        customLayout
    },
    data() {
        return {
            MallMapConfig: {
                XmlConfigNameValues: []
            }
        };
    },
    mounted() {
        this.load()
    },
    methods: {
        load() {
            MallIDMapperList({}).then(response => {
                if (response.m == 1) {
                    this.MallMapConfig = response.d;
                }
            });
        },
        add() {
            this.MallMapConfig.XmlConfigNameValues.push({
                Name: null,
                Value: null,
                Description: null
            })
        },
        save() {
            saveMallIDMapper(this.MallMapConfig).then(res => {
                if (res.m == 1 && res.d) {
                    this.load()
                    this.$message.success("保存成功")
                }
            })
        }, del(index) {
            this.MallMapConfig.XmlConfigNameValues.splice(index, 1);
        },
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