<template>
    <customLayout>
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
                            <el-form-item label="接口类型">
                                <el-select style="width: 100%" v-model="searchData.HttpMessageType" placeholder="请选择"
                                    clearable filterable>
                                    <el-option v-for="item in HttpMessageTypeList" :key="item.Value" :label="item.Name"
                                        :value="item.Value">
                                    </el-option>
                                </el-select>
                            </el-form-item>
                        </el-col>
                        <el-col :span="6">
                            <el-form-item label="接口名称">
                                <el-input v-model="searchData.Method" placeholder="请输入接口名称"> </el-input>
                            </el-form-item>
                        </el-col>
                        <el-col :span="6">
                            <el-form-item label="接口状态">
                                <el-select style="width: 100%" v-model="searchData.status" placeholder="请选择" clearable
                                    filterable>
                                    <el-option v-for="item in MethodStatus" :key="item.Value" :label="item.Name"
                                        :value="item.Value">
                                    </el-option>
                                </el-select>
                            </el-form-item>
                        </el-col>
                    </el-row>
                    <el-row>
                        <el-col :span="6">
                            <el-form-item label="供应商">
                                <el-input v-model="searchData.Supplier" placeholder="请输入供应商"> </el-input>
                            </el-form-item>
                        </el-col>
                        <el-col :span="6">
                            <el-form-item label="第三方接口名称">
                                <el-input v-model="searchData.thirdMethodName" placeholder="请输入第三方接口名称"> </el-input>
                            </el-form-item>
                        </el-col>
                        <el-col :span="6">
                            <el-form-item label="接口地址">
                                <template #label>
                      接口域名
                      <el-tooltip content="访问接口的域名，不需要端口号" placement="top">
                      <i class="el-icon-question" style="cursor: pointer;"></i>
                      </el-tooltip>
                    </template>
                                <el-input v-model="searchData.Url" placeholder="请输入接口域名"> </el-input>
                            </el-form-item>
                        </el-col>
                    </el-row>
                </el-form>
            </template>
            <template #ActionBtn>
                <el-button plain size="small" @click="goTo('/interface/InterfaceDetail', { id: '', look: false })"
                    type="primary">新增</el-button>
                <el-button plain size="small" @click="goTo('/interface/HttpConfigList')" type="primary">配置列表</el-button>
                <el-button plain size="small" @click="goTo('/httpWatch/MeltdownContacts')"
                    type="primary">熔断联系人</el-button>
                <el-button plain size="small" @click="goTo('/monitor/logList')" type="primary">日志</el-button>
            </template>

            <template #TableContent>
                <el-table-column width="200" fixed prop="id" label="商场">
                    <template slot-scope="{ row }">
                        [{{ row.MallID }}]{{ row.MallName }}
                    </template>
                </el-table-column>
                <el-table-column width="150" prop="Method" fixed label="接口名称">
                    <template slot-scope="{ row }">
                        <el-button type="text" size="small"
                        @click="goTo('/monitor/logList', { mallid: row.MallID,method:row.Method})">{{ row.Method
                            }}</el-button>
                    </template>
                </el-table-column>
                <el-table-column width="120" prop="Supplier" label="供应商">
                    <template slot-scope="{ row }">
                        <el-button type="text" size="small"
                        @click="goTo('/monitor/logList', { mallid: row.MallID,supplier:row.Supplier})">{{ row.Supplier
                            }}</el-button>
                    </template>
                </el-table-column>
                <el-table-column width="150" prop="ThirdMethodName" label="第三方接口名称"></el-table-column>
                <el-table-column width="150" prop="end" label="请求类型/超时时间">
                    <template slot-scope="{ row }">
                        {{ row.txtInterfaceType }}【{{ row.TimeOut }}】
                    </template>
                </el-table-column>
                <el-table-column width="80" prop="txtHttpMessageType" label="接口用途"></el-table-column>
                <el-table-column width="150" prop="Description" label="描述">
                    <template slot-scope="{ row }">
                        <el-tooltip class="item" effect="dark" :content="row.Description" placement="top">
                            <span>{{ row.Description ? formatEllipsis(row.Description, 16) : "" }}</span>
                        </el-tooltip>
                    </template>
                </el-table-column>
                <el-table-column width="60" prop="StatusDesc" label="状态"></el-table-column>
                <el-table-column width="170" prop="end" label="创建人/创建时间">
                    <template slot-scope="{ row }">
                        {{ row.CreateUser }}<br>{{ row.CreateTime }}
                    </template>
                </el-table-column>
                <el-table-column width="170" prop="end" label="修改人/修改时间">
                    <template slot-scope="{ row }">
                        {{ row.LastUpdateUser }}<br>{{ row.LastUpdateTime }}
                    </template>
                </el-table-column>
                <el-table-column fixed="right" width="260" prop="operation" label="操作">
                    <template slot-scope="{ row }">
                        <el-button type="text" size="small"
                            @click="goTo('/interface/InterfaceDetail', { id: row.ID, look: true })">查看</el-button>
                        <el-button type="text" size="small"
                            @click="goTo('/interface/InterfaceDetail', { id: row.ID, look: false })">编辑</el-button>
                        <el-button type="text" size="small" @click="clone(row.ID)">克隆</el-button>
                        <el-button v-if="row.Status == 1" type="text" size="small"
                            @click="changeStatus(row.ID, 0)">冻结</el-button>
                        <el-button v-if="row.Status == 1" type="text" size="small"
                            @click="changeStatus(row.ID, 2)">禁用</el-button>
                        <el-button v-if="row.Status != 1" type="text" size="small"
                            @click="changeStatus(row.ID, 1)">恢复</el-button>
                        <el-button v-if="row.Status != 1" type="text" size="small" @click="del(row.ID)">删除</el-button>
                    </template>
                </el-table-column>
            </template>
        </customTable>
    </customLayout>
</template>

<script>
import customLayout from "@/components/customLayout";
import customTable from "@/components/customTableV2";
import { formatEllipsis } from "@/utils/formatEllipsis";
import MallSelect from "@/components/mallSelect";

import {
    GetHttpMessageList, changeMessageConfigStatus, delMessageConfig, Clone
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
                { Value: 1, Name: "车场" },
                { Value: 2, Name: "其他" },
                { Value: 3, Name: "礼品" },
                { Value: 4, Name: "缴费" }
            ],
            MethodStatus: [
                { Value: -1, Name: "删除" },
                { Value: 0, Name: "冻结" },
                { Value: 1, Name: "启用" },
                { Value: 2, Name: "禁用" }
            ],
            searchData: {
                httpMessageType: null,
                thirdMethodName: null,
                status: null,
                Method: null,
                Supplier: null,
                Url: null,
                MallID: null,
                doSearch:false
            },
        };
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    methods: {
        queryList: GetHttpMessageList,
        formatEllipsis: formatEllipsis,
        goTo: goTo,
        changeStatus(id, status) {
            changeMessageConfigStatus({ ID: id, status: status }).then(res => {
                if (res.d) {
                    this.$message.success("状态调整成功")
                    this.$refs.customTab.getList()
                } else {
                    this.$message.error(res.e)
                }
            })
        },
        del(id) {
            this.$confirm("此操作将会删除该配置吗, 是否确认删除?", "提示", {
                confirmButtonText: "确定",
                cancelButtonText: "取消",
                type: "warning"
            }).then(() => {
                delMessageConfig({ ID: id }).then(res => {
                    if (res.d) {
                        this.$message.success("删除成功")
                        this.$refs.customTab.getList()
                    } else {
                        this.$message.error(res.e)
                    }
                })
            })


        },
        clone(id) {
            Clone({ ID: id }).then(res => {
                if (res.d) {
                    this.$message.success("克隆成功")
                    this.$refs.customTab.getList()
                } else {
                    this.$message.error(res.e)
                }
            })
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