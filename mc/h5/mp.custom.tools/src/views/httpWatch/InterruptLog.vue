<template>
    <customLayout customTitle="熔断预警短信记录">
        <customTable ref="customTab" v-model="searchData" :SearchFun="queryList">
            <template #SearchContent>
                <el-form ref="form" label-width="120px" size="large">
                    <el-row>
                        <el-col :span="6">
                            <el-form-item label="商场">
                                <mall-select v-model="searchData.MallID"></mall-select>
                                <!-- <el-select style="width: 100%" v-model="searchData.MallID" placeholder="请选择" clearable
                                    filterable>
                                    <el-option v-for="item in mallList" :key="item.MallID"
                                        :label="'[' + item.MallID + ']' + item.MallName" :value="item.MallID">
                                    </el-option>
                                </el-select> -->
                            </el-form-item>
                        </el-col>
                        <el-col :span="6">
                            <el-form-item label="日志类型">
                                <el-select style="width: 100%" @change="$refs.customTab.getList()" v-model="searchData.logType" placeholder="请选择">
                                    <el-option label="预警日志" :value="0"> </el-option>
                                    <el-option label="熔断日志" :value="1"> </el-option>
                                </el-select>
                            </el-form-item>
                        </el-col>
                        <el-col :span="6">
                            <el-form-item label="开始时间">
                                <el-date-picker value-format="yyyy-MM-dd HH:mm:ss" v-model="searchData.startTime"
                                    type="datetime" placeholder="选择日期时间">
                                </el-date-picker>
                            </el-form-item>
                        </el-col>
                        <el-col :span="6">
                            <el-form-item label="结束时间">
                                <el-date-picker value-format="yyyy-MM-dd HH:mm:ss" v-model="searchData.endTime"
                                    type="datetime" placeholder="选择日期时间">
                                </el-date-picker>
                            </el-form-item>
                        </el-col>
                        
                    </el-row>
                </el-form>
            </template>

            <template #TableContent>
                <el-table-column width="80" prop="MallID" label="商场ID"></el-table-column>
                <el-table-column prop="Message" label="信息"></el-table-column>
                <el-table-column width="80" prop="HttpMessageType" label="接口类型">
                    <template slot-scope="{ row }">
                        {{ HttpMessageTypeList2[row.HttpMessageType] }}
                    </template>
                </el-table-column>
                <el-table-column width="150" prop="MethodName" label="接口描述"></el-table-column>
                <el-table-column width="100"  label="异常类型">
                    <template slot-scope="{ row }">
                        {{ errorType[row.ErrorType] }}
                    </template>
                </el-table-column>
                <el-table-column width="160"  label="通知人">
                    <template slot-scope="{ row }">
                        {{ row.Contacts.join(",") }}
                    </template>
                </el-table-column>
                <el-table-column width="160" v-if="searchData.logType == 0" prop="CreateTime"
                    label="通知时间"></el-table-column>
                <el-table-column width="160" v-if="searchData.logType == 1" prop="CreateTime"
                    label="熔断时间"></el-table-column>
                <el-table-column width="100" v-if="searchData.logType == 1" prop="RestorerName"
                    label="恢复账号"></el-table-column>
                <el-table-column width="160" v-if="searchData.logType == 1" prop="RestoreTime"
                    label="恢复时间"></el-table-column>
            </template>
        </customTable>
    </customLayout>
</template>

<script>
import customLayout from "@/components/customLayout";
import customTable from "@/components/customTableV2";
import MallSelect from "@/components/mallSelect";
import {
    getInterruptLogList
} from "@/api/interface";
import { GetMallList } from "@/api/customtools";

import { goTo } from "@/utils"

import {
    mapGetters
} from "vuex";

export default {
    components: {
        customTable,
        customLayout,
        MallSelect
    },
    mounted: function () {
        // this.searchData.logType = this.$route.params.type
        // if (this.$route.params.type == 1) {
        //     document.title = "熔断记录查询";
        // } else {
        //     document.title = "预警短信记录";
        // }
        GetMallList({}).then(response => {
            if (response.m == 1) {
                this.mallList = response.d;
                this.searchData.MallID=response.d[0].MallID
                this.searchData.doSearch=true
                this.$refs.customTab.getList(1);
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
            errorType: {
                BusinessError: "业务异常",
                CTimeOutWaring: "连续超时告警",
                TimeOut: "接口超时"
            },
            searchData: {
                startTime: null,
                endTime: null,
                logType: 1,
                MallID: null,
                doSearch:false
            },
        };
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    methods: {
        queryList: getInterruptLogList,
        goTo: goTo,
        ContactsToString(Contact) {
            return `${this.HttpMessageTypeList2[Contact.HttpMessageType]}|${Contact.Job}|${Contact.Name}|${Contact.Mobile}`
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