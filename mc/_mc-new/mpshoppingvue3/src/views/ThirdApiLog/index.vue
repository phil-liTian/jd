<template>
  <el-card >
    <h3>第三方接口调用日志</h3>
    <el-divider />
    <el-form ref="formRef" :model="formData" label-width="120px">
      <el-row :gutter="20">
        <el-col :span="8">
          <el-form-item label="请求时间">
            <el-date-picker
              v-model="formDate"
              type="datetimerange"
              range-separator="-"
              format="YYYY-MM-DD HH:mm:ss"
              value-format="YYYY-MM-DD HH:mm:ss"
              start-placeholder="开始日期"
              :clearable="false"
              end-placeholder="结束日期"
              style="width: 100%"
            />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="接口类型">
            <el-select v-model="formData.apiType" placeholder="请选择" style="width: 100%">
              <el-option v-for="item in apiTypeList" :key="item.value" :label="item.label" :value="item.value" />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="接口名">
            <el-select v-model="formData.method" clearable filterable placeholder="请选择" style="width: 100%">
              <el-option
                v-for="item in apiMethodList[formData.apiType]"
                :key="item.value"
                :label="item.label"
                :value="item.value"
              />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="TraceID">
            <el-input v-model.trim="formData.traceID" placeholder="与tracing调用链中TraceID一致" clearable style="width: 100%" />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="响应时间">
            <el-col :span="10" style="padding-left: 0">
              <el-input v-model.trim="formData.sTime" placeholder="毫秒" clearable />
            </el-col>
            <el-col class="line" :span="4" style="text-align: center">-</el-col>
            <el-col :span="10" style="padding-right: 0">
              <el-input v-model.trim="formData.eTime" placeholder="毫秒" clearable />
            </el-col>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="查询标识">
            <el-input v-model.trim="formData.searchID" placeholder="请输入查询标识" clearable style="width: 100%" />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="状态码">
            <el-input v-model.trim="formData.code" placeholder="请输入状态码" clearable style="width: 100%" />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="商场ID">
            <el-input v-model.trim="formData.mallId" placeholder="请输入商场ID" clearable style="width: 100%" />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="异常日志">
            <el-checkbox v-model="formData.isError" />
          </el-form-item>
        </el-col>
      </el-row>
      <el-form-item>
        <el-button round plain type="primary" icon="Search" @click="handleSearch">查询</el-button>
        <el-button round plain icon="RefreshLeft" type="primary" @click="handleReset">重置</el-button>
      </el-form-item>
    </el-form>

    <el-divider></el-divider>

    <el-table :data="tableData.data" border style="width: 100%" v-loading="tableData.isLoad">
      <el-table-column type="expand">
        <template #default="scope">
          <el-form label-position="left" inline class="demo-table-expand" style="padding: 20px">
            <el-row :gutter="20">
              <el-col :span="8">
                <el-form-item label="TraceID:">
                  <span>
                    <a :href="'https://tracing.mallcoo.cn/?traceId=' + scope.row.TraceID" target="_blank">
                      {{ scope.row.TraceID }}
                    </a>
                  </span>
                  <el-button title="Copy" size="small" :icon="DocumentCopy" circle @click="handleCopy(scope.row.TraceID)" />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="查询标识:">
                  <el-tooltip effect="dark" :content="scope.row.SearchID" placement="top">
                    <div style="max-width: 200px; overflow: hidden; white-space: nowrap; text-overflow: ellipsis; float: left">
                      {{ scope.row.SearchID }}
                    </div>
                  </el-tooltip>
                  <el-button title="Copy" size="small" :icon="DocumentCopy" circle @click="handleCopy(scope.row.SearchID)" />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="访问url:">
                  <el-tooltip effect="dark" :content="scope.row.Url" placement="top">
                    <div style="max-width: 200px; overflow: hidden; white-space: nowrap; text-overflow: ellipsis; float: left">
                      {{ scope.row.Url }}
                    </div>
                  </el-tooltip>
                  <el-button
                    title="Copy"
                    size="small"
                    :icon="DocumentCopy"
                    circle
                    @click="handleCopy(scope.row.Url)"
                    style="float: left; line-height: 28px"
                  />
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="20">
              <el-col :span="12">
                <el-form-item label="请求入参:">
                  <el-button title="Copy" size="small" :icon="DocumentCopy" circle @click="handleCopy(scope.row.Request)" />
                  <pre style="max-height: 300px; overflow-y: auto">{{ formatJson(scope.row.Request) }}</pre>
                </el-form-item>
              </el-col>
              <el-col :span="12">
                <el-form-item label="请求出参:">
                  <el-button title="Copy" size="small" :icon="DocumentCopy" circle @click="handleCopy(scope.row.Response)" />
                  <pre style="max-height: 300px; overflow-y: auto">{{ formatJson(scope.row.Response) }}</pre>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </template>
      </el-table-column>
      <el-table-column prop="CreateTime" label="请求时间" width="180">
        <template #default="scope">
          {{ formatTime(scope.row.CreateTime) }}
        </template>
      </el-table-column>
      <el-table-column prop="MallID" label="商场Id" width="100" />
      <el-table-column prop="Method" label="接口名" width="150" show-overflow-tooltip />
      <el-table-column prop="Time" label="耗时(毫秒)" width="100">
        <template #default="scope">
          <span v-if="scope.row.Time <= 1000" style="color: #67c23a">{{ scope.row.Time }}</span>
          <span v-else-if="scope.row.Time > 1000 && scope.row.Time <= 2000" style="color: #e6a23c">{{ scope.row.Time }}</span>
          <span v-else-if="scope.row.Time > 2000" style="color: #f56c6c">{{ scope.row.Time }}</span>
        </template>
      </el-table-column>
      <el-table-column prop="IsError" label="请求状态" width="80">
        <template #default="scope">
          <el-tag type="success" effect="dark" v-if="!scope.row.IsError">成功</el-tag>
          <el-tag type="danger" effect="dark" v-else>失败</el-tag>
        </template>
      </el-table-column>
      <el-table-column prop="Code" label="状态码" width="80" />
      <el-table-column prop="SearchID" label="查询标识" width="180" show-overflow-tooltip />
      <el-table-column prop="Url" label="访问url" min-width="180" show-overflow-tooltip />
      <el-table-column prop="Desc" label="描述" width="180" show-overflow-tooltip />
    </el-table>

    <el-row style="text-align: right; margin-top: 20px; margin-bottom: 50px">
      <pagination
        v-model:page="tableData.pageIndex"
        v-model:limit="tableData.pageSize"
        :total="tableData.totalCount"
        @pagination="doPagination"
      />
    </el-row>
  </el-card>
</template>

<script lang="ts" setup>
import { ref, reactive, onMounted } from 'vue'
import { Search, RefreshLeft, DocumentCopy } from '@element-plus/icons-vue'
import { getThirdApiLogListAPI } from './api'
import type { ThirdApiLogSearch, ApiTypeOption, ApiMethodOption, TableData } from './etypes'
import dayjs from 'dayjs'
import clipboard3 from 'vue-clipboard3'

const { toClipboard } = clipboard3()

const formRef = ref()
const formDate = ref<[string, string]>(['', ''])

const apiTypeList = ref<ApiTypeOption[]>([
  { label: 'JDVOP', value: '400' },
  { label: '抖音小程序', value: '1600' },
  { label: '橙券', value: '3500' },
  { label: '京东菁选', value: '3600' },
  { label: '猫酷OP', value: '1400' },
  { label: '微信小程序服务', value: '2000' },
  { label: '京东国际（海库）', value: '500' },
  { label: 'AIGC', value: '1030' },
  { label: '通联支付', value: '1300' },
  { label: '福禄', value: '3100' },
  { label: '西瓜券', value: '3000' },
  { label: '京东POP店', value: '1200' },
  { label: '享库存', value: '50' },
  { label: '猫库勋章', value: '60' },
  { label: 'JCQ消息', value: '70' },
  { label: '京东开普勒', value: '80' },
  { label: '顺丰接口', value: '200' },
  { label: '京东融合收银台', value: '1100' },
  { label: '通联储值卡', value: '1300' },
  { label: '抖店', value: '1500' },
])

const apiMethodList = ref<Record<string, ApiMethodOption[]>>({
  '50': [
    { label: '获取订单券码', value: '获取订单券码' },
    { label: '获取商品详情', value: '获取商品详情' },
    { label: '获取商品列表', value: '获取商品列表' },
    { label: '券码退款申请', value: '券码退款申请' },
    { label: '创建订单', value: '创建订单' },
    { label: '订单支付', value: '订单支付' },
  ],
  '60': [
    { label: '获取商场勋章', value: '获取商场勋章' },
    { label: '获取用户勋章列表', value: '获取用户勋章列表' },
  ],
  '70': [
    { label: '云交易订单创建成功', value: '云交易订单创建成功' },
    { label: '云交易订单支付成功', value: '云交易订单支付成功' },
    { label: '云交易退款成功', value: '云交易退款成功' },
    { label: '云交易订单出库', value: '云交易订单出库' },
    { label: '云交易订单取消成功', value: '云交易订单取消成功' },
    { label: '售后服务单创建成功', value: '售后服务单创建成功' },
    { label: '售后服务单全流程', value: '售后服务单全流程' },
    { label: '云交易商品信息变更', value: '云交易商品信息变更' },
    { label: '云交易商品价格变更', value: '云交易商品价格变更' },
  ],
  '80': [
    { label: '刷新Token', value: '刷新Token' },
    { label: '批量获取sku价格', value: '批量获取sku价格' },
    { label: '获取商品详情信息', value: '获取商品详情信息' },
    { label: '获取渠道商品列表', value: '获取渠道商品列表' },
    { label: '获取兄弟sku列表', value: '获取兄弟sku列表' },
    { label: '获取库存状态', value: '获取库存状态' },
    { label: '订单创建API', value: '订单创建API' },
    { label: '获取配送方式API', value: '获取配送方式API' },
    { label: '获取运费API', value: '获取运费API' },
    { label: '获取订单物流轨迹API', value: '获取订单物流轨迹API' },
    { label: '获取售后申请原因列表API', value: '获取售后申请原因列表API' },
    { label: '售后服务单申请API', value: '售后服务单申请API' },
    { label: '售后服务单取消API', value: '售后服务单取消API' },
    { label: '获取售后服务单回寄地址API', value: '获取售后服务单回寄地址API' },
    { label: '订单取消API', value: '订单取消API' },
  ],
  '200': [
    { label: '下单', value: '下单' },
    { label: '订单结果查询', value: '订单结果查询' },
    { label: '云打印面单', value: '云打印面单' },
    { label: '订单更新', value: '订单更新' },
  ],
  '400': [
    { label: '获取Token', value: 'access_token' },
    { label: '刷新Token', value: 'refresh_token' },
    { label: '地址详情转换为京东地址', value: 'jingdong.vop.address.convertFourAreaByDetailStr' },
    { label: '搜索商品', value: 'jingdong.vop.goods.searchSku' },
    { label: '商品可采校验', value: 'jingdong.vop.goods.getSkusAllSaleState' },
    { label: '验证商品可售性', value: 'jingdong.vop.goods.checkSkuSaleList' },
    { label: '批量获取商品库存', value: 'jingdong.vop.goods.getNewStockById' },
    { label: '查询同类商品', value: 'jingdong.vop.goods.getSimilarSkuList' },
    { label: '查询商品图片', value: 'jingdong.vop.goods.getSkuImageList' },
    { label: '获取商品详情', value: 'jingdong.vop.goods.getSkuDetailInfo' },
    { label: '批量查询商品售卖价', value: 'jingdong.vop.goods.getSellPrice' },
    { label: '查询商品上下架状态', value: 'jingdong.vop.goods.getSkuStateList' },
    { label: '查询商品运费', value: 'jingdong.vop.order.querySkuFreight' },
    { label: '查询消息', value: 'jingdong.vop.message.queryTransByVopNormal' },
    { label: '删除消息', value: 'jingdong.vop.message.deleteClientMsgByIdList' },
    { label: '提交订单', value: 'jingdong.vop.order.submitOrder' },
    { label: '查询订单详情', value: 'jingdong.vop.order.queryOrderDetail' },
    { label: '查询配送信息', value: 'jingdong.vop.order.queryDeliveryInfo' },
    { label: '订单确认收货', value: 'jingdong.vop.order.confirmReceiveByOrder' },
    { label: '批量查询订单下商品售后权益', value: 'jingdong.vop.afs.getGoodsAttributes' },
    { label: '申请售后', value: 'jingdong.vop.afs.createAfsApply' },
    { label: '取消售后单', value: 'jingdong.vop.afs.cancelAfsApply' },
    { label: '填写运单信息', value: 'jingdong.vop.afs.updateSendInfo' },
    { label: '获取组件信息', value: 'jingdong.vop.afs.getComponentUrl' },
  ],
  '500': [
    { label: '取消发货单', value: '取消发货单' },
    { label: '发货单清关状态（回调）', value: '发货单清关状态（回调）' },
    { label: '发货单确定（回调）', value: '发货单确定（回调）' },
    { label: '确认发货单', value: '确认发货单' },
    { label: '创建发货单', value: '创建发货单' },
    { label: '查询发货单', value: '查询发货单' },
  ],
  '1030': [{ label: '智能会话', value: '智能会话' }],
  '1100': [{ label: '京东融合收银台', value: '京东融合收银台' }],
  '1200': [
    { label: '获取商品详情', value: '获取商品详情' },
    { label: '获取SKU价格', value: '获取SKU价格' },
    { label: '获取SKU库存状态', value: '获取SKU库存状态' },
    { label: '商品变更通知', value: '商品变更通知' },
    { label: '商品价格变更通知', value: '商品价格变更通知' },
  ],
  '1300': [
    { label: '会员查询', value: 'allinpay.shopoint.memberService.memberQuery' },
    { label: '会员注册', value: 'allinpay.shopoint.memberService.memberRecharge' },
    { label: '发券', value: 'allinpay.shopoint.couponService.couponSend' },
  ],
  '1500': [
    { label: '生成Token', value: '生成Token' },
    { label: '刷新Token', value: '刷新Token' },
    { label: '获取指定订单详情', value: '获取指定订单详情' },
    { label: '批量解密', value: '批量解密' },
    { label: '订单发货', value: '订单发货' },
    { label: '获取指定售后单详情', value: '获取指定售后单详情' },
    { label: '消息通知', value: '消息通知' },
  ],
  '3000': [
    { label: '团券', value: '团券' },
    { label: '退券', value: '退券' },
    { label: '发券通知', value: '发券通知' },
  ],
  '1400': [
    { label: '获取微信小程序token', value: '获取微信小程序token' },
    { label: '获取商场微信小程序APPID', value: '获取商场微信小程序APPID' },
  ],
  '2000': [
    { label: '绑定/解绑物流账号', value: '绑定/解绑物流账号' },
    { label: '获取所有绑定的物流账号', value: '获取所有绑定的物流账号' },
    { label: '生成运单', value: '生成运单' },
    { label: '获取支持的快递公司列表', value: '获取支持的快递公司列表' },
    { label: '取消运单', value: '取消运单' },
    { label: '查询运单轨迹', value: '查询运单轨迹' },
    { label: '配置面单打印员', value: '配置面单打印员' },
    { label: '获取运力id列表', value: '获取运力id列表' },
    { label: '发货信息录入', value: '发货信息录入' },
  ],
  '3100': [
    { label: '卡密商品下单', value: '卡密商品下单' },
    { label: '直充商品下单', value: '直充商品下单' },
    { label: '获取商品详情', value: '获取商品详情' },
    { label: '获取商品列表', value: '获取商品列表' },
    { label: '订单查询', value: '订单查询' },
    { label: '商品库存校验', value: '商品库存校验' },
    { label: '获取商品充值模板', value: '获取商品充值模板' },
  ],
  '1600': [
    { label: '获取应用授权调用凭证', value: '获取应用授权调用凭证' },
    { label: '获取会话密钥', value: '获取会话密钥' },
    { label: '免审修改商品接口', value: '免审修改商品接口' },
    { label: '创建/更新商品接口', value: '创建/更新商品接口' },
    { label: '上下架商品', value: '上下架商品' },
    { label: '查询订单信息', value: '查询订单信息' },
    { label: '查询退单信息', value: '查询退单信息' },
    { label: '同步退款审核结果', value: '同步退款审核结果' },
    { label: '同步库存', value: '同步库存' },
    { label: '推送核销状态', value: '推送核销状态' },
    { label: '撤销核销', value: '撤销核销' },
    { label: '验券准备', value: '验券准备' },
    { label: '验券', value: '验券' },
    { label: '发起退款', value: '发起退款' },
    { label: '查询券状态信息', value: '查询券状态信息' },
  ],
  '3500': [
    { label: '直充下单', value: '直充下单' },
    { label: '查询余额', value: '查询余额' },
    { label: '订单查询', value: '订单查询' },
    { label: '话费下单', value: '话费下单' },
  ],
  '3600': [
    { label: '权益包订单查询接口', value: '权益包订单查询接口' },
    { label: 'PLUS权益对外校验', value: 'PLUS权益对外校验' },
    { label: '权益包下单接口', value: '权益包下单接口' },
    { label: '权益对外退单接口', value: '权益对外退单接口' },
  ],
})

const formData = ref<ThirdApiLogSearch>({
  apiType: '400',
  searchID: '',
  method: '',
  traceID: '',
  code: '',
  isError: '',
  sTime: '',
  eTime: '',
  sDate: '',
  eDate: '',
  pageIndex: 1,
  pageSize: 10,
})

let tableData = ref<TableData>({
  data: [],
  total: 0,
  isLoad: false,
})

// 格式化时间
const formatTime = (time: string) => {
  return dayjs(time).format('YYYY-MM-DD HH:mm:ss')
}

// 格式化JSON
const formatJson = (jsonString: string) => {
  try {
    const obj = JSON.parse(jsonString)
    return JSON.stringify(obj, null, 2)
  } catch (e) {
    return jsonString
  }
}

// 复制功能
const handleCopy = async (text: string) => {
  try {
    await toClipboard(text)
    ElMessage.success('复制成功')
  } catch (error) {
    ElMessage.error('复制失败')
  }
}

// 获取列表数据
const getList = async (pageIndex: number = 1) => {
  formData.value.pageIndex = pageIndex
  formData.value.sDate = formDate.value[0]
  formData.value.eDate = formDate.value[1]
  tableData.value.isLoad = true

  try {
    const result = await getThirdApiLogListAPI(formData.value)
    tableData.value.data = result.Data || []
    tableData.value.total = result.Count || 0
  } catch (error) {
    console.error('获取列表数据失败:', error)
    ElMessage.error('获取列表数据失败')
    tableData.value.data = []
    tableData.value.total = 0
  } finally {
    tableData.value.isLoad = false
  }
}

// 查询
const handleSearch = () => {
  getList(1)
}

// 重置
const handleReset = () => {
  formData.value.searchID = ''
  formData.value.method = ''
  formData.value.traceID = ''
  formData.value.code = ''
  formData.value.isError = ''
  formData.value.sTime = ''
  formData.value.eTime = ''
  formData.value.mallId = ''
  formData.value.apiType = '400'
  formData.value.method = ''
  handleSearch()
}

// 分页
const doPagination = (e: any) => {
  formData.value.pageIndex = e.page
  formData.value.pageSize = e.limit
  getList(e.page)
}

// 初始化时间范围
const initDateRange = () => {
  const now = new Date()
  const threeDaysAgo = new Date(now.getTime() - 3 * 24 * 60 * 60 * 1000)
  formDate.value = [
    dayjs(threeDaysAgo).format('YYYY-MM-DD 00:00:00'),
    dayjs(now).format('YYYY-MM-DD 23:59:59'),
  ]
}

// 页面加载时初始化
onMounted(() => {
  initDateRange()
  getList(1)
})
</script>

<style scoped lang="scss">
.table-container {
  min-height: 200px;
}

.demo-table-expand {
  background-color: #f5f7fa;
}

:deep(.el-form-item__label) {
  font-weight: bold;
}

pre {
  background-color: #f5f7fa;
  padding: 10px;
  border-radius: 4px;
  overflow-x: auto;
  max-width: 100%;
}
</style>