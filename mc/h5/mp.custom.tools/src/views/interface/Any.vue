<template>
    <customLayout>
        <el-form class="form" ref="form" :model="form" label-width="200px" size="large">
            <el-row>
                <el-col :span="10">
                    <el-form-item label="商场" prop="MallID"
                        :rules="{ required: true, message: '请选择商场', trigger: 'blur' }">
                        <!-- <el-select style="width: 100%" v-model="form.MallID" placeholder="请选择" clearable filterable>
                            <el-option v-for="item in mallList" :key="item.MallID"
                                :label="'[' + item.MallID + ']' + item.MallName" :value="item.MallID">
                            </el-option>
                        </el-select> -->
                        <mall-select v-model="form.MallID"></mall-select>
                    </el-form-item>
                </el-col>

            </el-row>
            <el-row>
                <el-col :span="10">
                    <el-form-item label="接口名称" prop="Method"
                        :rules="{ required: true, message: '请输入接口名称', trigger: 'blur' }">
                        <el-input v-model="form.Method" clearable></el-input>

                    </el-form-item>
                </el-col>
            </el-row>
            <el-row>
                <el-col :span="9">
                    <el-form-item label="参数" prop="ValueArgs">
                        <el-row>
                            <el-link type="primary" @click="form.ValueArgs.push('')">添加参数</el-link>
                        </el-row>
                        <el-row v-for="arg, index in  form.ValueArgs" :key="index">
                            <el-col :span="23">
                                <el-input v-model="form.ValueArgs[index]" clearable></el-input>
                            </el-col>
                            <el-col :span="1">
                                <div class="action">
                                    <i class="el-icon-remove-outline" @click="form.ValueArgs.splice(index, 1)"></i>
                                </div>
                            </el-col>
                        </el-row>
                    </el-form-item>
                </el-col>

            </el-row>
            <el-row>
                <el-col :span="10">
                    <el-form-item label="调用模式" prop="Mode">
                        <el-select style="width: 100%" v-model="form.Mode" placeholder="请选择" clearable filterable>
                            <el-option label="Any" :value="0"></el-option>
                            <el-option label="AnyMallCard" :value="1"></el-option>
                        </el-select>

                    </el-form-item>
                </el-col>
            </el-row>
            <el-form-item>
                <el-button type="primary" @click="onSubmit">调用</el-button>
            </el-form-item>
            <el-row>
                <el-col :span="18">
                    <div class="code">
                        <CustomCode theme="okaidia" language="json" v-show="response.d.Code == 1"
                            :code="response.d.Json">
                        </CustomCode>
                        <div style="color: red;">{{ response.d.Message }}</div>
                    </div>
                </el-col>
            </el-row>
        </el-form>
    </customLayout>
</template>

<script>

import { Any } from "@/api/interface"
import { GetMallList } from "@/api/customtools";
import customLayout from "@/components/customLayout";
import CustomCode from "@/components/code";
import MallSelect from "@/components/mallSelect";
export default {
    components: {
        customLayout, CustomCode,MallSelect
    },
    data() {
        return {
            form: {
                MallID: null,
                Method: null,
                Mode: 0,
                ValueArgs: []
            },
            mallList: [],
            response: {
                "m": 1,
                "d": {
                    "Message": null,
                    "Code": 0,
                    "Json": ""
                },
                "e": ""
            }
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
                    Any(this.form).then(res => {
                        this.response = res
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

.action {
    margin-top: 3px;
}

.action i {
    font-size: 25px;
    margin-bottom: 15px;
    color: #606266;
    transition: color .15s linear;
}

.code {
    margin-left: 10%;
    height: 600px;
    overflow-y: scroll;
}
</style>