<template>
    <customLayout>
        <customTable ref="customTab" v-model="searchData" :SearchFun="queryList">
            <template #SearchContent>
                <el-form ref="form" label-width="120px" size="large">
                    <el-row>
                        <el-col :span="6">
                            <el-form-item label="商场">
                                <el-select style="width: 100%" v-model="searchData.MallID" placeholder="请选择" clearable
                                    filterable>
                                    <el-option v-for="item in mallList" :key="item.MallID"
                                        :label="'[' + item.MallID + ']' + item.MallName" :value="item.MallID">
                                    </el-option>
                                </el-select>
                            </el-form-item>
                        </el-col>
                    </el-row>
                </el-form>
            </template>
            <template #ActionBtn>
                <el-button plain size="small" @click="goTo('/httpWatch/ContactDetail', { id: '' })"
                    type="primary">新增联系人</el-button>
            </template>

            <template #TableContent>
                <el-table-column prop="MallID" label="MallID"></el-table-column>
                <el-table-column prop="MallName" label="商场"></el-table-column>
                <el-table-column prop="SendMsgType" label="发送渠道">
                    <template slot-scope="{ row }">
                        {{ row.SendMsgType == 0 ? "验证短信" : "" }}
                        {{ row.SendMsgType == 2 ? "单发营销短信" : "" }}
                    </template>
                </el-table-column>
                <el-table-column prop="MallName" label="联系人">
                    <template slot-scope="{ row }">
                        <p v-for="Contact in  row.HttpMessageWatchDatas"
                            :key="Contact.Name + Contact.Mobile + Contact.Job + Contact.HttpMessageType">
                            {{ ContactsToString(Contact) }}</p>
                    </template>
                </el-table-column>
                <el-table-column prop="end" label="创建人/创建时间">
                    <template slot-scope="{ row }">
                        {{ row.Creator }}【{{ row.CreateTime }}】
                    </template>
                </el-table-column>
                <el-table-column prop="txtHttpMessageType" label="修改人/修改时间">
                    <template slot-scope="{ row }">
                        {{ row.Updator }}【{{ row.UpdateTime }}】
                    </template>
                </el-table-column>
                <el-table-column width="150" prop="operation" label="操作">
                    <template slot-scope="{ row }">
                        <el-button type="text" size="small"
                            @click="goTo('/httpWatch/ContactDetail', { id: row.ID })">编辑</el-button>
                        <el-button type="text" size="small" @click="del(row.ID)">删除</el-button>
                    </template>
                </el-table-column>
            </template>
        </customTable>
    </customLayout>
</template>

<script>
import customLayout from "@/components/customLayout";
import customTable from "@/components/customTableV2";
import {
    getHttpMessageWatchList, delHttpMessageWatch
} from "@/api/interface";
import { GetMallList } from "@/api/customtools";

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
        GetMallList({}).then(response => {
            if (response.m == 1) {
                this.mallList = response.d;
            }
        })
    },
    data() {
        return {
            mallList: [],
            HttpMessageTypeList: [
                { Value: 0, Name: "会员" },
                { Value: 1, Name: "车场" }
            ],
            HttpMessageTypeList2: {
                0: "会员",
                1: "会员",
                2: "其他",
                3: "礼品",
                4: "缴费",
            },
            searchData: {
                HttpMessageType: null,
                HasHttpWatch: null,
                MallID: null,
            },
        };
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    methods: {
        queryList: getHttpMessageWatchList,
        goTo: goTo,
        ContactsToString(Contact) {
            return `${this.HttpMessageTypeList2[Contact.HttpMessageType]}|${Contact.Job}|${Contact.Name}|${Contact.Mobile}`
        },
        del(id) {
            this.$confirm(`确定删除该商场的熔断联系人?`, "提示", {
                confirmButtonText: "确定",
                cancelButtonText: "取消",
                type: "warning"
            })
                .then(() => {
                    delHttpMessageWatch({ ID: id }).then(res => {
                        if(res.m==1){
                            this.$refs.customTab.getList()
                            this.$message.success("删除成功")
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