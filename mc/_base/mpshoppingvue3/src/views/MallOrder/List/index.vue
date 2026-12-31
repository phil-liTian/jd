<template>
  <el-card  >
    <h3>订单列表</h3>
    <el-divider />
    <!-- 搜索表单 -->
    <el-form ref="searchFormRef" :model="searchForm" label-width="140px">
      <el-row :gutter="20">
        <el-col :span="8">
          <el-form-item label="商品名称" prop="ProductName">
            <el-input v-model="searchForm.ProductName" placeholder="输入商品名称" clearable style="width: 400px" />
          </el-form-item>
        </el-col>

        <el-col :span="8">
          <el-form-item label="商品价格" prop="ProductLPrice">
            <el-input-number v-model="searchForm.ProductLPrice" :min="0" placeholder="输入最低价格" style="width: 100px" />
            <span style="margin: 0 10px">-</span>
            <el-input-number v-model="searchForm.ProductHPrice" :min="0" placeholder="输入最高价格" style="width: 110px" />
          </el-form-item>
        </el-col>

        <el-col :span="8">
          <el-form-item label="下单时间" prop="StartTime">
            <el-date-picker v-model="startTime" type="daterange" range-separator="至" start-placeholder="开始时间"
              end-placeholder="结束时间" value-format="YYYY-MM-DD" clearable />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="支付时间" prop="PayStartTime">
            <el-date-picker v-model="payTime" type="daterange" range-separator="至" start-placeholder="开始时间"
              end-placeholder="结束时间" value-format="YYYY-MM-DD" clearable style="width: 400px" />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="用户期望送达时间" prop="SBDTimeStart">
            <el-date-picker v-model="sbdTime" type="datetimerange" range-separator="至" start-placeholder="开始时间"
              end-placeholder="结束时间" value-format="YYYY-MM-DD HH:mm:ss" clearable style="width: 400px" />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="确认收货时间" prop="ReceiptTimeStart">
            <el-date-picker v-model="receiptTime" type="daterange" range-separator="至" start-placeholder="开始时间"
              end-placeholder="结束时间" value-format="YYYY-MM-DD" clearable style="width: 400px" />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="商户" prop="ShopID">
            <el-select v-model="searchForm.ShopID" placeholder="全部" clearable filterable style="width: 400px">
              <el-option label="全部" :value="0" />
              <el-option v-for="shop in shopOptions" :key="shop.ShopID" :label="shop.ShopName" :value="shop.ShopID" />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="订单状态" prop="Status">
            <el-select v-model="searchForm.Status" placeholder="全部" clearable style="width: 400px">
              <el-option label="全部" :value="0" />
              <el-option label="未支付" :value="1" />
              <el-option label="已支付" :value="2" />
              <el-option label="已受理" :value="3" />
              <el-option label="已发货" :value="4" />
              <el-option label="成功交易订单" :value="8" />
              <el-option label="交易关闭" :value="10" />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="退款状态" prop="ReturnStatus">
            <el-select v-model="searchForm.ReturnStatus" placeholder="全部" clearable style="width: 400px">
              <el-option label="全部" :value="0" />
              <el-option label="退款中" :value="1" />
              <el-option label="已退款" :value="2" />
              <el-option label="已退款（部分）" :value="5" />
              <el-option label="非退款" :value="3" />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="拼单状态" prop="GroupOrderStatus">
            <el-select v-model="searchForm.GroupOrderStatus" placeholder="全部" clearable style="width: 400px">
              <el-option label="全部" :value="0" />
              <el-option label="未开团" :value="1" />
              <el-option label="拼团中" :value="2" />
              <el-option label="拼团成功" :value="3" />
              <el-option label="拼团失败" :value="4" />
              <el-option label="系统关闭" :value="5" />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="支付方式" prop="OwnPayType">
            <el-select v-model="searchForm.OwnPayType" placeholder="全部" clearable style="width: 400px">
              <el-option label="全部" :value="0" />
              <el-option v-for="item in payTypeOptions" :key="item.value" :label="item.label" :value="item.value" />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="订单编号" prop="OrderNo">
            <el-input v-model="searchForm.OrderNo" placeholder="请输入订单编号" clearable style="width: 400px" />
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="支付流水号" prop="OrderTradeNo">
            <el-input v-model="searchForm.OrderTradeNo" placeholder="请输入支付流水号" clearable style="width: 400px" />
          </el-form-item>
        </el-col>

        <el-col :span="8">
          <el-form-item label="关键字" prop="Keyword">
            <el-input v-model="searchForm.Keyword" placeholder="收货人昵称、手机号，下单人ID、手机号" clearable style="width: 400px" />
          </el-form-item>
        </el-col>

        <el-col :span="8">
          <el-form-item label="参与营销活动" prop="PromotionType">
            <el-select v-model="searchForm.PromotionType" placeholder="全部" clearable style="width: 400px">
              <el-option label="全部" :value="null" />
              <el-option label="秒杀" :value="100" />
              <el-option label="优惠券" :value="200" />
              <el-option label="满减" :value="300" />
              <el-option label="拼团" :value="500" />
              <el-option label="勋章" :value="600" />
              <el-option label="积分抵现" :value="900" />
              <el-option label="会员权益优惠" :value="2010" />
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="商户楼层" prop="floor">
            <el-select v-model="searchForm.floor" placeholder="请选择" clearable style="width: 400px">
              <el-option v-for="floor in floorOptions" :key="floor" :label="floor" :value="floor" />
            </el-select>
          </el-form-item>
        </el-col>
      </el-row>
      <el-form-item >
        <el-button round plain type="primary" :icon="Search" @click="handleSearch">查询</el-button>
        <el-button round plain :icon="RefreshLeft" type="primary" @click="handleSearchReset">重置</el-button>
      </el-form-item>

      <el-divider />

      <!-- 操作按钮 -->
      <el-form-item label-width="0">
        <el-button v-if="canMallSendBatch" type="primary" :icon="Upload" @click="handleBatchDelivery">批量发货</el-button>
        <el-button type="primary" @click="handleGroupOrder">拼团订单</el-button>
        <el-button v-if="canOrderMallExport" type="primary" :icon="Download"
          @click="handleExportOrder">导出Excel订单</el-button>
        <el-button v-if="canOrderMallExport" type="primary" :icon="Download"
          @click="handleExportAccountStatement">导出Excel对账单</el-button>
        <el-button v-if="canOrderMallExport" type="primary" :icon="Download"
          @click="handleExportDaybook">导出Excel流水单</el-button>
        <el-button :icon="Refresh" type="primary" @click="handleRefresh">刷新</el-button>
      </el-form-item>
      <el-form-item label-width="0">
        <!-- 订单列表 - 使用扁平化数据实现 rowspan 效果 -->
        <el-table  center :data="flattenedOrderList" v-loading="loading" border stripe style="width: 100%" :span-method="spanMethod">
          <el-table-column label="订单编号/支付流水号" width="260" align="center">
            <template #default="{ row }">
              <template v-if="row.isFirst">
                <div style="white-space: pre-line">
                  <a @click="handleGoOrder(row)" style="cursor: pointer; color: #409eff">{{ row.orderNo }}</a>
                  <el-button v-if="row.orderNo" link type="primary" :icon="CopyDocument" @click="handleCopyOrderNo(row)" />
                  <br v-if="row.tradeNo || row.tradeRebateNo" />
                  {{ row.tradeNo || row.tradeRebateNo }}
                </div>
              </template>
            </template>
          </el-table-column>
          <el-table-column label="商户名称" show-overflow-tooltip width="140">
            <template #default="{ row }">
              <template v-if="row.isFirst">{{ row.shopName }}</template>
            </template>
          </el-table-column>
          <el-table-column label="生成时间" width="190">
            <template #default="{ row }">
              <template v-if="row.isFirst">{{ formatTime(row.createTime) }}</template>
            </template>
          </el-table-column>
          <el-table-column label="支付时间" width="180">
            <template #default="{ row }">
              <template v-if="row.isFirst">{{ row.payTime ? formatTime(row.payTime) : '' }}</template>
            </template>
          </el-table-column>
          <el-table-column label="用户确认收货时间" width="170">
            <template #default="{ row }">
              <template v-if="row.isFirst">{{ row.receiptTime ? formatTime(row.receiptTime) : '' }}</template>
            </template>
          </el-table-column>
          <el-table-column label="商品名称" width="200">
            <template #default="{ row }">{{ row.productName }}</template>
          </el-table-column>
          <el-table-column label="商品规格" width="140">
            <template #default="{ row }">{{ row.propertyValueNames }}</template>
          </el-table-column>
          <el-table-column label="价格" width="180">
            <template #default="{ row }">{{ formatPrice(row.salePrice, row.points) }}</template>
          </el-table-column>
          <el-table-column label="数量" width="60">
            <template #default="{ row }">{{ row.quantity }}</template>
          </el-table-column>
          <el-table-column label="支付方式" width="200" property="PayTypeDesc">
            <template #default="{ row }">
              <template v-if="row.isFirst">{{ getPayTypeDesc(row) }}</template>
            </template>
          </el-table-column>
          <el-table-column label="下单人ID/名字/手机" width="180">
            <template #default="{ row }">
              <template v-if="row.isFirst">
                <div>{{ row.uid }}</div>
                <div>{{ row.userName }}</div>
                <div>{{ row.mobile }}</div>
              </template>
            </template>
          </el-table-column>
          <el-table-column label="拼单状态" width="150">
            <template #default="{ row }">
              <template v-if="row.isFirst">
                <div style="white-space: normal;">{{ row.groupOrderStatus }}</div>
                <el-button icon="View" @click="goGroupOrderHandler(row)" v-if="row.groupOrderNo" type="primary" plain size="small">详情</el-button>
              </template>
            </template>
          </el-table-column>
          <el-table-column label="是否需要发票" width="110">
            <template #default="{ row }">
              <template v-if="row.isFirst">{{ row.invoice }}</template>
            </template>
          </el-table-column>
          <el-table-column label="用户留言" width="180">
            <template #default="{ row }">
              <template v-if="row.isFirst"><span style="white-space: normal;">{{ row.clientRemark || '' }}</span></template>
            </template>
          </el-table-column>
          <el-table-column label="用户期望配送时段" width="150">
            <template #default="{ row }">
              <template v-if="row.isFirst">{{ getSBDTimeDesc(row.sbdTimeStart, row.sbdTimeEnd) }}</template>
            </template>
          </el-table-column>
          <el-table-column label="商家预约提货时间" width="150">
            <template #default="{ row }">
              <template v-if="row.isFirst">{{ row.shopPickUpTime ? formatTime(row.shopPickUpTime) : '' }}</template>
            </template>
          </el-table-column>
          <el-table-column label="用户预约提货时间" width="200">
            <template #default="{ row }">{{ row.userPickUpPeriod || '' }}</template>
          </el-table-column>
          <el-table-column label="提货地点" width="240">
            <template #default="{ row }">{{ row.pickUpAddr || '' }}</template>
          </el-table-column>
          <el-table-column label="退款状态" width="100">
            <template #default="{ row }">
              <template v-if="row.returnStatus">{{ row.returnStatus }}</template>
            </template>
          </el-table-column>
          <el-table-column label="退款数量" width="100">
            <template #default="{ row }">
              <template v-if="row.returnStatus">{{ row.backQuantity }}</template>
            </template>
          </el-table-column>
          <el-table-column label="退款金额" width="180">
            <template #default="{ row }">
              <el-text v-if="row.returnStatus">{{ formatPrice(row.backPrice, row.backPoints) }}</el-text>
            </template>
          </el-table-column>
          <el-table-column label="订单小计" width="160">
            <template #default="{ row }">{{ formatPrice(row.detailTotalPrice, row.detailTotalPoints) }}</template>
          </el-table-column>
          <!-- 优惠列按 PromotionCatetory 枚举顺序：Member(1)->Seckill(100)->Promotion(200)->MoneyOff(300)->Group(500)->Medal(600)->Distribution(700)->PointsCash(900)+消耗积分->TiktokAcitvity(2000) -->
          <el-table-column label="会员权益优惠" width="110">
            <template #default="{ row }">
              <template v-if="row.promoMember > 0">¥{{ row.promoMember.toFixed(2) }}</template>
              <template v-else>-</template>
            </template>
          </el-table-column>
          <el-table-column label="秒杀优惠" width="100">
            <template #default="{ row }">
              <template v-if="row.promoSeckill > 0">¥{{ row.promoSeckill.toFixed(2) }}</template>
              <template v-else>-</template>
            </template>
          </el-table-column>
          <el-table-column label="优惠券优惠" width="100">
            <template #default="{ row }">
              <template v-if="row.promoCoupon > 0">¥{{ row.promoCoupon.toFixed(2) }}</template>
              <template v-else>-</template>
            </template>
          </el-table-column>
          <el-table-column label="满减优惠" width="100">
            <template #default="{ row }">
              <template v-if="row.promoMoneyOff > 0">¥{{ row.promoMoneyOff.toFixed(2) }}</template>
              <template v-else>-</template>
            </template>
          </el-table-column>
          <el-table-column label="拼团优惠" width="100">
            <template #default="{ row }">
              <template v-if="row.promoGroup > 0">¥{{ row.promoGroup.toFixed(2) }}</template>
              <template v-else>-</template>
            </template>
          </el-table-column>
          <el-table-column label="勋章优惠" width="100">
            <template #default="{ row }">
              <template v-if="row.promoMedal > 0">¥{{ row.promoMedal.toFixed(2) }}</template>
              <template v-else>-</template>
            </template>
          </el-table-column>
          <el-table-column label="推广优惠" width="100">
            <template #default="{ row }">
              <template v-if="row.promoDistribution > 0">¥{{ row.promoDistribution.toFixed(2) }}</template>
              <template v-else>-</template>
            </template>
          </el-table-column>
          <el-table-column label="积分抵现优惠" width="110">
            <template #default="{ row }">
              <template v-if="row.promoPointsCash > 0">¥{{ row.promoPointsCash.toFixed(2) }}</template>
              <template v-else>-</template>
            </template>
          </el-table-column>
          <el-table-column label="积分抵现消耗积分" width="140">
            <template #default="{ row }">
              <template v-if="row.promoPointsCashPoints > 0">{{ row.promoPointsCashPoints }}积分</template>
              <template v-else>-</template>
            </template>
          </el-table-column>
          <el-table-column label="抖音活动优惠" width="110">
            <template #default="{ row }">
              <template v-if="row.promoTiktok > 0">¥{{ row.promoTiktok.toFixed(2) }}</template>
              <template v-else>-</template>
            </template>
          </el-table-column>
          <el-table-column label="订单总价格" width="240">
            <template #default="{ row }">
              <template v-if="row.isFirst">
                <div>{{ formatPrice(row.orderTotalPrice, row.orderTotalPoints) }}</div>
                <!-- HasExpress() = DeliverType != StorePickup(1)，即有物流时展示快递信息 -->
                <template v-if="row.deliverType !== 1">
                  <div v-if="row.expressNumber">物流单号: {{ row.expressNumber }}</div>
                  <div style="color:gray">(含快递费：{{ row.orderTotalPrice > 0 ? row.postFee : 0 }} 元)</div>
                </template>
                <!-- 非物流时展示配送方式文字 -->
                <template v-else>
                  <div>{{ getDeliverTypeDesc(row) }}</div>
                </template>
              </template>
            </template>
          </el-table-column>
          <el-table-column label="收货信息" width="350">
            <template #default="{ row }">
              <template v-if="row.isFirst">
                <div v-if="row.receiveAddress">{{ row.receiveAddress }}</div>
                <div v-if="row.receiver">{{ row.receiver }}</div>
                <div v-if="row.receiverPhone">{{ row.receiverPhone }}</div>
              </template>
            </template>
          </el-table-column>
          <el-table-column label="评价" width="100">
            <template #default="{ row }">
              <template v-if="row.isFirst && canOrderComment && row.isComment">
                <el-button type="primary" plain size="small">评价</el-button>
              </template>
            </template>
          </el-table-column>
          <el-table-column label="姓名" width="100">
            <template #default="{ row }">
              <template v-if="row.isFirst">{{ row.identityName || '--' }}</template>
            </template>
          </el-table-column>
          <el-table-column label="身份证" width="150">
            <template #default="{ row }">
              <template v-if="row.isFirst">{{ row.identityNo || '--' }}</template>
            </template>
          </el-table-column>
          <el-table-column label="订单状态" width="180" fixed="right" align="center">
            <template #default="{ row }">
              <div v-if="row.isFirst" style="margin:12px 0;">
                <div>{{ getOrderStatusDesc(row) }}</div>
                <div v-if="row.orderReturnDesc">{{ row.orderReturnDesc }}</div>
                <el-button icon="View" size="small" plain type="primary" v-if="checkPermission('OrderDetail')" @click="handleDetailOrder(row)">详情</el-button>
              </div>
            </template>
          </el-table-column>
          <!-- <el-table-column label="操作" width="100" fixed="right">
            <template #default="{ row }">
              <el-space wrap style="margin:12px 0;">
              <el-button type="primary" v-if="row.isFirst && canOrderDetail" plain size="small" :icon="View" @click="handleView(row)">详情</el-button>
              </el-space>
              <el-space wrap style="margin:12px 0;">
              <el-button type="primary" v-if="row.isFirst && canOrderDetail" plain size="small" :icon="View" @click="handleView(row)">详情</el-button>
              </el-space>
              <el-space wrap style="margin:12px 0;">
              <el-button type="primary" v-if="row.isFirst && canOrderDetail" plain size="small" :icon="View" @click="handleView(row)">详情</el-button>
              </el-space>
              <el-space wrap style="margin:12px 0;">
              <el-button type="primary" v-if="row.isFirst && canOrderDetail" plain size="small" :icon="View" @click="handleView(row)">详情</el-button>
              </el-space>
            </template>
          </el-table-column> -->
        </el-table>
      </el-form-item>
      <el-form-item label-width="0">
        <!-- 分页 -->
        <div class="pagination-wrapper">
          <el-pagination v-model:current-page="pagination.page" v-model:page-size="pagination.size"
            :page-sizes="[20, 50, 80]" :total="pagination.total" layout="total, sizes, prev, pager, next, jumper"
            @size-change="handleSizeChange" @current-change="handleCurrentChange" />
        </div>
      </el-form-item>

    </el-form>

  </el-card>

  <!-- 导出流水单对话框 -->
  <el-dialog v-model="exportDaybookVisible" title="导出流水单" width="500px">
    <el-form>
      <el-form-item label="订单时间">
        <el-date-picker v-model="exportMonth" type="month" placeholder="选择月" value-format="YYYY-MM"
          style="width: 400px" />
      </el-form-item>
    </el-form>
    <template #footer>
      <el-button type="primary" @click="handleExportDaybookConfirm">确定</el-button>
      <el-button @click="exportDaybookVisible = false">取消</el-button>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, reactive, onMounted, computed } from 'vue'
import { Search, Refresh, RefreshLeft, Upload, Download, View, CopyDocument } from '@element-plus/icons-vue'
import { ElMessage, ElMessageBox, rowContextKey } from 'element-plus'
import clipboard3 from 'vue-clipboard3'
import dayjs from 'dayjs'
import store from '@/store'
import request from '@/utils/request'
import * as api from '../api'
import type { SearchForm, ShopOption } from './etypes'
import checkPermission from '@/utils/permission'
import { getPayTypeOptions } from '@/utils/payType'
import router from '@/router'

defineOptions({
  name: 'MallOrderIndex',
})

const { toClipboard } = clipboard3()
const mallId = computed(() => store.getters.mallId)
const canOrderMallExport = computed(() => checkPermission('OrderMallExport'))
const canMallSendBatch = computed(() => checkPermission('MallSendBatch'))
const canOrderDetail = computed(() => checkPermission('OrderDetail'))
const canOrderComment = computed(() => checkPermission('OrderComment'))
const canOrderExpress = computed(() => checkPermission('OrderExpress'))
const route = useRoute()
const searchFormRef = ref()
const listData = ref<any>(null)
const searchForm = reactive<SearchForm>({
  MallID: mallId.value,
  GroupOrderNo: route.query.GroupOrderNo || '',
  DisOrderNo: route.query.disOrderNo,
  ProductName: '',
  ProductLPrice: 0,
  ProductHPrice: 0,
  StartTime: '',
  EndTime: '',
  PayStartTime: '',
  PayEndTime: '',
  SBDTimeStart: '',
  SBDTimeEnd: '',
  ReceiptTimeStart: '',
  ReceiptTimeEnd: '',
  ShopID: 0,
  Status: 0,
  ReturnStatus: 0,
  GroupOrderStatus: 0,
  OwnPayType: 0,
  OrderNo: '',
  OrderTradeNo: '',
  Keyword: '',
  PromotionType: null,
  floor: '',
  PageIndex: 1,
  PageSize: 20,
})

const startTime = ref<string[]>([
  dayjs().subtract(1, 'month').format('YYYY-MM-DD'),
  dayjs().format('YYYY-MM-DD')
])
const payTime = ref<string[]>([])
const sbdTime = ref<string[]>([])
const receiptTime = ref<string[]>([])

const pagination = reactive({
  page: 1,
  size: 20,
  total: 0,
})

const orderList = ref<any[]>([])
const shopOptions = ref<ShopOption[]>([])
const floorOptions = ref<string[]>([])
const payTypeOptions = getPayTypeOptions()

const exportDaybookVisible = ref(false)
const exportMonth = ref(dayjs().format('YYYY-MM'))

const loading = ref(false)

// 不需要合并的列索引集合（多规格商品每行独立显示的列）
// 商品名称(5), 商品规格(6), 价格(7), 数量(8), 用户预约提货时间(16), 提货地点(17),
// 退款状态(18), 退款数量(19), 退款金额(20), 订单小计(21),
// 会员权益优惠(22), 秒杀优惠(23), 优惠券优惠(24), 满减优惠(25), 拼团优惠(26),
// 勋章优惠(27), 推广优惠(28), 积分抵现优惠(29), 积分抵现消耗积分(30), 抖音活动优惠(31)
const noMergeColumnIndexes = new Set([5, 6, 7, 8, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30, 31])

// 表格合并方法：对"需要合并"的列，首行 rowspan=明细数，其余行隐藏
const spanMethod = ({ row, columnIndex }: { row: any; column: any; rowIndex: number; columnIndex: number }) => {
  // 独立列不合并
  if (noMergeColumnIndexes.has(columnIndex)) {
    return { rowspan: 1, colspan: 1 }
  }
  // 需要合并的列
  if (row.isFirst) {
    return { rowspan: row.rowSpan, colspan: 1 }
  }
  // 非首行隐藏
  return { rowspan: 0, colspan: 0 }
}

// 扁平化订单列表（用于实现 rowspan 效果）
const flattenedOrderList = computed(() => {
  const result: any[] = []
  orderList.value.forEach((order: any) => {
    if (order.OrderDetails && order.OrderDetails.length > 0) {
      order.OrderDetails.forEach((detail: any, index: number) => {
        result.push({
          // 订单基础信息（第一行才显示）
          isFirst: index === 0,
          rowSpan: order.OrderDetails.length,
          orderNo: order.Order?.OrderNo || '',
          tradeNo: order.OrderTrade?.OrderTradeNo || '',
          tradeRebateNo: order.Order?.TradeRebateNo || '',
          shopName: listData.value.Shops?.find((shop: any) => shop.ShopID === detail?.ShopID)?.ShopName || '会员商场',
          createTime: order.Order?.CreateTime || '',
          payTime: order.Order?.PayTime || '',
          receiptTime: order.Order?.ReceiptTime || '',
          uid: order.Order?.UID || '',
          userName: order.Order?.UserName || '',
          mobile: order.Order?.Mobile || '',
          groupOrderStatus: order.GroupOrder?.GroupOrderStatus ? getGroupOrderStatusDesc(order.GroupOrder.GroupOrderStatus) : '',
          groupOrderNo: order.GroupOrder?.GroupOrderNo || '',
          invoice: getInvoiceDesc(order),
          clientRemark: order.Order?.ClientRemark || '',
          sbdTimeStart: order.Order?.SBDTimeStart || '',
          sbdTimeEnd: order.Order?.SBDTimeEnd || '',
          shopPickUpTime: order.OrderPickUpTimes?.[order.Order.ID] || '',
          // 商品明细信息
          productName: detail.ProductName || '',
          propertyValueNames: detail.PropertyValueNames || '',
          salePrice: detail.SalePrice || 0,
          points: detail.Points || 0,
          quantity: detail.Quantity || 0,
          // 提货信息
          userPickUpPeriod: getUserPickUpPeriod(detail, order.orderDetailPickUps),
          pickUpAddr: getPickUpAddr(detail, order.orderDetailPickUps, order.orderPickUpDict || {}),
          // 退款信息（订单明细级别）
          returnStatus: getReturnStatusDesc(order.ReturnOrders, detail),
          backQuantity: getBackQuantity(order.ReturnOrders, detail),
          backPrice: getBackPrice(order.ReturnOrders, detail),
          backPoints: getBackPoints(order.ReturnOrders, detail),
          // 订单级别的退款描述
          orderReturnDesc: index === 0 ? getOrderReturnDesc(order) : '',
          // 订单状态
          orderStatus: order.Order?.OrderStatus || 0,
          orderPayStatus: order.Order?.OrderPayStatus || 0,
          payType: order.Order?.PayType || 0,
          memberPay: order.Order?.MemberPay || 0,
          productSource3TP: order.Order?.ProductSource3TP || 0,
          transportFormType: order.Order?.TransportFormType || 0,
          jdSendStatus: order.Order?.JDSendStatus || 0,
          jdSendMark: order.Order?.JDSendMark || '',
          // 配送方式相关（订单总价格栏展示用）
          // DeliverType: StorePickup=1, Logistics=2, Coupon=4, Virtual=5
          deliverType: order.Order?.DeliverType || 0,
          // OrderType: None=0, Common=1, Group=2, TakeOut=3
          orderType: order.Order?.OrderType || 0,
          // 当前订单第一个明细对应的 pickUp（与 CSHTML orderPickUp 变量一致）
          orderPickUp: index === 0 ? (order.orderDetailPickUps?.find((p: any) => p.OrderDetailID === detail.ID) ?? null) : null,
          // 发票信息
          isComment: order.Order?.IsComment || false,
          // 各类优惠明细（明细级别，每个商品规格独立显示）
          // 多规格商品订单中，每个 OrderDetail 对应各自的优惠金额
          // 顺序严格按照 .NET PromotionCatetory 枚举顺序：Member(1), Seckill(100), Promotion(200), MoneyOff(300), Group(500), Medal(600), Distribution(700), PointsCash(900), TiktokAcitvity(2000)
          // Member 列：优先取 Member(1)，无数据则 fallback 到 MemberPromoton(2010)
          promoMember: (() => {
            const detailPromotions = getDetailPromotionDetails(order.OrderPromotionDetails, detail)
            return getPromotionAmount(detailPromotions, PC.Member) || getPromotionAmount(detailPromotions, PC.MemberPromoton)
          })(),
          promoSeckill: getPromotionAmount(getDetailPromotionDetails(order.OrderPromotionDetails, detail), PC.Seckill),
          promoCoupon: getPromotionAmount(getDetailPromotionDetails(order.OrderPromotionDetails, detail), PC.Promotion),
          promoMoneyOff: getPromotionAmount(getDetailPromotionDetails(order.OrderPromotionDetails, detail), PC.MoneyOff),
          promoGroup: getPromotionAmount(getDetailPromotionDetails(order.OrderPromotionDetails, detail), PC.Group),
          promoMedal: getPromotionAmount(getDetailPromotionDetails(order.OrderPromotionDetails, detail), PC.Medal),
          promoDistribution: getPromotionAmount(getDetailPromotionDetails(order.OrderPromotionDetails, detail), PC.Distribution),
          // 积分抵现优惠金额（PointsCash=900）
          promoPointsCash: getPromotionAmount(getDetailPromotionDetails(order.OrderPromotionDetails, detail), PC.PointsCash),
          // 积分抵现消耗积分：取 PointsCash(900) 的 SubPromotionPoints 绝对值（与 CSHTML Math.Abs(info?.Item3 ?? 0) 一致）
          promoPointsCashPoints: Math.abs(getPromotionPoints(getDetailPromotionDetails(order.OrderPromotionDetails, detail), PC.PointsCash)),
          promoTiktok: getPromotionAmount(getDetailPromotionDetails(order.OrderPromotionDetails, detail), PC.TiktokActivity),
          // 订单小计（每个明细一行显示）
          // 对应 .NET Orders.cshtml 逻辑：
          //   promotionDetail = OrderPromotionDetails.FirstOrDefault(o => o.OrderDetailId == orderDetail.ID && o.OrderID == orderDetail.OrderID)
          //   detailTotalPriceAndDiscount = SubTotalPrice2 + promotionList.Sum(o => o.Item2)  (SubPromotionPrice 之和，优惠为负数)
          //   detailTotalPointsAndDiscount = SubTotalPoints2 + promotionList.Sum(o => o.Item3)
          //   拼团订单(OrderType==2) 积分不计入小计
          detailTotalPrice: (() => {
            const promotionDetail = order.OrderPromotionDetails?.find(
              (pd: any) => pd.OrderDetailId === detail.ID && pd.OrderID === detail.OrderID
            )
            const promotionPriceSum = promotionDetail?.PromotionItems?.reduce(
              (sum: number, item: any) => sum + (item.SubPromotionPrice || 0), 0
            ) || 0
            return (detail.SubTotalPrice2 || 0) + promotionPriceSum
          })(),
          detailTotalPoints: (() => {
            // 拼团订单积分不计入小计
            if (order.Order?.OrderType === 2) return 0
            const promotionDetail = order.OrderPromotionDetails?.find(
              (pd: any) => pd.OrderDetailId === detail.ID && pd.OrderID === detail.OrderID
            )
            const promotionPointsSum = promotionDetail?.PromotionItems?.reduce(
              (sum: number, item: any) => sum + (item.SubPromotionPoints || 0), 0
            ) || 0
            return (detail.SubTotalPoints2 || 0) + promotionPointsSum
          })(),
          // 订单总价（第一行显示）
          orderTotalPrice: index === 0 ? (order.Order.TotalPrice + order.Order.PostFee - order.Order.BackTotalPrice) : 0,
          // TotalPoints3 是 decimal? 序列化到 JS 后直接是 number，无需 .Value
          orderTotalPoints: index === 0 ? (order.Order.TotalPoints3 || 0) : 0,
          postFee: index === 0 ? order.Order.PostFee || 0 : 0,
          expressNumber: index === 0 ? order.Order?.ExpressNumber || '' : '',
          // 收货信息（拼接 Province+City+District+Town+ReceiveAddress，与 .NET Order.Address() 逻辑一致）
          receiveAddress: index === 0 ? getOrderAddress(order.Order) : '',
          receiver: index === 0 ? order.Order?.Receiver || '' : '',
          receiverPhone: index === 0 ? order.Order?.ReceiverPhone || '' : '',
          // 身份信息
          identityName: index === 0 ? order.Order?.IdentityName || '' : '',
          identityNo: index === 0 ? order.Order?.IdentityNo || '' : '',
          // 支付方式描述
          payTypeDesc: index === 0 ? order.Order?.PayTypeDesc : '',
          // 优惠信息
          discountPrice: index === 0 ? (order.Order?.DiscountPrice || order.Order?.DiscountAmount || 0) : 0,
          discountPoints: index === 0 ? (order.Order?.DiscountPoints || 0) : 0,
          promotionDesc: index === 0 ? getPromotionDesc(order) : '',
          orderId:order.Order?.ID
        })
      })
    }
  })
  return result
})

// PromotionType 枚举值（API 返回 item.Type 字段，与 .NET PromotionType 枚举一致）
const enum PT {
  Member = 1, Vouchers = 2, DiscountCoupon = 3, Seckill = 4,
  FullMoney = 20, FullQuantity = 21, Group = 30, Medal = 40,
  ProductBonus = 50, ServiceBonus = 51,
  TiktokAcitvityDiscount = 80, PointsCash = 90, MemberPromotion = 100,
}

// PromotionCatetory 枚举值（用于表头分组 key）
const enum PC {
  Member = 1, Seckill = 100, Promotion = 200, MoneyOff = 300,
  Group = 500, Medal = 600, Distribution = 700,
  PointsCash = 900, TiktokActivity = 2000, MemberPromoton = 2010,
}

// 对应 .NET ProductHelper.GetPromotionType：将 item.Type (PromotionType) 转为 PromotionCatetory
const getPromotionCategoryFromType = (type: number): number => {
  switch (type) {
    case PT.Member:            return PC.Member
    case PT.Vouchers:
    case PT.DiscountCoupon:    return PC.Promotion
    case PT.Seckill:           return PC.Seckill
    case PT.FullMoney:
    case PT.FullQuantity:      return PC.MoneyOff
    case PT.Group:             return PC.Group
    case PT.Medal:             return PC.Medal
    case PT.TiktokAcitvityDiscount: return PC.TiktokActivity
    case PT.PointsCash:        return PC.PointsCash
    case PT.MemberPromotion:   return PC.MemberPromoton
    default:                   return PC.Distribution
  }
}

// 对应 .NET ProductHelper.GetPromotion：将 OrderPromotionDetails 中所有 PromotionItems
// 按 PromotionCatetory 分组求和（使用 SubPromotionPrice / SubPromotionPoints）
const buildPromotionMap = (promotionDetails: any[]): Map<number, { price: number; points: number }> => {
  const map = new Map<number, { price: number; points: number }>()
  if (!promotionDetails?.length) return map
  for (const detail of promotionDetails) {
    if (!detail.PromotionItems?.length) continue
    for (const item of detail.PromotionItems) {
      const category = getPromotionCategoryFromType(item.Type)
      const existing = map.get(category)
      if (existing) {
        existing.price += item.SubPromotionPrice || 0
        existing.points += item.SubPromotionPoints || 0
      } else {
        map.set(category, { price: item.SubPromotionPrice || 0, points: item.SubPromotionPoints || 0 })
      }
    }
  }
  return map
}

// 按明细ID过滤 OrderPromotionDetails，返回当前 detail 对应的优惠记录数组
const getDetailPromotionDetails = (promotionDetails: any[], detail: any): any[] => {
  if (!promotionDetails?.length || !detail) return []
  return promotionDetails.filter(
    (pd: any) => pd.OrderDetailId === detail.ID && pd.OrderID === detail.OrderID
  )
}

// 按 PromotionCatetory 获取优惠金额
const getPromotionAmount = (promotionDetails: any[], catetory: number): number => {
  const map = buildPromotionMap(promotionDetails)
  return map.get(catetory)?.price ?? 0
}

// 按 PromotionCatetory 获取优惠积分
const getPromotionPoints = (promotionDetails: any[], catetory: number): number => {
  const map = buildPromotionMap(promotionDetails)
  return map.get(catetory)?.points ?? 0
}

// 获取订单列表
const fetchOrderList = async () => {
  try {
    loading.value = true
    const params = { ...searchForm }
    if (startTime.value && startTime.value.length === 2) {
      params.StartTime = startTime.value[0]
      params.EndTime = startTime.value[1]
    }
    if (payTime.value && payTime.value.length === 2) {
      params.PayStartTime = payTime.value[0]
      params.PayEndTime = payTime.value[1]
    }
    if (sbdTime.value && sbdTime.value.length === 2) {
      params.SBDTimeStart = sbdTime.value[0]
      params.SBDTimeEnd = sbdTime.value[1]
    }
    if (receiptTime.value && receiptTime.value.length === 2) {
      params.ReceiptTimeStart = receiptTime.value[0]
      params.ReceiptTimeEnd = receiptTime.value[1]
    }
    params.PageIndex = pagination.page

    // 使用 api.ts 中定义的函数（从 MallOrderController.Orders 方法调用 Order/OrderSearch）
    const res: any = await api.OrderSearchAPI(params)
    if (res?.Code === 1) {
      const data = res.Data
      listData.value = data
      orderList.value = data.OrderRoots || []
      pagination.total = data.OrderCount || 0
    } else {
      ElMessage.error(res?.Message || '获取订单列表失败')
    }
  } catch (error: any) {
    ElMessage.error(error?.message || '获取订单列表失败')
  } finally {
    loading.value = false
  }
}

const fetchShopOptions = async () => {
  try {
    const { getMallFloorsAPI } = await import('@/api/general')
    
    // 从 MallShop_GetECShops 获取商户列表
    const shopRes: any = await request({
      url: '/api/shopping/MallShop/GetECShops',
      method: 'get',
      params: { mallID: mallId.value }
    })
    if (shopRes?.Code === 1) {
      shopOptions.value = shopRes.Data || []
    }

    // 获取楼层信息
    const floorRes: any = await getMallFloorsAPI({ mallID: mallId.value })
    if (floorRes?.Code === 1) {
      floorOptions.value = floorRes.Data || []
    }

  } catch (error: any) {
    console.error('获取数据失败', error)
  }
}

// 拼接收货地址（等同于 .NET Order.Address() 方法：Province+City+District+Town+ReceiveAddress）
const getOrderAddress = (order: any): string => {
  if (!order) return ''
  // 对应 .NET Order.Address() 方法逻辑：
  // 1. HomeAddress 优先（API 层面一般映射为已拼好的完整地址）
  if (order.HomeAddress) return order.HomeAddress
  // 2. 只有 DeliverType == Logistics(2) 才展示地址，其他（自提=1/卡券=4/虚拟=5）返回空
  if (order.DeliverType !== 2) return ''
  const parts: string[] = []
  if (order.Province) parts.push(order.Province)
  if (order.City) parts.push(order.City)
  if (order.District) parts.push(order.District)
  if (order.Town) parts.push(order.Town)
  if (order.ReceiveAddress) parts.push(order.ReceiveAddress)
  return parts.join(',')
}

// 格式化时间
const formatTime = (time: string) => {
  if (!time) return ''
  return dayjs(time).format('YYYY-MM-DD HH:mm:ss')
}

// 格式化价格（对应 .NET ProductHelper.GetPriceDesc：price保留2位小数，points用Math.Ceiling取整）
const formatPrice = (price: number, points: number) => {
  const roundedPrice = price ? Math.round(price * 100) / 100 : 0
  const ceilPoints = points ? Math.ceil(points) : 0
  if (roundedPrice > 0 && ceilPoints > 0) {
    return `¥${roundedPrice.toFixed(2)} + ${ceilPoints}积分`
  }
  if (ceilPoints > 0) {
    return `${ceilPoints}积分`
  }
  return `¥${roundedPrice.toFixed(2)}`
}

// 获取支付方式描述
const getPayTypeDesc = (row: any) => {
  return row.payTypeDesc || ''
}

// 根据支付类型获取标签
const getPayTypeLabel = (payType: number, memberPay: number): string => {
  if (memberPay > 0) return '会员积分'
  const option = payTypeOptions.find(o => o.value === payType)
  return option?.label || ''
}

// 获取优惠信息描述
const getPromotionDesc = (order: any): string => {
  const descs: string[] = []
  if (order.Order?.DiscountPrice > 0) {
    descs.push(`优惠金额: ¥${order.Order.DiscountPrice.toFixed(2)}`)
  }
  if (order.Order?.DiscountAmount > 0) {
    descs.push(`优惠: ¥${order.Order.DiscountAmount.toFixed(2)}`)
  }
  // 营销活动描述
  if (order.PromotionInfos && order.PromotionInfos.length > 0) {
    const promotionNames = order.PromotionInfos.map((p: any) => p.PromotionName || p.Name).filter(Boolean)
    if (promotionNames.length > 0) {
      descs.push(promotionNames.join('、'))
    }
  }
  return descs.join(' | ')
}

// 获取订单状态描述（对应 Orders.cshtml 订单状态列逻辑）
// TransportFormType: JDSend=4；OrderStatus: Send=4, Accepted=3
// ProductSource3TP: AllinPay=9；JDSendStatus: CreateFail=9
const getOrderStatusDesc = (row: any) => {
  // 京东速配订单：TransportFormType==JDSend(4) 且 OrderStatus==Send(4)
  if (row.transportFormType === 4 && row.orderStatus === 4) {
    // 下单失败时展示失败原因（对应 CSHTML CreateFail 分支，JDSendMark 为 tooltip）
    if (row.jdSendStatus === 9 && row.jdSendMark) {
      return `${getJDSendStatusDesc(row.jdSendStatus)}(${row.jdSendMark})`
    }
    return getJDSendStatusDesc(row.jdSendStatus)
  }
  // AllinPay（通联储值卡）订单：ProductSource3TP==AllinPay(9)
  if (row.productSource3TP === 9) {
    return getAllinPayOrderStatusDesc(row.orderStatus)
  }
  // 普通订单：TransportFormType==0 且 OrderStatus==Accepted(3) 显示已备货
  if (row.transportFormType === 0 && row.orderStatus === 3) {
    return '已备货'
  }
  return getOrderStatusText(row.orderStatus)
}

// 京东速配订单状态（对应 .NET JDSendStatus 枚举）
const getJDSendStatusDesc = (status: number) => {
  const statusMap: Record<number, string> = {
    0: '未创建京东速配单',
    1: '抢单成功',
    2: '取货失败',
    3: '超时未抢单',
    4: '配送员收货',
    5: '骑士到店',
    6: '拒收',
    7: '妥投',
    8: '已创建京东速配单',
    9: '京东速配下单失败',
    10: '京东速配已取消',
  }
  return statusMap[status] || ''
}

// AllinPay（通联储值卡）订单状态（对应 .NET DataDict.OrderStatusDictForAllinPay）
const getAllinPayOrderStatusDesc = (status: number) => {
  const statusMap: Record<number, string> = {
    1: '未支付',
    2: '待充值',
    3: '待充值',
    4: '已充值',
    8: '已充值',
    10: '交易关闭',
    12: '交易关闭',
  }
  return statusMap[status] || ''
}

// 普通订单状态（对应 .NET OrderStatus 枚举的 Description）
const getOrderStatusText = (status: number) => {
  const statusMap: Record<number, string> = {
    1: '未支付',
    2: '已支付',
    3: '已受理',
    4: '已发货',
    8: '成功交易订单',
    10: '交易关闭(管理员关闭)',
    12: '交易关闭',
  }
  return statusMap[status] || ''
}

// 获取拼团状态描述
const getGroupOrderStatusDesc = (status: number) => {
  const statusMap: Record<number, string> = {
    1: '未开团',
    2: '拼团中',
    3: '拼团成功',
    4: '拼团失败',
    5: '系统关闭',
  }
  return statusMap[status] || ''
}

// 获取发票描述
const getInvoiceDesc = (order: any) => {
  const invoice = order.Invoices?.find((inv: any) => inv.OrderTradeID === order.Order?.OrderTradeID)
  const config = order.MallConfigs?.find((cfg: any) => cfg.MallID === order.Order?.MallID)
  if (invoice) {
    return `是`
  }
  if (config && !config.IsSupportInvoice) {
    return '--'
  }
  return '否'
}

// 获取期望配送时段描述
const getSBDTimeDesc = (startTime: string, endTime: string) => {
  if (!startTime || !endTime) return ''
  return `${dayjs(startTime).format('MM月DD日')} ~ ${dayjs(endTime).format('MM月DD日')}`
}

// 获取用户预约提货时段
const getUserPickUpPeriod = (detail: any, pickUps: any[]) => {
  const pickUp = pickUps?.find((p: any) => p.OrderDetailID === detail.ID)
  if (pickUp && [4, 5, 6, 7].includes(Number(pickUp.TimeType))) {
    const date = dayjs(pickUp.PrePickUpDate)
    const dateStr = date.format('MM月DD日') + getWeekDay(date)
    const timeRange = `${getTimeSpan(pickUp.PrePickUpStart)}-${getTimeSpan(pickUp.PrePickUpEnd)}`
    return `${dateStr} ${timeRange}`
  }
  return ''
}

const getPickUpAddr = (detail: any, pickUps: any[], orderPickUpDict: Record<string, any>) => {
  const pickUp = pickUps?.find((p: any) => p.OrderDetailID === detail.ID)
  if (pickUp && [4, 5, 6, 7].includes(Number(pickUp.TimeType))) {
    return orderPickUpDict?.[detail.ID] || ''
  }
  return ''
}

// 获取退款状态描述
const getReturnStatusDesc = (returnOrders: any[], detail: any) => {
  const returnOrder = returnOrders?.find((r: any) => r.OrderDetailID === detail.ID)
  if (returnOrder && returnOrder.ReturnOrderStatus !== 2 && returnOrder.ReturnOrderStatus !== 7) {
    const statusMap: Record<number, string> = {
      1: '退款中',
      2: '已退款',
      3: '打款中',
      4: '退款完成',
      5: '退款失败',
      6: '审核通过待退款',
    }
    return statusMap[returnOrder.ReturnOrderStatus] || ''
  }
  return ''
}

// 获取退款数量
const getBackQuantity = (returnOrders: any[], detail: any) => {
  const returnOrder = returnOrders?.find((r: any) => r.OrderDetailID === detail.ID)
  if (returnOrder && returnOrder.ReturnOrderStatus !== 2 && returnOrder.ReturnOrderStatus !== 7) {
    return returnOrder.BackQuantity || detail.Quantity
  }
  return 0
}

// 获取退款金额
const getBackPrice = (returnOrders: any[], detail: any) => {
  const returnOrder = returnOrders?.find((r: any) => r.OrderDetailID === detail.ID)
  if (returnOrder && returnOrder.ReturnOrderStatus !== 2 && returnOrder.ReturnOrderStatus !== 7) {
    return returnOrder.ReturnAmount || detail.SubTotalPrice
  }
  return 0
}

// 获取退款积分
const getBackPoints = (returnOrders: any[], detail: any) => {
  const returnOrder = returnOrders?.find((r: any) => r.OrderDetailID === detail.ID)
  if (returnOrder && returnOrder.ReturnOrderStatus !== 2 && returnOrder.ReturnOrderStatus !== 7) {
    return returnOrder.ReturnBonus || detail.SubTotalPoints
  }
  return 0
}

// 获取退单描述（订单级别）
const getReturnOrderDesc = (row: any) => {
  // 这里需要从原始订单数据中获取退款状态描述
  // 由于我们传递的是扁平化的数据，需要从原始数据中查找
  // 暂时返回空，实际应该从 orderList 中找到对应的订单并返回退款描述
  return ''
}

// 获取订单级别的退款状态描述
const getOrderReturnDesc = (order: any) => {
  if (!order.Order) return ''
  
  const orderObj = order.Order
  let returnOrderDesc = ''
  
  // 已退款(全额)
  if (orderObj.IsAllRefund) {
    returnOrderDesc = '已退款(全额)'
  } 
  // 已退款(部分)
  else if (orderObj.IsRefund === true) {
    returnOrderDesc = '已退款(部分)'
  } 
  // 退款中
  else if (orderObj.IsRefunding) {
    returnOrderDesc = '退款中'
  }
  
  return returnOrderDesc
}

// 获取配送方式描述（对应 CSHTML 订单总价格列的 else 分支逻辑）
// 只有 DeliverType == StorePickup(1)（非物流）时才调用此方法
// OrderType: TakeOut=3; PickUpTimeType: DineIn=8, PreBookDay=5, PreBookHour=4, PreBookDayToShop=7, PreBookHourToShop=6
const getDeliverTypeDesc = (row: any): string => {
  // OrderType == TakeOut(3) 且有 orderPickUp 时，按 TimeType 细分
  if (row.orderType === 3 && row.orderPickUp) {
    const timeType = row.orderPickUp.TimeType
    if (timeType === 8) return '堂食'                        // DineIn
    if (timeType === 4 || timeType === 5) return '及时送'    // PreBookHour / PreBookDay
    if (timeType === 6 || timeType === 7) return '到店自提'  // PreBookHourToShop / PreBookDayToShop
  }
  return '自提'
}

// 获取星期几
const getWeekDay = (date: any) => {
  const weekMap: Record<number, string> = {
    0: '周日',
    1: '周一',
    2: '周二',
    3: '周三',
    4: '周四',
    5: '周五',
    6: '周六',
  }
  return weekMap[date.day()] || ''
}

// 解析 TimeSpan 字符串（格式如 "09:00:00" 或 "1.09:00:00"），返回 "HH:mm"
const getTimeSpan = (time: string) => {
  if (!time) return ''
  const parts = String(time).split(':')
  if (parts.length >= 2) {
    let hourPart = parts[0]
    if (hourPart.includes('.')) {
      hourPart = hourPart.split('.').pop() || '0'
    }
    const hour = parseInt(hourPart, 10)
    const minute = parseInt(parts[1], 10)
    return `${hour}:${minute.toString().padStart(2, '0')}`
  }
  return time
}

const handleSearch = () => {
  pagination.page = 1
  fetchOrderList()
}

const handleSearchReset = () => {
  searchFormRef.value?.resetFields()
  startTime.value = []
  payTime.value = []
  sbdTime.value = []
  receiptTime.value = []
  searchForm.ProductName = ''
  searchForm.ProductLPrice = 0
  searchForm.ProductHPrice = 0
  searchForm.StartTime = ''
  searchForm.EndTime = ''
  searchForm.PayStartTime = ''
  searchForm.PayEndTime = ''
  searchForm.SBDTimeStart = ''
  searchForm.SBDTimeEnd = ''
  searchForm.ReceiptTimeStart = ''
  searchForm.ReceiptTimeEnd = ''
  searchForm.ShopID = 0
  searchForm.Status = 0
  searchForm.ReturnStatus = 0
  searchForm.GroupOrderStatus = 0
  searchForm.OwnPayType = 0
  searchForm.OrderNo = ''
  searchForm.OrderTradeNo = ''
  searchForm.Keyword = ''
  searchForm.PromotionType = null
  searchForm.floor = ''
  pagination.page = 1
  fetchOrderList()
}

const handleRefresh = () => {
  fetchOrderList()
}

const handleExportOrder = async () => {
    const params = { ...searchForm }
    if (startTime.value && startTime.value.length === 2) {
      params.StartTime = startTime.value[0]
      params.EndTime = startTime.value[1]
    }
    if (payTime.value && payTime.value.length === 2) {
      params.PayStartTime = payTime.value[0]
      params.PayEndTime = payTime.value[1]
    }
    if (sbdTime.value && sbdTime.value.length === 2) {
      params.SBDTimeStart = sbdTime.value[0]
      params.SBDTimeEnd = sbdTime.value[1]
    }
    if (receiptTime.value && receiptTime.value.length === 2) {
      params.ReceiptTimeStart = receiptTime.value[0]
      params.ReceiptTimeEnd = receiptTime.value[1]
    }
  const res: any = await api.OrderExportAPI(params)
  handlerExportCommon(res)

}

const handleExportAccountStatement = async () => {
    const params = { ...searchForm }
    if (startTime.value && startTime.value.length === 2) {
      params.StartTime = startTime.value[0]
      params.EndTime = startTime.value[1]
    }
    if (payTime.value && payTime.value.length === 2) {
      params.PayStartTime = payTime.value[0]
      params.PayEndTime = payTime.value[1]
    }
    if (sbdTime.value && sbdTime.value.length === 2) {
      params.SBDTimeStart = sbdTime.value[0]
      params.SBDTimeEnd = sbdTime.value[1]
    }
    if (receiptTime.value && receiptTime.value.length === 2) {
      params.ReceiptTimeStart = receiptTime.value[0]
      params.ReceiptTimeEnd = receiptTime.value[1]
    }
  const res: any = await api.OrderExportAccountAPI(params)
  handlerExportCommon(res)

}

const handleExportDaybook = () => {
  exportDaybookVisible.value = true
}

const handleExportDaybookConfirm = async () => {

    const res: any = await api.MallOrderOrderDaybookExportAPI({
      mallid: mallId.value,
      OrderMonth: exportMonth.value
    })
    
    exportDaybookVisible.value = false
    
    handlerExportCommon(res)
}

const handleBatchDelivery = () => {
  // 批量发货逻辑
  // ElMessage.info('批量发货功能待实现')
  router.push({
    name:'ImportExcel-Delivery',
    query:{mallId:store.getters.mallId}
  })
}

const handleGroupOrder = () => {
  // 拼团订单逻辑
  // ElMessage.info('拼团订单功能待实现')
  router.push({
    name:'GroupOrder-Index',
    query:{mallId:store.getters.mallId}
  })
}
const handleGoOrder = (row:any)=>{
  //点击订单编号
  router.push({
    name:'Order-History',
    query:{mallId:store.getters.mallId,orderId:row.orderId}
  })
}

const handleCopyOrderNo = async (row: any) => {
  try {
    await toClipboard(row.orderNo)
    ElMessage.success('订单编号已复制')
  } catch {
    ElMessage.error('复制失败')
  }
}

const handleView = (row: any) => {
  // 查看订单详情逻辑
  ElMessage.info('查看订单详情功能待实现')
  //Order/OrderDetail/1068402?mallID=10365&shopID=1010462
  router.push({
    name:'MallOrder-Detail',
    query:{mallId:store.getters.mallId,orderID:row.ID}
  })
}

const handleSizeChange = (val: any) => {
  pagination.size = val
  fetchOrderList()
}

const handleCurrentChange = (val: any) => {
  pagination.page = val
  fetchOrderList()
}
const handleDetailOrder = (row:any)=>{
  router.push({
    name:'MallOrder-Detail',
    query:{mallId:store.getters.mallId,orderID:row.orderId}
  })
}
onMounted(() => {
  fetchShopOptions()
  fetchOrderList()
})
const goGroupOrderHandler = (row:any)=>{
  console.log(row,'ddddd')
  router.push({
    name:'GroupOrder-Index',
    query:{mallID:store.getters.mallId,groupOrderno:row.groupOrderNo,}
  })
}
</script>

<style scoped lang="scss">
.pagination-wrapper {
  margin-top: 20px;
  display: flex;
  justify-content: flex-end;
}
</style>