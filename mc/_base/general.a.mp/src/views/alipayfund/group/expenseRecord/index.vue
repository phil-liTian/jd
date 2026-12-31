<template>
  <div style="padding: 10px">
    <el-container style="background: #fff; padding-top: 12px">
      <el-main>
        <el-form label-width="120" ref="formHeadersRef" :model="formHeaders">
          <el-row>
            <el-col :span="6">
              <el-form-item label="专用金账号:" prop="accountNo">
                <el-input v-model="formHeaders.accountNo" placeholder="请输入"></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="专用金模板名称:" prop="templateName">
                <el-input v-model="formHeaders.templateName" placeholder="请输入"></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="支付宝钱包ID" prop="walletTemplateId">
                <el-input class="wd-120" v-model="formHeaders.walletTemplateId" clearable placeholder="支付宝钱包ID" />
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="用户ID:" prop="userId">
                <el-input v-model="formHeaders.userId" placeholder="请输入"></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="用户手机号:" prop="mobile">
                <el-input v-model="formHeaders.mobile" placeholder="请输入"></el-input>
              </el-form-item>
            </el-col>

            <el-col :span="6">
              <el-form-item label="核销渠道:" prop="verifyChannel">
                <el-select v-model="formHeaders.verifyChannel" placeholder="请选择">
                  <el-option label="全部" :value="0"></el-option>
                  <el-option label="买单项目付" :value="1"></el-option>
                  <el-option label="支付宝NFC设备" :value="2"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="消费店铺:" prop="shopName">
                <el-input v-model="formHeaders.shopName" placeholder="请输入"></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="消费项目:" prop="mallName">
                <el-input v-model="formHeaders.mallName" placeholder="请输入"></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="6">
              <el-form-item label="消费时间:" prop="name">
                <el-date-picker v-model="dateRangeObj.expensedate" type="daterange" range-separator="至" start-placeholder="开始时间" end-placeholder="结束时间"></el-date-picker>
              </el-form-item>
            </el-col>
          </el-row>
          <el-form-item>
            <el-space :size="24">
              <el-button plain round @click="formBtnHanlder('search')" icon="Search" type="primary">搜索</el-button>
              <el-button plain round @click="formBtnHanlder('reset')" icon="RefreshLeft" type="primary">重置</el-button>
            </el-space>
          </el-form-item>
          <el-form-item label-width="0">
            <h1 style="margin-right: 12px">消费记录列表</h1>
            <el-button icon="Download"  @click="headerBtnHandler('refresh')" type="primary">刷新</el-button>
            <el-button icon="Refresh"  @click="headerBtnHandler('exoport')" type="primary">导出</el-button>
          </el-form-item>
          <el-form-item label-width="0">
            <el-table center :data="tableData.data" stripe highlight-current-row>
              <el-table-column width="250" label="专用金账号" show-overflow-tooltip property="accountNo" />
              <el-table-column width="130" label="专用金模版名称" property="templateName" />
              <el-table-column label="支付宝钱包ID" width="250" prop="walletTemplateId" />
              <el-table-column width="130" label="用户ID" property="userId">
                <template v-slot="scope">
                  <el-text type="primary" link @click="toUserDetail(scope.row)">{{ scope.row.userId }}</el-text>
                </template>
              </el-table-column>
              <el-table-column width="130" label="用户手机号" property="mobile" />
              <el-table-column width="170" label="消费时间" property="walletFeeChangeDate" />
              <el-table-column width="130" label="消费金额（元）" property="walletFee" />
              <el-table-column width="170" label="退款金额（元）" property="refundFee" />
              <el-table-column width="130" label="核销渠道" property="verifyChannelDes" />
              <el-table-column width="170" label="消费店铺" property="shopName" />
              <el-table-column width="170" label="消费项目" property="mallName" />
              <el-table-column label="操作" width="130" fixed="right">
                <template v-slot="scope">
                  <el-space wrap :size="8">
                    <el-button @click="logsHandler('logs', scope.row)" size="small" link type="primary">查看日志</el-button>
                  </el-space>
                </template>
              </el-table-column>
            </el-table>
          </el-form-item>
          <el-form-item label-width="0">
            <pagination v-model:page="tableData.pageIndex" v-model:limit="tableData.pageSize" :total="tableData.totalCount" @pagination="doPagination" />
          </el-form-item>
        </el-form>
      </el-main>
    </el-container>
    <el-dialog v-model="logobj.show" center title="日志详情">
      <el-text>{{ logobj.desc }}</el-text>
      <template #footer>
        <el-button @click="logobj.show = false">关闭</el-button>
      </template>
    </el-dialog>
  </div>
</template>
<script lang="ts" setup>
import dayjs from 'dayjs'
import { Search, RefreshLeft } from '@element-plus/icons-vue'
const route = useRoute()
const groupId = ref(route.query.mgroupID || 0)
const formHeadersRef = ref<FormInstance>()
const dateRangeObj = ref({
  expensedate: [],
})
watch(dateRangeObj.value, (newValue) => {
  if (newValue?.expensedate?.length > 0) {
    formHeaders.value.startTime = dayjs(newValue.expensedate[0]).format('YYYY-MM-DD 00:00:00')
    formHeaders.value.endTime = dayjs(newValue.expensedate[1]).format('YYYY-MM-DD 23:59:59')
  } else {
    formHeaders.value.startTime = ''
    formHeaders.value.endTime = ''
  }
})
const logobj = ref({
  show: false,
  desc: '',
})

//订单列表
let tableData = ref<any>({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  totalPage: 0,
  listLoading: true,
})
const formHeaders = ref({
  accountNo: '',
  mallId: route.query.mallID,
  groupId:groupId.value,
  walletTemplateId: '',
  endTime: '',
  mobile: '',
  shopName: '',
  mallName:'',
  startTime: '',
  templateName: '',
  userId: '',
  verifyChannel: '',
  pageIndex: 1,
  pageSize: 10,
})

const doPagination = (e: any) => {
  formHeaders.value.pageIndex = e.page
  formHeaders.value.pageSize = e.limit
  getList()
}
//获取列表数据
const getList = async () => {
  const res: any = await alipayGetUserConsumeRecordListV2API(formHeaders.value)
  if (res?.bizCode === 1 && res?.data?.data?.length) {
    const result = res.data?.data

    tableData.value = res.data
  }
}
const toUserDetail = (row: any) => {
  const url = `${config.user}userid=${row.userId}&mallid=${route.query.mallID}&groupID=5`
  window.open(url)
}
onMounted(() => {
  getList()
})

const logsHandler = useDebounce(async (type: any, data: any) => {
  logobj.value.show = true
  logobj.value.desc = data.desc
})
//重置，查询按钮
const formBtnHanlder = (type: string) => {
  if (type === 'search') {
    handleSearch()
  } else if (type === 'reset') {
    if (!formHeadersRef.value) return
    dateRangeObj.value.expensedate = []
    formHeaders.value.startTime = ''
    formHeaders.value.endTime = ''
    formHeadersRef.value.resetFields()
    handleSearch()
  }
}
const handleSearch = () => {
  formHeaders.value.pageIndex = 1
  tableData.value = {
    data: [],
    pageIndex: 1,
    pageSize: 10,
    totalCount: 0,
    totalPage: 0,
    listLoading: true,
  }
  getList()
}
//处理导出新增，刷新等功能
const headerBtnHandler = async (type: string) => {
  if (type === 'exoport') {
    const res: any = await alipaydownloadFundConsumeListAPI({
      ...formHeaders.value,
      pageIndex: tableData.value.pageIndex,
      pageSize: tableData.value.pageSize,
    })
    let tipsObj = { type: 'success', text: '' }
    if (res?.bizCode === 1) {
      tipsObj.text = '任务生成成功, 是否前往下载中心?'
    } else if (res?.bizCode === 2000) {
      tipsObj = { type: 'error', text: res?.msg || '任务生成成功, 是否前往下载中心?' }
    } else {
      ElMessage.error(res?.msg || '导出失败，请重试！')
      return
    }
    ElMessageBox({
      title: '提示',
      message: tipsObj.text,
      type: tipsObj.type === 'error' ? 'error' : 'success',
      showCancelButton: true,
      center: true,
    }).then(() => {
      // 跳转到下载中心
      var url = `${config.local}/a/home/export/list?mgroupID=${groupId.value}`
      window.open(url)
      console.log('跳转到下载中心')
    })
  } else if (type === 'refresh') {
    getList()
  }
}
</script>
<style lang="scss"></style>
