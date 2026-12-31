<template>
    <customLayout>
        <el-form ref="form" style="width: 60%; margin-left: 10%; margin-top: 30px;" :model="form" label-width="80px">
            <el-form-item label="项目">
                <el-select style="width: 50%" v-model="form.MallID" placeholder="请选择" clearable filterable>
                    <el-option v-for="item in mallList" :key="item.MallID"
                        :label="'[' + item.MallID + ']' + item.MallName" :value="item.MallID">
                    </el-option>
                </el-select>
            </el-form-item>
            <el-form-item label="发送渠道">
                <el-select style="width: 50%" v-model="form.SendMsgType" placeholder="请选择发送渠道">
                    <el-option v-for="item in SendMsgType" :key="item.Value" :label="item.Name"
                        :value="item.Value"></el-option>
                </el-select>
            </el-form-item>
            <el-form-item label="联系人">
                <el-button type="text" size="small" @click="add()">新增</el-button>
                <el-table :data="form.HttpMessageWatchDatas">
                    <el-table-column label="接口类型">
                        <template slot-scope="{row}">
                            <el-select style="width: 100%" v-model="row.HttpMessageType" placeholder="请选择发送渠道">
                                <el-option v-for="item in HttpMessageTypeList" :key="item.Value" :label="item.Name"
                                    :value="item.Value"></el-option>
                            </el-select>
                        </template>
                    </el-table-column>
                    <el-table-column label="职务">
                        <template slot-scope="{row}">
                            <el-input v-model="row.Job" placeholder="请输入职务"> </el-input>
                        </template>
                    </el-table-column>
                    <el-table-column label="姓名">
                        <template slot-scope="{row}">
                            <el-input v-model="row.Name" placeholder="请输入姓名"> </el-input>
                        </template>
                    </el-table-column>
                    <el-table-column label="手机号">
                        <template slot-scope="{row}">
                            <el-input v-model="row.Mobile" placeholder="请输入姓名"> </el-input>
                        </template>
                    </el-table-column>
                    <el-table-column label="邮箱">
                        <template slot-scope="{row}">
                            <el-input v-model="row.Email" placeholder="请输入邮箱"> </el-input>
                        </template>
                    </el-table-column>
                    <el-table-column label="操作">
                        <template slot-scope="{$index}">
                            <el-button type="text" size="small" @click="del($index)">删除</el-button>
                        </template>
                    </el-table-column>
                </el-table>
            </el-form-item>

            <el-form-item>
                <el-button @click="save" type="primary">保存</el-button>
                <el-button @click="cancel">取消</el-button>
            </el-form-item>
        </el-form>
    </customLayout>
</template>

<script>
import customLayout from "@/components/customLayout";
import {
    getHttpMessageWatchDetail, saveHttpMessageWatch
} from "@/api/interface";
import { GetMallList } from "@/api/customtools";

import {
    mapGetters
} from "vuex";

export default {
    components: {
        customLayout
    },
    mounted: function () {
        if (this.$route.query.id) {
            getHttpMessageWatchDetail({ ID: this.$route.query.id }).then(res => {
                this.form = res.d
                this.mallList = [{
                    MallID: res.d.MallID,
                    MallName: res.d.MallName,
                }]
            })
        } else {
            GetMallList({}).then(response => {
                if (response.m == 1) {
                    this.mallList = response.d;
                }
            })
        }
    },
    data() {
        return {
            form: {
                MallID: null,
                MallName: null,
                SendMsgType: 0,
                HttpMessageWatchDatas: [
                    {
                        HttpMessageType: 0,
                        Job: null,
                        Name: null,
                        Mobile: null,
                        Email: null,
                        CreateTime: null
                    }
                ],
                ID: null
            },
            mallList: [],
            HttpMessageTypeList: [
                { Value: 0, Name: "会员" },
                { Value: 1, Name: "车场" },
                { Value: 2, Name: "其他" }
            ],
            SendMsgType: [
                { Value: 0, Name: "验证短信" },
                { Value: 2, Name: "单发营销短信" }
            ]
        };
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    methods: {
        add() {
            this.form.HttpMessageWatchDatas.push({
                HttpMessageType: 0,
                Job: null,
                Name: null,
                Mobile: null,
                Email: null,
                CreateTime: null
            })
        },
        del(index) {
            this.form.HttpMessageWatchDatas.splice(index, 1);
        },
        cancel(){
            window.close()
        },
        save(){
            saveHttpMessageWatch(this.form).then(res=>{
                if(res.m==1){
                    this.$message.success("保存成功")
                    setTimeout(() => {
                        this.cancel()
                    }, 500);
                }
            })
        }
    }
};
</script>

<style scoped>
.upload-demo {
    display: inline-block;
    margin: 0 10px;
}
</style>