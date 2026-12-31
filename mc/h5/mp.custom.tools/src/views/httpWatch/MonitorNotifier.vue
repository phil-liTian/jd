<template>
    <customLayout>
        <customTable ref="customTab" v-model="searchData" :SearchFun="queryList" :spanMethod="objectSpanMethod">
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
                            <el-form-item label="熔断联系人">
                                <el-select style="width: 100%" v-model="searchData.HasHttpWatch" placeholder="请选择"
                                    clearable filterable>
                                    <el-option label="无" :value="0"></el-option>
                                    <el-option label="有" :value="1"></el-option>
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
                <el-table-column prop="MallID" width="100" label="MallID"></el-table-column>
                <el-table-column prop="MallName"  width="220"  label="商场"></el-table-column>
                <el-table-column prop="Type" width="100" label="接口类型"></el-table-column>
                <el-table-column prop="MallName" label="有无熔断联系人"  width="120" >
                    <template slot-scope="{ row }">
                        {{ (row.Contacts && row.Contacts.length > 0) ? "有" : "无" }}
                    </template>
                </el-table-column>
                <el-table-column prop="MallName" label="熔断联系人" >
                    <template slot-scope="{ row }">
                        <p v-for="Contact in  row.Contacts" :key="Contact.Name + Contact.Mobile + Contact.Job">
                            {{ ContactsToString(Contact) }}</p>
                    </template>
                </el-table-column>
                <el-table-column prop="SendMsgType" label="发送渠道"  width="130">
                    <template slot-scope="{ row }">
                        {{ row.SendMsgType == 0 ? "验证短信" : "" }}
                        {{ row.SendMsgType == 2 ? "单发营销短信" : "" }}
                    </template>
                </el-table-column>
                <el-table-column prop="end" label="创建人/创建时间"  width="190">
                    <template slot-scope="{ row }">
                        {{ row.Creator }}<br>{{ row.CreateTime }}
                    </template>
                </el-table-column>
                <el-table-column prop="txtHttpMessageType" label="修改人/修改时间" width="190">
                    <template slot-scope="{ row }">
                        {{ row.Updator }}<br>{{ row.UpdateTime }}
                    </template>
                </el-table-column>
                <el-table-column width="150" prop="operation" label="操作">
                    <template slot-scope="{ row }">
                        <el-button type="text" size="small"
                            @click="goTo('/httpWatch/ContactDetail', { id: row.ID })">编辑联系人</el-button>

                        <el-button type="text" size="small"  @click="goTo('/monitor/apiHealth', { mallid: row.MallID })">接口状态</el-button>
                    </template>
                </el-table-column>
            </template>
        </customTable>
    </customLayout>
</template>

<script>
import customLayout from "@/components/customLayout";
import customTable from "@/components/customTableV2";
import MallSelect from "@/components/mallSelect";

import {
    getHttpMessageWatchDetailListV2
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
                { Value: 1, Name: "车场" }
            ],
            searchData: {
                HttpMessageType: null,
                HasHttpWatch: null,
                MallID: null,
                doSearch:false
            },
            spanArr: [], // 用于存储每行每列的合并情况
        };
    },
    computed: {
        ...mapGetters(["mallId"])
    },
    methods: {
        queryList(params) {
            return getHttpMessageWatchDetailListV2(params).then(response => {
                if (response.m === 1 && response.d) {
                    // 计算合并单元格
                    this.$nextTick(() => {
                        this.getSpanArr(response.d);
                    });
                }
                return response;
            });
        },
        goTo: goTo,
        ContactsToString(Contact) {
            if (!Contact) return '';
            const job = Contact.Job == null ? '' : Contact.Job;
            const name = Contact.Name == null ? '' : Contact.Name;
            const mobile = Contact.Mobile == null ? '' : Contact.Mobile;
            if (job === '' && name === '' && mobile === '') return '';
            return `${job}|${name}|${mobile}`
        },
        // 计算合并单元格
        getSpanArr(data) {
            // 初始化 spanArr
            this.spanArr = [];
            for (let i = 0; i < data.length; i++) {
                if (i === 0) {
                    this.spanArr.push({
                        pos: 0, // 该行合并的起始位置
                        rowspan: 1 // 该行合并的行数
                    });
                } else {
                    // 判断当前行与上一行的 MallID 是否相同
                    if (data[i].MallID === data[i - 1].MallID) {
                        this.spanArr[this.spanArr.length - 1].rowspan++;
                        this.spanArr.push({
                            pos: i - this.spanArr[this.spanArr.length - 1].rowspan + 1,
                            rowspan: 0
                        });
                    } else {
                        this.spanArr.push({
                            pos: i,
                            rowspan: 1
                        });
                    }
                }
            }
        },
        // 合并单元格方法
        objectSpanMethod({ row, column, rowIndex, columnIndex }) {
            if (this.spanArr.length === 0) return;
            
            // 需要合并的列：第一、二、六、七、八、九列（索引为 0, 1, 5, 6, 7, 8）
            if (columnIndex === 0 || columnIndex === 1 || columnIndex === 5 || columnIndex === 6 || columnIndex === 7 || columnIndex === 8) {
                const { rowspan, pos } = this.spanArr[rowIndex];
                if (rowspan > 0 && pos === rowIndex) {
                    return {
                        rowspan: rowspan,
                        colspan: 1
                    };
                } else {
                    return {
                        rowspan: 0,
                        colspan: 0
                    };
                }
            }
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
