<template>
    <div class="app-container">
        <div class="mg-box">
            <div class="mg-tit-bar">
                <h1>{{ $route.meta.title }}</h1>
            </div>
            <div class="mg-con-box">
                <div class="mg-search-box">
                    <el-form ref="searchform" label-width="120px" size="large" :model="Searchform">
                        <el-row :gutter="24">
                            <el-col :span="8">
                                <el-form-item label="创建时间">
                                    <customDatetime :data="Searchform" beginKey="StartTime" endKey="EndTime" width="100%">
                                    </customDatetime>
                                </el-form-item>
                            </el-col>
                            <el-col :span="8">
                                <el-form-item label="发票单号">
                                    <el-input v-model="Searchform.InvoiceOrderNo" placeholder="请输入发票中心订单号" clearable>
                                    </el-input>
                                </el-form-item>
                            </el-col>
                            <el-col :span="8">
                                <el-form-item label="业务单号">
                                    <el-input v-model="Searchform.BusinessOrderNo" placeholder="请输入业务方业务单号" clearable>
                                    </el-input>
                                </el-form-item>
                            </el-col>
                        </el-row>

                        <el-row :gutter="24">
                            <el-col :span="8">
                                <el-form-item label="开票业务">
                                    <el-select v-model="Searchform.BusinessType" clearable :style="{ width: '100%' }"
                                        placeholder="请选择状态">
                                        <el-option v-for="(item, index) in businessTypeEnums" :label="item.dataName"
                                    :value="item.dataValue"></el-option>
                                    </el-select>
                                </el-form-item>
                            </el-col>
                            <el-col :span="8">
                                <el-form-item label="业务订单号">
                                    <el-input v-model="Searchform.OrderNo" placeholder="请输入业务方订单号" clearable>
                                    </el-input>
                                </el-form-item>
                            </el-col>
                            <el-col :span="8">
                                <el-form-item label="开票抬头">
                                    <el-input v-model="Searchform.Buyer" placeholder="请输入开票抬头" clearable>
                                    </el-input>
                                </el-form-item>
                            </el-col>
                        </el-row>

                        <el-row :gutter="24">
                            <el-col :span="8">
                                <el-form-item label="税号">
                                    <el-input v-model="Searchform.RatNo" placeholder="请输入开票税号" clearable>
                                    </el-input>
                                </el-form-item>
                            </el-col>
                            <el-col :span="8">
                                <el-form-item label="开票状态">
                                    <el-select v-model="Searchform.InvoiceStatus" clearable :style="{ width: '100%' }"
                                        placeholder="请选择开票状态">
                                        <el-option v-for="item in invoiceStatusEnums" :label="item.value"
                                            :value="item.key">{{ item.value }}</el-option>
                                    </el-select>
                                </el-form-item>
                            </el-col>
                        </el-row>

                        <el-form-item>
                            <el-button size="default" :icon="Search" round @click="searchHandle">搜索</el-button>
                        </el-form-item>
                    </el-form>
                </div>
                <div class="mg-operation-box">
                    <el-button plain :icon="Refresh"  v-if="checkPermission('InvoiceOrderRefresh')" @click="refreshInvoiceStatus()" type="primary">立即更新开票单状态
                    </el-button>
                    <el-button plain :icon="Download" @click="exportOrders()" type="primary">导出开票单</el-button>
                </div>
                <div class="mg-result-box">
                    <el-table :data="table.pageData" stripe v-loading="table.listLoading">
                        <el-table-column prop="id" label="序号" width="80"></el-table-column>
                        <el-table-column prop="invoiceOrderNo" label="发票中心订单号" width="220"></el-table-column>
                        <el-table-column prop="businessOrderNo" label="业务开票单号" width="240"></el-table-column>
                        <el-table-column label="开票状态" width="120">
                            <template #default="{ row }">
                                 <el-tag type="info" v-if="(row.invoiceStatus==2||row.invoiceStatus==0||row.invoiceStatus==1)">{{ row.invoiceStatusStr}}</el-tag>
                                 <el-tag type="success" v-else-if="(row.invoiceStatus==3)">{{ row.invoiceStatusStr}}</el-tag>
                                 <el-tag type="danger" v-else-if="(row.invoiceStatus==-3||row.invoiceStatus==-4)">{{ row.invoiceStatusStr}}</el-tag>
                                 <el-tag type="warning" v-else>{{ row.invoiceStatusStr}}</el-tag>
                            </template>
                        </el-table-column>
                        <el-table-column label="合并订单数" width="100">
                            <template #default="{ row }">
                                <el-popover placement="top-start" title="业务订单号" :width="260" trigger="hover">
                                    <span v-html="row.orderNos.join('<br/>')"></span>
                                    <template #reference>
                                        <el-link type="primary">{{ row.orderNum }}</el-link>
                                    </template>
                                </el-popover>
                            </template>
                        </el-table-column>
                        <el-table-column prop="platformName" label="开票平台" width="160"></el-table-column>
                        <el-table-column prop="businessTypeName" label="开票业务" width="120"></el-table-column>
                        <el-table-column prop="invoiceAmount" label="合计开票金额" width="120"></el-table-column>

                        <el-table-column label="开票项目" width="150">
                            <template #default="{ row }">
                                <el-link @click="showPrjList(row)" v-if="row.projectList.length == 1" type="primary">{{
                                    (row.projectList[0]).spmc
                                }}</el-link>
                                <span v-else>
                                    <el-link @click="showPrjList(row)" type="primary">详情</el-link>
                                </span>
                            </template>
                        </el-table-column>
                        <el-table-column prop="invoiceType" label="开票类型" width="100"></el-table-column>
                        <el-table-column prop="invoiceTitle" label="开票抬头" width="220"></el-table-column>
                        <el-table-column prop="taxPayerNo" label="税号" width="200"></el-table-column>
                        <el-table-column label="微信插票状态" width="120">
                            <template #default="{ row }">
                                <span v-if="row.wxCardStatus == -1">--</span>
                                <el-tag type="info" v-else-if="row.wxCardStatus == 0">{{ row.wxCardStatusStr}}</el-tag>
                                <el-tag type="info" v-else-if="row.wxCardStatus == 1">{{ row.wxCardStatusStr}}</el-tag>
                                <el-tag type="success" v-else-if="row.wxCardStatus == 2">{{ row.wxCardStatusStr}}</el-tag>
                                <el-tag type="danger" v-else-if="row.wxCardStatus == -2">{{ row.wxCardStatusStr}}</el-tag>
                            </template>
                        </el-table-column>
                        <el-table-column label="支付宝插票状态" width="130">
                            <template #default="{ row }"> 
                                <span
                                    v-if="row.aliCardStatus == -1">--</span>
                                <el-tag type="info" v-else-if="row.aliCardStatus == 0">{{ row.aliCardStatusStr}}</el-tag>
                                <el-tag type="info" v-else-if="row.aliCardStatus == 1">{{ row.aliCardStatusStr}}</el-tag>
                                <el-tag type="success" v-else-if="row.aliCardStatus == 2">{{ row.aliCardStatusStr}}</el-tag>
                                <el-tag type="danger" v-else-if="row.aliCardStatus == -2">{{ row.aliCardStatusStr}}</el-tag>
                               </template>
                        </el-table-column>
                        <el-table-column label="邮箱发送状态" width="120">
                            <template #default="{ row }">
                                <span v-if="row.emailStatus == -1">--</span>
                                <el-tag type="info" v-else-if="row.emailStatus == 0">{{ row.emailStatusStr}}</el-tag>
                                <el-tag type="info" v-else-if="row.emailStatus == 1">{{ row.emailStatusStr}}</el-tag>
                                <el-tag type="success" v-else-if="row.emailStatus == 2">{{ row.emailStatusStr}}</el-tag>
                                <el-tag type="warning" v-else-if="row.emailStatus == 3">{{ row.emailStatusStr}}</el-tag>
                                <el-tag type="danger" v-else-if="row.emailStatus == -2">{{ row.emailStatusStr}}</el-tag>    
                                </template>
                        </el-table-column>

                        <el-table-column prop="createTime" label="开票单创建时间" width="160"></el-table-column>
                        <el-table-column label="开票时间" width="160">
                            <template #default="{ row }">
                                <span v-if="row.invoiceStatus == 2 || row.invoiceStatus == 3 || row.invoiceStatus == -3">{{
                                    row.invoiceTime }}</span>
                                <span v-else>--</span></template>
                        </el-table-column>
                        <el-table-column label="操作" fixed="right" width="200">
                            <template #default="{ row }">
                                <el-link :icon="Download" type="primary" :href="row.invoiceUrl"
                                    v-if="row.invoiceStatus == 3 && row.invoiceUrl">下载发票</el-link>
                                <el-link :icon="Close" type="danger" @click="reject(row.id)"
                                    v-if="row.invoiceStatus == 2">手动驳回</el-link>
                                <el-link :icon="View" type="primary" @click="showLog(row)">日志记录</el-link>
                            </template>
                        </el-table-column>
                    </el-table>
                </div>
                <div class="mg-pagination-box">
                    <el-pagination v-show="table.total > 0" :total="table.total" v-model:page="table.pageIndex"
                        v-model:limit="table.pageSize" layout="total, prev, pager, next, jumper"
                        @current-change="paginationFunc" />
                </div>
            </div>
        </div>
        <el-dialog v-model="dialogData.dialog1Visible" width="60%" title="开票日志">
            <el-table :data="dialogData.items">
                <el-table-column property="logTime" label="时间" width="170" />
                <el-table-column property="logMsg" label="日志" width="240" />
                <el-table-column property="interfaceLog" label="第三方日志" />
                <el-table-column property="operator" label="操作者" width="180" />
            </el-table>
            <template #footer>
                <span class="dialog-footer">
                    <el-button @click="dialogData.dialog1Visible = false">关闭</el-button>
                </span>
            </template>
        </el-dialog>

        <el-dialog v-model="dialogData.dialog2Visible" width="32%" title="开票项目">
            <el-table :data="dialogData.items">
                <el-table-column property="spmc" label="项目名称" />
                <el-table-column property="sl" label="数量" width="120" />
                <el-table-column property="je" label="金额" width="120">
                    <template #default="{ row }">
                        {{ (row.je / 100).toFixed(2) }}
                    </template>
                </el-table-column>
                <el-table-column property="se" label="税额" width="120">
                    <template #default="{ row }">
                        {{ (row.se / 100).toFixed(2).replace(".00", "") }}
                    </template>
                </el-table-column>
            </el-table>
            <template #footer>
                <span class="dialog-footer">
                    <el-button @click="dialogData.dialog2Visible = false">关闭</el-button>
                </span>
            </template>
        </el-dialog>
    </div>
</template>
  
<script lang="ts">
import { defineComponent, onMounted, reactive, ref } from 'vue'
import { useStore } from 'vuex'
import { useRouter } from 'vue-router'
import { ElMessageBox, ElMessage } from 'element-plus'
import { Search, Plus, Download, View, Edit, Close, Refresh } from '@element-plus/icons-vue'
import { getInvoiceOrderPage, enumList, orderReject, orderLogs, refreshInvoices, exportInvoiceOrders } from '@/api/invoice'
import { getBasicDataConfigList } from '@/api/basicdata'
import customDatetime from '@/components/customDateTime/index.vue'
import checkPermission from '@/utils/permission'
import moment from 'moment';
import config from '@/utils/config';
export default defineComponent({
    setup(props, context) {
        const store = useStore()
        const router = useRouter()
        let mallId: number = store.getters.mallId

        let Searchform = reactive({
            activityName: null,
            StartTime: moment().subtract(30, 'days').format("YYYY-MM-DD HH:mm:ss"),
            EndTime: moment().add(1, 'days').format("YYYY-MM-DD 00:00:00"),
            BusinessType: null,
            InvoiceStatus: null,
            InvoiceOrderNo:null
        })

        let table = reactive({
            pageIndex: 1,
            pageSize: 10,
            total: 0,
            pageData: [] as any,
            listLoading: true,
        })

        let businessTypeEnums = ref([])
        let invoiceStatusEnums = ref([])

        let dialogData = ref({} as any)
        // { dialogIndex: 0, visible: false, items: [], row: {} }

        let initEnumData = async () => {
            var bte: any = await getBasicDataConfigList({ dataType: 1, MallID: mallId })
            businessTypeEnums.value = bte.d.data
            var ise: any = await enumList({ enumName: "InvoiceStatusEnum" })
            invoiceStatusEnums.value = ise?.d?.data
        }

        let paginationFunc = (cur: number) => {
            table.pageIndex = cur
            getList()
        }

        let getList = async () => {
            let { pageIndex, pageSize } = table
            let data: any = { ...Searchform, pageIndex, pageSize, MallID: mallId }
            table.listLoading = true
            let res: any = await getInvoiceOrderPage(data)
            table.listLoading = false
            let d = res?.d?.data
            table.pageData = d?.data
            table.total = d?.totalCount
        }

        let searchHandle = () => {
            getList()
        }

        let showLog = async (row) => {
            let res: any = await orderLogs({ ID: row.id, MallID: mallId })
            dialogData.value = { dialog1Visible: true, items: res.d.data }
        }

        let showPrjList = (row) => {
            dialogData.value = { dialog2Visible: true, items: row.projectList }
        }

        let refreshInvoiceStatus = async () => {
            let result: any = await refreshInvoices({ MallID: mallId })
            if (result.m == 1 && result.d.bizCode == 1) {
                ElMessage({
                    type: 'success',
                    message: '更新开票状态成功,请等待开票',
                    duration: 1500,
                    onClose: () => {
                        // 刷新本条数据
                        getList();
                    }
                })
            } else {
                ElMessage({
                    type: 'error',
                    message: result.d.msg,
                })
            }
        }

        let reject = (id) => {
            ElMessageBox.confirm(
                '确认驳回该笔开票申请吗?',
                '提示',
                {
                    confirmButtonText: '确认',
                    cancelButtonText: '取消',
                    type: 'warning',
                }
            )
                .then(async () => {
                    // 驳回
                    let result: any = await orderReject({ ID: id, MallID: mallId })
                    if (result.m == 1 && result.d.bizCode == 1) {
                        ElMessage({
                            type: 'success',
                            message: '驳回成功',
                            duration: 1500,
                            onClose: () => {
                                // 刷新本条数据
                                getList();
                            }
                        })
                    } else {
                        ElMessage({
                            type: 'error',
                            message: result.d.msg,
                        })
                    }
                })
                .catch(() => {
                })
        }

        let exportOrders = async () => {
            let result: any = await exportInvoiceOrders({ ...Searchform, pageIndex: 1, pageSize: 1, MallID: mallId })
            if (result.m == 1 && result.d.bizCode) {
                ElMessageBox.confirm(
                    '导出成功是否到下载中心下载?',
                    '提示',
                    {
                        confirmButtonText: '确定',
                        cancelButtonText: '取消',
                        type: 'warning',
                    })
                    .then(() => {
                        let gourl = config.baseUrl+'a/home/export/mlist?mallID='+mallId+"&groupID=6";
                       console.log(gourl)
                        window.open(gourl);
                    })
                    .catch(() => {})
            }
            else {
                ElMessage({
                    type: 'error',
                    message: result.d.msg,
                })
            }

        }

        onMounted(() => {
            if (router.currentRoute.value.query.invOrderNo) {
                Searchform.InvoiceOrderNo = router.currentRoute.value.query.invOrderNo
            }
            getList()
            initEnumData()
        })

        return {
            Search,
            Plus,
            Edit,
            Download,
            View,
            Searchform,
            table,
            Close,
            Refresh,
            searchHandle,
            paginationFunc,
            checkPermission,
            businessTypeEnums,
            invoiceStatusEnums,
            showLog,
            dialogData,
            showPrjList,
            refreshInvoiceStatus,
            reject,
            exportOrders
        }
    },
    components: {
        customDatetime,
    },
})
</script>
<style lang="scss" >
.m-2 {
    text-decoration: underline;
    cursor: pointer;
}

.el-link {
    margin-right: 8px;
}
</style>
  