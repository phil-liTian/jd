<template>
    <customLayout>
        <div class="div">
            <el-row>
                <el-col :span="5">标准MallID</el-col>
                <el-col :span="5">项目MallID</el-col>
                <el-col :span="5">线下CrmMallID </el-col>
                <el-col :span="5">商场（集团）名称</el-col>
                <el-col :span="4">操作</el-col>
            </el-row>
            <el-row v-for="i, index in CRMMallConfig.MallcooCRMConfigValues"
                :key="`${i.MallID}_${i.MapperMallID}_${i.CrmMallID}_${i.MallName}`">
                <el-col :span="5"><el-input v-model="i.MallID"></el-input></el-col>
                <el-col :span="5"><el-input v-model="i.MapperMallID"></el-input></el-col>
                <el-col :span="5"><el-input v-model="i.CrmMallID"></el-input> </el-col>
                <el-col :span="5"><el-input v-model="i.MallName"></el-input></el-col>
                <el-col :span="4"> <el-button type="text" size="small" @click="del(index)">删除</el-button></el-col>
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
import { getThirdMallcardConfig, saveThirdMallcardConfig } from "@/api/interface"
import customLayout from "@/components/customLayout";

export default {
    components: {
        customLayout
    },
    data() {
        return {
            CRMMallConfig: {}
        };
    },
    mounted() {
        this.load()
    },
    methods: {
        load() {
            getThirdMallcardConfig({}).then(response => {
                if (response.m == 1) {
                    this.CRMMallConfig = response.d;
                }
            });
        },
        del(index) {
            this.CRMMallConfig.MallcooCRMConfigValues.splice(index, 1);
        },
        add() {
            this.CRMMallConfig.MallcooCRMConfigValues.push({
                MallID: null,
                MapperMallID: null,
                CrmMallID: null,
                MallName: null,
                remark: null
            })
        },
        save() {
            saveThirdMallcardConfig(this.CRMMallConfig).then(res => {
                if (res.m == 1 && res.d) {
                    this.load()
                    this.$message.success("保存成功")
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