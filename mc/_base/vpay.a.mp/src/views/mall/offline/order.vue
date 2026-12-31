<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>支付即积分平台通知记录</h1>
      </div>

      <div class="mg-search-box">
        <el-form ref="rform" label-width="170px" size="large" :model="form" :rules="rules" :status-icon="false">
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="交易单号（平台）">
                <el-input v-model.trim="form.tradeNo" clearable placeholder="请输入"> </el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="用户ID（平台）">
                <el-input v-model.trim="form.channelUserId" placeholder="请输入" clearable> </el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="用户ID（项目）" prop="userId">
                <el-input v-model.number="form.userId" placeholder="请输入" clearable> </el-input>
              </el-form-item>
            </el-col>
          </el-row>

          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="所属平台">
                <el-select v-model="form.platformType" style="width: 100%" clearable placeholder="请选择">
                  <el-option :value="1" label="支付宝"></el-option>
                  <el-option :value="2" label="微信"></el-option>
                  <!-- <el-option :value="3" label="云闪付"></el-option> -->
                  <el-option :value="4" label="美团"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="平台产品">
                <el-select v-model="form.productType" style="width: 100%" clearable placeholder="请选择">
                  <el-option :value="1" label="支付宝（口碑）"></el-option>
                  <el-option :value="2" label="支付宝（直联）"></el-option>
                  <el-option :value="3" label="支付宝（间联）"></el-option>
                  <el-option :value="4" label="微信商圈"></el-option>
                  <!-- <el-option :value="5" label="云闪付商圈"></el-option> -->
                  <el-option :value="6" label="美团"></el-option>
                  <el-option :value="7" label="点评"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="平台项目ID">
                <el-input v-model.trim="form.channelMallId" placeholder="请输入" clearable> </el-input>
              </el-form-item>
            </el-col>
          </el-row>

          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="消费商户ID（平台）">
                <el-input v-model.trim="form.channelShopId" clearable placeholder="请输入"> </el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="消费商户ID（项目）" prop="shopId">
                <el-input v-model.number="form.shopId" clearable placeholder="请输入"> </el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="消费商户名称（项目）">
                <el-input v-model.trim="form.shopName" clearable placeholder="请输入"> </el-input>
              </el-form-item>
            </el-col>
          </el-row>

          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="交易时间">
                <el-date-picker
                  v-model="form.time"
                  type="datetimerange"
                  @change="timeHandle"
                  range-separator="至"
                  start-placeholder="开始日期"
                  end-placeholder="结束日期"
                  value-format="YYYY-MM-DD HH:mm:ss"
                  style="width: 100%"
                  :clearable="false"
                >
                </el-date-picker>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="消费记录结果">
                <el-select v-model="form.status" style="width: 100%" clearable placeholder="请选择">
                  <el-option :value="1" label="待同步"></el-option>
                  <el-option :value="2" label="同步成功"></el-option>
                  <el-option :value="3" label="同步失败"></el-option>
                </el-select>
              </el-form-item>
            </el-col>

            <el-col :span="8">
              <el-form-item label="是否为手动补录">
                <el-select v-model="form.commitType" style="width: 100%" clearable placeholder="请选择">
                  <el-option :value="2" label="是"></el-option>
                  <el-option value="" label="全部"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="收到时间">
                <el-date-picker
                  v-model="form.createTime"
                  type="datetimerange"
                  @change="createTimeHandle"
                  range-separator="至"
                  start-placeholder="开始日期"
                  end-placeholder="结束日期"
                  value-format="YYYY-MM-DD HH:mm:ss"
                  style="width: 100%"
                >
                </el-date-picker>
              </el-form-item>
            </el-col>
          </el-row>

          <el-form-item>
            <el-button size="default" :icon="Search" @click="searchHandle" round class="search-btn wd-80" :loading="searchLoading" :disabled="searchLoading">搜索</el-button>
          </el-form-item>
        </el-form>
      </div>

      <div class="mg-operation-box">
        <p class="tab-tip">
          此处为开通的支付即积分的平台（微信支付宝等）推送来的用户消费记录，即使此处显示收录成功，用户也可能因为消费积分的规则而导致未能积分成功的情况，此处数据仅代表是否成功解析到第三方数据并成功匹配到项目、用户、商户
        </p>
        <!-- <div class="operation-btns" v-if="checkPermission('PlatformConsumeInfoList')">
          <el-button type="primary" :icon="Download" @click="exportHandle" :loading="exportLoading">导出</el-button>
        </div> -->
      </div>
      <div class="mg-result-box">
        <el-table :data="table.pageData" ref="multipleTable" stripe v-loading="table.listLoading">
          <el-table-column prop="PlatformDesc" label="所属平台" width="120"> </el-table-column>
          <el-table-column prop="ProductDesc" label="平台产品" width="150"> </el-table-column>
          <el-table-column prop="ChannelMallId" label="平台项目ID" width="180"> </el-table-column>
          <el-table-column prop="ChannelUserId" label="用户ID(平台)" width="280"></el-table-column>
          <el-table-column prop="UserId" label="用户ID（项目）" width="180">
            <template #default="scope">
              <el-link
                type="primary"
                :href="`${VUSERLOCAL}/Member/UserList?mallID=${mallId}&groupID=5&uid=${scope.row.UserId}`"                target="_blank"
                v-if="scope.row.UserId"
              >
                {{ scope.row.UserId }}
              </el-link>
              <span v-else> {{ scope.row.UserId }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="ChannelShopId" label="消费商户ID（平台）" width="220"></el-table-column>
          <el-table-column prop="ShopId" label="消费商户ID（项目）" width="180">
            <template #default="scope">
              <el-link type="primary" :href="`${VLOCAL}Shop/List?mallID=${mallId}&groupID=4&sid=${scope.row.ShopId}`" target="_blank" v-if="scope.row.ShopId">
                {{ scope.row.ShopId }}
              </el-link>
              <span v-else> {{ scope.row.ShopId }}</span>
            </template>
          </el-table-column>
          <el-table-column prop="ShopName" label="消费商户名称（项目）" width="180"></el-table-column>
          <el-table-column prop="TradeNo" label="交易单号（平台）" width="270">
            <template #default="scope">
              {{ scope.row.ConsumeItemId === '--'?scope.row.TradeNo:`${scope.row.ConsumeItemId}_${scope.row.TradeNo}` }}
            </template>
          </el-table-column>
          <el-table-column prop="Amount" label="消费金额（元）" width="180"></el-table-column>
          <el-table-column prop="RefundTotalAmount" label="退款金额合计（元）" width="180">
            <template #default="scope">
              <span v-if="scope.row.RefundCount > 0"> -{{ scope.row.RefundTotalAmount }} </span>
              <span v-else>0</span>
            </template>
          </el-table-column>
          <el-table-column prop="RefundCount" label="退款笔数（笔）" width="160">
            <template #default="scope">
              <span v-if="scope.row.RefundCount > 0" class="mg-r-10">
                <el-button type="text" size="small" @click="viewHandle(scope.row)">{{ scope.row.RefundCount }}</el-button>
              </span>
              <span v-else>0</span>
            </template>
          </el-table-column>
          <el-table-column prop="CommitTypeDesc" label="是否为手动补录" width="180"></el-table-column>
          <el-table-column prop="TradeTime" label="交易时间" width="200"></el-table-column>
          <el-table-column prop="CreateTime" label="收到时间" width="200"></el-table-column>
          <el-table-column prop="StatusDesc" label="消费记录结果" width="220"></el-table-column>
          <el-table-column prop="FailReason" label="失败原因" width="270"></el-table-column>
        </el-table>
      </div>
      <div class="mg-pagination-box">
        <el-pagination
          v-show="table.total > 0"
          :total="table.total"
          v-model:page="table.pageIndex"
          v-model:limit="table.pageSize"
          layout="total, prev, pager, next, jumper"
          @current-change="paginationFunc"
        />
      </div>
    </div>
  </div>
  <el-dialog title="积分交易退款详情" v-model="isShowDialog" width="60%" :before-close="closeHandle" custom-class="mp-pay-dialog">
    <el-table :data="detail.pageData" ref="multipleTable" stripe>
      <el-table-column prop="RefundTradeNo" label="退款单号（平台）" width="290"> </el-table-column>
      <el-table-column prop="RefundAmount" label="退款金额（元）" width="150">
        <template #default="scope"> -{{ scope.row.RefundAmount }} </template>
      </el-table-column>
      <el-table-column prop="RefundTime" label="退款时间" width="180"> </el-table-column>
      <el-table-column prop="StatusDesc" label="结果"></el-table-column>
      <el-table-column prop="FailReason" label="失败原因" width="270"></el-table-column>
    </el-table>
    <template #footer>
      <span class="dialog-footer">
        <el-button type="primary" @click="isShowDialog = false">确 定</el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script lang="ts" >
import { defineComponent, onMounted, reactive, ref } from 'vue'
import { useStore } from 'vuex'
import { Search, Download } from '@element-plus/icons-vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { getConsumeOrderList } from '@/api/pay'
import { getConsumeRefundOrderList } from '@/api/pay'
import { exportOrderList } from '@/api/pay'
import { parseTime } from '@/utils/index'
import config from '@/utils/config'
//
import checkPermission from '@/utils/permission'
export default defineComponent({
  setup() {
    const store = useStore()

    let routes = store.getters.routes
    let routes_map = store.getters.routes_map
    let menus = store.getters.menus

    let mallId = store.getters.mallId
    let VUSERLOCAL = config.userUrl
    let VLOCAL = config.local

    let rform = ref(null)

    let form = reactive({
      platformType: '',
      productType: '',
      tradeStartTime: '',
      tradeEndTime: '',
      createStartTime: '',
      createEndTime: '',
      status: '',
      channelMallId: '',
      channelUserId: '',
      userId: '',
      channelShopId: '',
      shopId: '',
      shopName: '',
      tradeNo: '',
      payChannel: '',
      commitType: '',
      time: ['', ''],
      createTime: ['', ''],
    })

    let rules = reactive({
      userId: [{ type: 'number', message: '只能输入数字', trigger: 'blur' }],
      shopId: [{ type: 'number', message: '只能输入数字', trigger: 'blur' }],
    })

    let table = reactive({
      pageIndex: 1,
      pageSize: 10,
      total: 0,
      pageData: [],
      listLoading: true,
    })

    // 搜索loading状态
    let searchLoading = ref(false)
    
    // 导出loading状态
    let exportLoading = ref(false)

    let detail = reactive({
      pageData: [],
      total: 0,
    })

    let isShowDialog = ref(false)

    let exportHandle = async () => {
      exportLoading.value = true
      try {
        let { time, createTime, ...data } = form
        let res: any = await exportOrderList({
          mallId: mallId,
          ...data,
          tradeStartTime: form.tradeStartTime,
          tradeEndTime: form.tradeEndTime,
          createStartTime: form.createStartTime,
          createEndTime: form.createEndTime,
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
          let url = `${config.local}/Export/ExportExcelList?mallID=${mallId}&groupID=6`
          window.open(url)
        })
      } finally {
        exportLoading.value = false
      }
    }

    let viewHandle = async (row: any) => {
      isShowDialog.value = true
      let { TradeNo } = row
      let res: any = await getConsumeRefundOrderList({ tradeNo: TradeNo, mallId: mallId })
      if (res.m == 1) {
        detail.pageData = res?.d?.RefundOrderList
      }
    }

    let getList = async () => {
      if (form.tradeStartTime == '' || form.tradeEndTime == '') {
        timeInitialization()
      }

      if (!mallId) {
        return
      }
      ;(rform as any).value.validate(async (valid: boolean) => {
        if (!valid) {
          return
        }

        let { time, ...data } = form
        let { pageIndex, pageSize } = table
        table.listLoading = true
        searchLoading.value = true
        try {
          let res: any = await getConsumeOrderList({ ...data, pageIndex, pageSize, mallId: mallId })
          if (res.m == 1) {
            table.pageData = res?.d?.OrderList
            table.total = res?.d?.TotalCount
          }
        } finally {
          table.listLoading = false
          searchLoading.value = false
        }
      })
    }

    let paginationFunc = (cur: number) => {
      table.pageIndex = cur
      getList()
    }

    let searchHandle = () => {
      table.pageIndex = 1
      getList()
    }

    let timeHandle = (val: any) => {
      if (val) {
        let [tradeStartTime, tradeEndTime] = form.time
        form.tradeStartTime = tradeStartTime
        form.tradeEndTime = tradeEndTime
      } else {
        timeInitialization()
      }
    }

    let createTimeHandle = (val: any) => {
      if (val) {
        let [createStartTime, createEndTime] = form.createTime
        form.createStartTime = createStartTime
        form.createEndTime = createEndTime
      } else {
        form.createStartTime = ''
        form.createEndTime = ''
      }
    }

    let timeInitialization = () => {
      let startDate = new Date()
      let today = new Date()
      startDate.setTime(today.getTime() - 3600 * 1000 * 24 * 2)
      today.setTime(today.getTime() + 3600 * 1000 * 24 * 1)
      let [tradeStartTime, tradeEndTime] = ['', '']

      tradeStartTime = parseTime(startDate.getTime())
      tradeEndTime = parseTime(today.getTime())
      form.time = [tradeStartTime, tradeEndTime]
      form.tradeStartTime = tradeStartTime
      form.tradeEndTime = tradeEndTime
    }

    onMounted(() => {
      getList()
      timeInitialization()
    })

    return {
      Search,
      Download,
      rform,
      form,
      rules,
      mallId,
      searchHandle,
      exportHandle,
      timeHandle,
      createTimeHandle,
      routes,
      routes_map,
      menus,
      table,
      detail,
      isShowDialog,
      viewHandle,
      paginationFunc,
      searchLoading,
      exportLoading,
      VUSERLOCAL,
      VLOCAL,
      checkPermission,
    }
  },
})
</script>
<style lang="scss" scoped>
.tab-tip {
  color: #909294;
  line-height: normal;
}

.operation-btns {
  margin-top: 10px;
  display: flex;
  align-items: center;
}
</style>
