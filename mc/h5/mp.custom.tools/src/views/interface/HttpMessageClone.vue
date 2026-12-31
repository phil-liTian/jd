<template>
    <customLayout>
        <el-form class="form" ref="form" :model="form" label-width="200px" size="large">
            <el-row>
                <el-col :span="10">
                    <el-form-item label="原商场" prop="MallID"
                        :rules="{ required: true, message: '请选择商场', trigger: 'blur' }">
                        <el-select style="width: 100%" v-model="form.MallID" placeholder="请选择" clearable filterable>
                            <el-option v-for="item in mallList" :key="item.MallID"
                                :label="'[' + item.MallID + ']' + item.MallName" :value="item.MallID">
                            </el-option>
                        </el-select>
                    </el-form-item>
                </el-col>
                <el-col :span="10">
                    <el-form-item label="接口名称" prop="methods">
                        <!-- <el-input style="width: 100%" clearable v-model="form.methods" placeholder="请输入接口名称"></el-input> -->
                        <el-select allow-create multiple style="width: 100%" v-model="form.methods" placeholder="请选择接口名称"
                            clearable filterable>

                        </el-select>
                    </el-form-item>
                </el-col>
            </el-row>

            <el-row>
                <el-col :span="10">
                    <el-form-item label="接口地址" prop="MethodUrl">
                        <el-input style="width: 100%" clearable v-model="form.MethodUrl"
                            placeholder="请输入接口地址"></el-input>
                    </el-form-item>
                </el-col>
                <el-col :span="10">
                    <el-form-item label="是否覆盖" prop="IfOverride">
                        <el-checkbox v-model="form.IfOverride"></el-checkbox>
                    </el-form-item>
                </el-col>
            </el-row>
            <el-row>
                <el-col :span="20">
                    <el-form-item label="目标商场" prop="tagMallids"
                        :rules="{ required: true, message: '请选择商场', trigger: 'blur' }">
                        <el-select multiple style="width: 100%" v-model="form.tagMallids" placeholder="请选择" clearable
                            filterable>
                            <el-option v-for="item in mallList" :key="item.MallID"
                                :label="'[' + item.MallID + ']' + item.MallName" :value="item.MallID">
                            </el-option>
                        </el-select>
                    </el-form-item>
                </el-col>

            </el-row>
            <el-form-item>
                <el-button type="primary" @click="onSubmit">克隆</el-button>
            </el-form-item>
        </el-form>
    </customLayout>
</template>

<script>
import { Clones } from "@/api/interface"
import { GetMallList } from "@/api/customtools";
import customLayout from "@/components/customLayout";

export default {
    components: {
        customLayout
    },
    data() {
        return {
            form: {
                tagMallids: [],
                methods: [],
                MethodUrl: null,
                IfOverride: false,
                MallID: null
            },
            mallList: []
        };
    },
    mounted() {
        GetMallList({}).then(response => {
            if (response.m == 1) {
                this.mallList = response.d;
            }
        });

    },
    methods: {
        onSubmit() {
            this.$refs["form"].validate(valid => {
                if (valid) {
                    Clones(this.form).then(res => {
                        if (res.d) {
                            this.$message.success("克隆成功");
                            setTimeout(() => {
                                window.close()
                            }, 800);
                        } 
                    })

                }
            });
        }
    },
    watch: {
    }
};
</script>

<style>
.form {
    margin-top: 10px;
}
</style>