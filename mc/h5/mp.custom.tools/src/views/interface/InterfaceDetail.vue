<template>
    <customLayout :look="look">
        <el-form class="form" ref="form" :model="form" label-width="200px" size="large">
            <el-row>
                <el-col :span="10">
                    <el-form-item label="商场" prop="MallID"
                        :rules="{ required: true, message: '请选择商场', trigger: 'blur' }">
                        <el-select style="width: 100%" v-model="form.MallID" placeholder="请选择" clearable filterable>
                            <el-option v-for="item in mallList" :key="item.MallID"
                                :label="'[' + item.MallID + ']' + item.MallName" :value="item.MallID">
                            </el-option>
                        </el-select>
                    </el-form-item>
                </el-col>
                <el-col :span="10">
                    <el-form-item label="接口用途" prop="HttpMessageType"
                        :rules="{ required: true, message: '请选择接口用途', trigger: 'blur' }">
                        <el-select style="width: 100%" v-model="form.HttpMessageType" placeholder="请选择" clearable
                            filterable>
                            <el-option v-for="item in HttpMessageTypeList" :key="item.Value" :label="item.Name"
                                :value="item.Value">
                            </el-option>
                        </el-select>
                    </el-form-item>
                </el-col>
            </el-row>

            <el-row>
                <el-col :span="10">
                    <el-form-item label="接口名称" prop="Method"
                        :rules="{ required: true, message: '请输入接口名称', trigger: 'blur' }">
                        <el-select v-model="form.Method" filterable clearable allow-create default-first-option
                            placeholder="请选择" style="width: 100%">
                            <el-option v-for="item in methodNameList" :key="item.Name" :label="item.Name"
                                :value="item.Name">
                                <span style="float: left">{{ item.Name }}</span>
                                <span style="float: right; color: #8492a6; font-size: 13px">{{ item.Desc }}</span>
                            </el-option>
                        </el-select>
                    </el-form-item>
                </el-col>
                <el-col :span="10">
                    <el-form-item label="接口描述" prop="Description"
                        :rules="{ required: true, message: '请输入接口描述', trigger: 'blur' }">
                        <el-input v-model="form.Description" placeholder="请输入接口描述"> </el-input>
                    </el-form-item>
                </el-col>
            </el-row>

            <el-row>
                <el-col :span="10">
                    <el-form-item label="请求类型" prop="InterfaceType"
                        :rules="{ required: true, message: '请求类型', trigger: 'blur' }">
                        <el-select size="medium" v-model="form.InterfaceType" placeholder="请选择" style="width: 100%">
                            <el-option v-for="item in httpMethodList" :key="item.Value" :label="item.Name"
                                :value="item.Value">
                            </el-option>
                        </el-select>
                    </el-form-item>
                </el-col>
                <el-col :span="10">
                    <el-form-item label="内容类型" prop="ContentType"
                        :rules="{ required: false, message: '请输入内容类型', trigger: 'blur' }">
                        <el-select v-model="form.ContentType" filterable clearable allow-create default-first-option
                            placeholder="请选择" style="width: 100%">
                            <el-option v-for="item in contentTypeList" :key="item" :label="item" :value="item">
                            </el-option>
                        </el-select>
                    </el-form-item>
                </el-col>
            </el-row>

            <el-row>
                <el-col :span="10">
                    <el-form-item label="第三方接口名称" prop="ThirdMethodName"
                        :rules="{ required: true, message: '请输入第三方接口名称', trigger: 'blur' }">
                        <el-input v-model="form.ThirdMethodName" placeholder="请输入第三方接口名称">
                        </el-input>
                    </el-form-item>
                </el-col>
                <el-col :span="10">
                    <el-form-item label="供应商" prop="Supplier"
                        :rules="{ required: true, message: '请输入接口供应商', trigger: 'blur' }">
                        <el-input v-model="form.Supplier" placeholder="请输入接口供应商"> </el-input>
                    </el-form-item>
                </el-col>
            </el-row>

            <el-row>
                <el-col :span="20">
                    <el-form-item label="接口地址" prop="Url"
                        :rules="{ required: true, message: '请输入接口地址', trigger: 'blur' }">
                        <el-input placeholder="请输入接口地址" v-model="form.Url">
                            <!-- <template slot="prepend">{domain}</template> -->
                        </el-input>
                    </el-form-item>
                </el-col>
            </el-row>

            <el-row v-if="form.InterfaceType != 1">
                <el-col :span="20">
                    <el-form-item label="接口请求内容" prop="WebServiceTemplate"
                        :rules="{ required: false, message: '请输入接口请求内容', trigger: 'blur' }">
                        <el-input v-model="form.WebServiceTemplate" type="textarea" :rows="10"
                            :autosize="{ minRows: 5, maxRows: 20 }" placeholder="请输入接口请求内容">
                        </el-input>
                    </el-form-item>
                </el-col>
            </el-row>
            <el-form-item prop="InterfaceArgs" label="接口请求参数">
                <el-button type="primary" @click="addParam" icon="el-icon-plus" size="small">增加参数</el-button>
                <el-table :data="form.InterfaceArgs" style="width: 80%" empty-text="暂未配置参数">
                    <el-table-column prop="Type" label="参数类型">
                        <template slot-scope="{ row }">
                            <el-select v-model="row.Type" placeholder="请选择">
                                <el-option v-for="item in httpParaTypeList" :key="item.Value" :label="item.Name"
                                    :value="item.Value">
                                </el-option>
                            </el-select>
                        </template>
                    </el-table-column>
                    <el-table-column prop="Name" label="参数名称">
                        <template slot-scope="{ row }">
                            <el-input v-model="row.Name" placeholder="请输入参数名称"></el-input>
                        </template>
                    </el-table-column>
                    <el-table-column prop="Value" label="参数值">
                        <template slot-scope="{ row }">
                            <el-input v-model="row.Value" placeholder="请输入参数值"></el-input>
                        </template>
                    </el-table-column>
                    <el-table-column prop="PlaceHolder" label="占位标记">
                        <template slot-scope="{ row }">
                            <el-input v-model="row.PlaceHolder" placeholder="请输入占位标记"></el-input>
                        </template>
                    </el-table-column>
                    <el-table-column prop="Encoding" label="编码方式">
                        <template slot-scope="{ row }">
                            <el-input v-model="row.Encoding" placeholder="编码方式"></el-input>
                        </template>
                    </el-table-column>
                    <el-table-column prop="AutoProd" label="是否自动生成">
                        <template slot-scope="{ row }">
                            <el-switch v-model="row.AutoProd" active-color="#409EFF">
                            </el-switch>
                        </template>
                    </el-table-column>
                    <el-table-column prop="operation" label="操作" width="80" fixed="right" align="center">
                        <template slot-scope="scope">
                            <el-button type="text" size="medium" @click="delParam(scope.$index)">删除</el-button>
                        </template>
                    </el-table-column>
                </el-table>
            </el-form-item>


            <el-row>
                <el-col :span="10">
                    <el-form-item label="是否判断返回结果" prop="IsValid">
                        <el-checkbox v-model="form.IsValid"></el-checkbox>
                    </el-form-item>
                </el-col>
                <el-col :span="10" v-if="form.IsValid">
                    <el-form-item label="正确结果路径" prop="ResultPath"
                        :rules="{ required: false, message: '请输入正确结果路径', trigger: 'blur' }">
                        <el-input v-model="form.ResultPath" placeholder="请输入正确结果路径"> </el-input>
                    </el-form-item>
                </el-col>
            </el-row>
            <el-row v-if="form.IsValid">
                <el-col :span="10">
                    <el-form-item label="正确结果" prop="TrueResult"
                        :rules="{ required: false, message: '请输入正确结果', trigger: 'blur' }">
                        <el-input v-model="form.TrueResult" placeholder="请输入正确结果"> </el-input>
                    </el-form-item>
                </el-col>
                <el-col :span="10">
                    <el-form-item label="正确结果包含" prop="TrueResultContain"
                        :rules="{ required: false, message: '请输入正确结果包含', trigger: 'blur' }">
                        <el-input v-model="form.TrueResultContain" placeholder="请输入正确结果包含"> </el-input>
                    </el-form-item>
                </el-col>
            </el-row>
            <el-row v-if="form.IsValid">
                <el-col :span="10">
                    <el-form-item label="错误结果包含" prop="FalseResultContain"
                        :rules="{ required: false, message: '请输入错误结果包含', trigger: 'blur' }">
                        <el-input v-model="form.FalseResultContain" placeholder="请输入错误结果包含">
                        </el-input>
                    </el-form-item>
                </el-col>
                <el-col :span="10">
                    <el-form-item label="异常结果路径" prop="ExceptionPath"
                        :rules="{ required: false, message: '请输入异常结果路径', trigger: 'blur' }">
                        <el-input v-model="form.ExceptionPath" placeholder="请输入异常结果路径">
                        </el-input>
                    </el-form-item>
                </el-col>
            </el-row>
            <el-row>
                <el-col :span="20">
                    <el-form-item label="结果数据路径" prop="ResponseDataPath"
                        :rules="{ required: false, message: '请输入结果数据路径', trigger: 'blur' }">
                        <el-input v-model="form.ResponseDataPath" placeholder="请输入结果数据路径">
                        </el-input>
                    </el-form-item>
                </el-col>
            </el-row>

            <el-row>
                <el-col :span="10">
                    <el-form-item label="其他设置" prop="OtherConfig">
                        <el-checkbox v-model="form.OtherConfig"></el-checkbox>
                    </el-form-item>
                </el-col>
            </el-row>
            <div v-if="form.OtherConfig">
                <el-row>
                    <el-col :span="20">
                        <el-form-item label="Http UserAgent" prop="UserAgent"
                            :rules="{ required: false, message: '请输入Http UserAgent', trigger: 'blur' }">
                            <el-input v-model="form.UserAgent" value="" placeholder="请输入Http UserAgent">
                            </el-input>
                        </el-form-item>
                    </el-col>
                </el-row>
                <el-row>
                    <el-col :span="20">
                        <el-form-item label="Http Headers" prop="Headers"
                            :rules="{ required: false, message: '请输入Http Headers', trigger: 'blur' }">
                            <el-input v-model="form.Headers" placeholder="请输入Http Headers"> </el-input>
                        </el-form-item>
                    </el-col>
                </el-row>
                <el-row>
                    <el-col :span="20">
                        <el-form-item label="Http请求编码" prop="HttpEncoding"
                            :rules="{ required: false, message: '请输入Http请求编码', trigger: 'blur' }">
                            <el-input v-model="form.HttpEncoding" placeholder="请输入Http请求编码,例：UTF-8 | GBK | GB2312">
                            </el-input>
                        </el-form-item>
                    </el-col>
                </el-row>
                <el-row>
                    <el-col :span="20">
                        <el-form-item label="Http响应编码" prop="HttpEncodingResponse"
                            :rules="{ required: false, message: '请输入Http请求编码', trigger: 'blur' }">
                            <el-input v-model="form.HttpEncodingResponse"
                                placeholder="请输入Http响应编码,例：UTF-8 | GBK | GB2312">
                            </el-input>
                        </el-form-item>
                    </el-col>
                </el-row>
                <el-row>
                    <el-col :span="20">
                        <el-form-item label="超时时间" prop="TimeOut"
                            :rules="{ required: true, message: '请输入超时时间', trigger: 'blur' }">
                            <el-input type="number" v-model="form.TimeOut" placeholder="请输入超时时间">
                                <template slot="append">秒</template>
                            </el-input>
                        </el-form-item>
                    </el-col>
                </el-row>
                <el-row>
                    <el-col :span="10">
                        <el-form-item label="是否关闭日志" prop="IsLog"
                            :rules="{ required: false, message: '是否关闭日志', trigger: 'blur' }">
                            <el-checkbox v-model="form.IsLog"></el-checkbox>
                        </el-form-item>
                    </el-col>
                    <el-col :span="10">
                        <el-form-item label="是否不发送预警短信" prop="IsWarning"
                            :rules="{ required: false, message: '是否不发送预警短信', trigger: 'blur' }">
                            <el-checkbox v-model="form.IsWarning"></el-checkbox>
                        </el-form-item>
                    </el-col>
                </el-row>
            </div>
            <el-form-item>
                <el-button type="primary" @click="onSubmit">保存</el-button>
                <el-button class="exclude-disable" @click="Cancel">返回</el-button>
            </el-form-item>
        </el-form>
    </customLayout>
</template>

<script>

import {
    GetMethodName
} from "@/api/thirdtool";
import {
    getMessageConfigById, Update
}
    from "@/api/interface"
import { GetMallList } from "@/api/customtools";
import customLayout from "@/components/customLayout";

export default {
    components: {
        customLayout
    },
    data() {
        return {
            look: true,
            form: {
                OtherConfig: false,
                ResultPath: null,
                TrueResult: null,
                TrueResultContain: null,
                FalseResultContain: null,
                ExceptionPath: null,
                WebServiceTemplate: null,
                ContentType: null,
                UserAgent: null,
                Headers: null,
                HttpEncoding: null,
                InterfaceArgs: [],
                WsExcepitons: [],
                WSExceptionType: null,
                IsValid: false,
                LoopTime: null,
                LoopWaitTime: null,
                EncryptDLLName: null,
                IsCache: false,
                CacheSeconds: 0,
                IsLog: false,
                IsWarning: false,
                ResponseDataPath: null,
                ResponseTemplate: null,
                HttpEncodingResponse: null,
                ID: null,
                MallID: null,
                Method: null,
                InterfaceType: null,
                txtInterfaceType: null,
                HttpMessageType: null,
                txtHttpMessageType: null,
                TimeOut: 3,
                Description: null,
                MallName: null,
                Url: null,
                ThirdMethodName: null,
                Supplier: null,
                Updator: null,
                UpdateTime: null,
                Status: null,
                StatusDesc: null,
                Desc: null,
                CreateTime: null,
                CreateUser: null,
                LastUpdateUser: null,
                LastUpdateTime: null
            },
            httpMethodList: [
                { Value: 0, Name: "WebService" },
                { Value: 1, Name: "HttpGet" },
                { Value: 2, Name: "HttpPost" },
                { Value: 3, Name: "HttpPut" },
                { Value: 4, Name: "Delete" },
            ],
            methodNameList: [],
            httpParaTypeList: [
                { Value: 0, Name: "UrlOrBody" },
                { Value: 1, Name: "Url" },
                { Value: 2, Name: "Body" },
                { Value: 3, Name: "Header" }
            ],
            contentTypeList: [
                "application/json;charset=utf-8",
                "text/xml;charset=utf-8",
                "application/x-www-form-urlencoded;charset=utf-8"
            ],
            HttpMessageTypeList: [
                { Value: 0, Name: "会员" },
                { Value: 1, Name: "车场" },
                { Value: 2, Name: "其他" },
                { Value: 3, Name: "礼品" },
                { Value: 4, Name: "缴费" }
            ],
            mallList: []
        };
    },
    mounted() {
        GetMallList({}).then(response => {
            if (response.m == 1) {
                this.mallList = response.d;
            }
        });

        GetMethodName({}).then(response => {
            this.methodNameList = response.d;
        });
        if (this.$route.query.id) {
            getMessageConfigById({ ID: this.$route.query.id }).then(res => {
                res.d.OtherConfig = this.initOtherConfig(res.d)
                this.form = res.d
            })
        }
        this.look = this.$route.query.look != "false"

    },
    methods: {
        addParam() {
            this.form.InterfaceArgs.push({
                Name: "",
                Encrypt: null,
                SearchKey: null,
                Value: null,
                Encoding: null,
                PlaceHolder: null,
                Type: 0,
                AutoProd: null
            });
        },
        delParam(index) {
            this.form.InterfaceArgs.splice(index, 1);
        },
        onSubmit() {
            this.$refs["form"].validate(valid => {
                if (valid) {
                    var postData = this.form;
                    Update(postData).then(res => {
                        if (res.d) {
                            this.$message.success("保存成功");
                            setTimeout(() => {
                                window.close()
                            }, 800);
                        } else {
                            this.$message.success(res.e);
                        }
                    })

                }
            });
        },
        Cancel() {
            window.close()
        },
        initOtherConfig(form) {
            return (form.UserAgent || form.Headers || form.HttpEncoding || form.HttpEncoding || form.IsLog || form.IsWarning || (form.TimeOut != 3 && form.TimeOut != 0)) ? true : false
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