<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>查询</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form :model="formData" ref="formData" label-width="150px">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="订单时间：">
                  <el-date-picker
                    v-model="formData.SearchTime"
                    type="daterange"
                    :picker-options="pickerOptions"
                    range-separator="至"
                    start-placeholder="开始日期"
                    end-placeholder="结束日期"
                    value-format="yyyy-MM-dd"
                    style="width: 100%;"
                  >
                  </el-date-picker>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="收款商户：">
                  <div @click="handleSelectShopData">
                    <el-input v-model="shopNames" :readonly="true" placeholder="请选择收款商户" suffix-icon="el-icon-arrow-down"></el-input>
                  </div>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="买单方式：">
                  <el-select v-model="formData.BuyType" placeholder="请选择" clearable style="width: 100%;">
                    <el-option label="线下物料码" value="1"></el-option>
                    <el-option label="猫管家商户码" value="2"></el-option>
                    <el-option label="猫管家指定金额" value="3"></el-option>
                    <el-option label="线上应用入口" value="4"></el-option>
                    <el-option label="POS线下收款" value="5"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="订单号：">
                  <el-input v-model="formData.OrderTradeNo" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="订单状态：">
                  <el-select v-model="formData.PaymentStatus" placeholder="请选择" clearable style="width: 100%;">
                    <el-option label="待支付" value="1"></el-option>
                    <el-option label="交易成功" value="3"></el-option>
                    <el-option label="交易失败" value="4"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="用户手机号：">
                  <el-input v-model="formData.Mobile" clearable></el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="支付机构：">
                  <el-select v-model="formData.PayChannel" placeholder="请选择" clearable style="width: 100%;">
                    <el-option label="支付宝" value="1"></el-option>
                    <el-option label="微信" value="2"></el-option>
                    <el-option label="白条" value="3"></el-option>
                    <el-option label="京东支付" value="4"></el-option>
                    <el-option label="银联" value="5"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="支付渠道订单号：">
                  <el-input v-model="formData.PaymentTradeNo" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="支付状态：">
                  <el-select v-model="formData.PayStatus" placeholder="请选择" clearable style="width: 100%;">
                    <el-option label="未支付" value="1"></el-option>
                    <el-option label="已支付" value="2"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24" v-if="orderRecordList.length">
              <el-col :span="16">
                <el-form-item label="项目优惠使用：">
                  <div>
                    <el-checkbox-group v-model="formData.OrderRecords">
                      <el-checkbox v-for="(item, index) in orderRecordList" :label="item.OrderRecord" :key="index">{{ item.RightName }}</el-checkbox>
                    </el-checkbox-group>
                  </div>
                  <div class="s-detail">订单权益使用符合上述勾选的任意权益即会呈现在搜索结果中</div>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button type="primary" @click="handleSearch">查询</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
      <div class="mg-box-title">
        <h1>买单订单表</h1>
        <div class="act" v-if="isHasEdit">
          <el-button type="primary" @click="gotoSet">退款期限设置</el-button>
        </div>
        <div class="act" v-if="isHasExportEdit">
          <el-button type="primary" @click="exportOrder(1)">Excel导出订单</el-button>
        </div>
        <div class="act" v-if="isHasExportPDF">
          <el-button type="primary" @click="exportOrder(2)">PDF导出订单</el-button>
        </div>
      </div>
      <div class="mg-con-box">
        <el-table v-loading="tableData.loading" :data="tableData.data" max-height="600">
          <el-table-column class-name="column_bg_1" label="订单基本信息">
            <el-table-column class-name="column_lightbg_1" prop="ShopName" label="收款商户" width="150"></el-table-column>
            <el-table-column class-name="column_lightbg_1" prop="ShopID" label="商户ID" width="100"></el-table-column>
            <el-table-column class-name="column_lightbg_1" label="商户说明" width="80">
              <template slot-scope="scope">
                <el-popover placement="top-start" title="商户说明" width="600" trigger="hover" :content="scope.row.Desc">
                  <el-link slot="reference" v-show="scope.row.Desc" type="primary">详情<i class="el-icon-search"></i></el-link>
                </el-popover>
              </template>
            </el-table-column>
            <el-table-column class-name="column_lightbg_1" prop="BuyType" label="买单方式" width="120">
              <template slot-scope="scope">
                <template v-if="scope.row.BuyType == 1">线下物料码</template>
                <template v-else-if="scope.row.BuyType == 2">猫管家商户码</template>
                <template v-else-if="scope.row.BuyType == 3">猫管家指定金额</template>
                <template v-else-if="scope.row.BuyType == 4">线上应用入口</template>
                <template v-else-if="scope.row.BuyType == 5">POS线下收款</template>
              </template>
            </el-table-column>
            <el-table-column class-name="column_lightbg_1" prop="OrderTradeNo" label="订单号" width="230"></el-table-column>
            <el-table-column class-name="column_lightbg_1" prop="CreateTime" label="下单时间" min-width="140"></el-table-column>
            <el-table-column class-name="column_lightbg_1" prop="PaymentOrderStatus" label="订单状态" min-width="100">
              <template slot-scope="scope">
                <template v-if="scope.row.PaymentOrderStatus == 1">待支付</template>
                <template v-else-if="scope.row.PaymentOrderStatus == 3">交易成功</template>
                <template v-else-if="scope.row.PaymentOrderStatus == 4">交易失败</template>
              </template>
            </el-table-column>
          </el-table-column>

          <el-table-column class-name="column_bg_2" label="买单用户信息">
            <el-table-column class-name="column_lightbg_2" label="买单用户ID" min-width="100">
              <template slot-scope="scope">
                <el-link type="primary" v-if="scope.row.UserID" :href="scope.row.UserHref" target="_blank">{{ scope.row.UserID }}</el-link>
              </template>
            </el-table-column>
            <el-table-column class-name="column_lightbg_2" prop="Mobile" label="用户手机号" min-width="120"></el-table-column>
            <el-table-column class-name="column_lightbg_2" label="买单金额" min-width="100">
              <template slot-scope="scope">
                {{ scope.row.PaymentAmount | priceToYuan }}
              </template>
            </el-table-column>
            <el-table-column class-name="column_lightbg_2" label="不参与优惠金额" min-width="110">
              <template slot-scope="scope">
                {{ scope.row.NotPartInDiscountAmount | priceToYuan }}
              </template>
            </el-table-column>
          </el-table-column>

          <el-table-column class-name="column_bg_3" label="优惠信息">
            <el-table-column class-name="column_lightbg_3" label="优惠详情" min-width="200">
              <template slot-scope="scope">
                <el-link v-if="scope.row.TotalFreeAmount > 0" type="primary" @click="showModal(scope.row.OrderID, 'discount')">查看详情</el-link>
              </template>
            </el-table-column>
            <el-table-column class-name="column_lightbg_3" label="总优惠金额" min-width="100">
              <template slot-scope="scope">
                {{ scope.row.TotalFreeAmount | priceToYuan }}
              </template>
            </el-table-column>
            <el-table-column class-name="column_lightbg_3" label="总补差金额" min-width="100">
              <template slot-scope="scope">
                {{ scope.row.TotalAllowanceAmount | priceToYuan }}
              </template>
            </el-table-column>
          </el-table-column>

          <el-table-column class-name="column_bg_4" label="支付信息">
            <el-table-column class-name="column_lightbg_4" label="用户实付金额" min-width="100">
              <template slot-scope="scope">
                {{ scope.row.OrderPrice | priceToYuan }}
              </template>
            </el-table-column>
            <el-table-column class-name="column_lightbg_4" label="商户实收金额" min-width="100">
              <template slot-scope="scope">
                {{ scope.row.ReceiveOrderPrice | priceToYuan }}
              </template>
            </el-table-column>
            <el-table-column class-name="column_lightbg_4" prop="PayTypeName" label="支付机构" min-width="120"></el-table-column>
            <el-table-column class-name="column_lightbg_4" prop="PaymentPlatformTradeNo" label="支付机构订单号" min-width="220"></el-table-column>
            <el-table-column class-name="column_lightbg_4" prop="PayStatusName" label="支付状态" min-width="100"></el-table-column>
            <el-table-column class-name="column_lightbg_4" prop="PayTime" label="支付时间" min-width="140"></el-table-column>
          </el-table-column>

          <el-table-column class-name="column_bg_5" label="退款信息">
            <el-table-column class-name="column_lightbg_5" prop="RefundedCount" label="成功退款笔数" min-width="100">
              <template slot-scope="scope">
                <el-link v-if="scope.row.RefundedCount > 0" type="primary" @click="showModal(scope.row.OrderID, 'refund')"
                  >{{ scope.row.RefundedCount }}笔</el-link
                >
                <span v-else>0笔</span>
              </template>
            </el-table-column>
            <el-table-column class-name="column_lightbg_5" label="成功退款金额（原价）合计" min-width="170">
              <template slot-scope="scope">
                {{ scope.row.RefundedPrice | priceToYuan }}
              </template>
            </el-table-column>
            <el-table-column class-name="column_lightbg_5" label="补差回退金额合计" min-width="120">
              <template slot-scope="scope">
                {{ scope.row.RefundedAllowanceAmount | priceToYuan }}
              </template>
            </el-table-column>
            <el-table-column class-name="column_lightbg_5" label="用户实收退款合计" min-width="200">
              <template slot-scope="scope">
                {{ scope.row.RefundedUserAmount | priceToYuan }}
              </template>
            </el-table-column>
          </el-table-column>
        </el-table>

        <pagination
          v-show="tableData.total > 0"
          :total="tableData.total"
          :page.sync="tableData.pageIndex"
          :limit.sync="tableData.pageSize"
          :autoScroll="false"
          @pagination="paginationFunc"
          :layout="'total, sizes, prev, pager, next'"
        />
      </div>

      <el-drawer title="订单优惠详情" append-to-body :visible.sync="dialogCouponVisible" direction="rtl" size="50%">
        <el-form label-width="0" v-if="orderDetail.DeductionDetailsModel && orderDetail.DeductionDetailsModel.length" style="padding: 0 20px;">
          <el-form-item>
            <el-row :gutter="24">
              <el-col :span="12"><div style="visibility:hidden;">优惠标题</div></el-col>
              <el-col :span="3">
                优惠金额
              </el-col>
              <el-col :span="3">
                商户承担金额
              </el-col>
              <el-col :span="3">
                补差金额
              </el-col>
              <el-col :span="3">
                核销结果
              </el-col>
            </el-row>
          </el-form-item>
          <el-row :gutter="24" style="line-height: 2.5;background: #F2F2F2;overflow: hidden;">
            <el-col>项目优惠</el-col>
            <el-row :gutter="24">
              <el-col
                :offset="2"
                v-for="(item, index) in orderDetail.DeductionDetailsModel"
                :key="index"
                :style="{ background: '#D7D7D7', 'margin-top': index > 0 ? '10px' : '0' }"
              >
                <el-row :gutter="24">
                  <el-col :span="10">
                    {{ item.RightsName }}
                  </el-col>
                  <el-col :span="3">
                    {{ item.AmountOffset | priceToYuan }}
                  </el-col>
                  <el-col :span="3">
                    {{ (item.AmountOffset - item.AllowanceAmountOffset) | priceToYuan }}
                  </el-col>
                  <el-col :span="3">
                    {{ item.AllowanceAmountOffset | priceToYuan }}
                  </el-col>
                  <el-col :span="3" v-if="item.VerifyStatus == 3">
                    核销成功
                  </el-col>
                  <el-col :span="3" v-else-if="item.VerifyStatus == 7">
                    核销失败
                  </el-col>
                </el-row>
                <el-row :gutter="24">
                  <el-col :offset="2" style="background: #7F7F7F;">
                    <el-row :gutter="24" v-for="(item2, index2) in item.DeductionItemDetailListModel" :key="index2">
                      <el-col :span="8">
                        {{ item2.RightsName || '未命名券' }}
                      </el-col>
                      <el-col :span="3">
                        {{ item2.AmountOffset | priceToYuan }}
                      </el-col>
                      <el-col :span="3">
                        {{ (item2.AmountOffset - item2.AllowanceAmountOffset) | priceToYuan }}
                      </el-col>
                      <el-col :span="3">
                        {{ item2.AllowanceAmountOffset | priceToYuan }}
                      </el-col>
                      <el-col :span="3"> </el-col>
                    </el-row>
                  </el-col>
                </el-row>
              </el-col>
            </el-row>
          </el-row>
          <el-divider></el-divider>
          <el-row :gutter="24" style="font-size: 16px;">
            <el-col :span="12">总计</el-col>
            <el-col :span="3" style="font-weight: bold;">
              {{ orderDetail.TotalFreeAmount | priceToYuan }}
            </el-col>
            <el-col :span="3" style="font-weight: bold;">
              {{ orderDetail.ShopTotalAllowanceAmount | priceToYuan }}
            </el-col>
            <el-col :span="3" style="font-weight: bold;">
              {{ orderDetail.TotalAllowanceAmount | priceToYuan }}
            </el-col>
            <el-col :span="3" v-if="orderDetail.VerifyStatus == 3">核销成功 </el-col>
            <el-col :span="3" v-else-if="orderDetail.VerifyStatus == 7">核销失败</el-col>
          </el-row>
          <el-row :gutter="24">
            <el-col :span="10" :offset="14" style="text-align: right;font-size: 16px;margin-top: 20px;">
              优惠退回状态：{{ orderDetail.RollbackSuccess ? '已退回' : '未退回' }}
            </el-col>
          </el-row>
        </el-form>
      </el-drawer>

      <el-drawer title="退款订单详情" :visible.sync="dialogRefundVisible" size="50%">
        <div style="padding: 0 20px;">
          <el-form label-width="200px">
            <el-row :gutter="24">
              <el-col :span="12">
                <el-form-item label="成功退款笔数：">{{ orderDetail.RefundedCount }}笔</el-form-item>
              </el-col>
              <el-col :span="12">
                <el-form-item label="成功退款金额（原价）合计：">{{ orderDetail.RefundedPrice | priceToYuan }}</el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="12">
                <el-form-item label="补差回退金额合计：">{{ orderDetail.RefundedAllowanceAmount | priceToYuan }}</el-form-item>
              </el-col>
              <el-col :span="12">
                <el-form-item label="用户实收退款合计：">{{ orderDetail.RefundedUserAmount | priceToYuan }}</el-form-item>
              </el-col>
            </el-row>
          </el-form>
          <el-form label-width="150px">
            <div v-for="(item, index) in orderDetail.RefundOrderModelList" :key="index">
              <el-form-item style="background: #F2F2F2;" :label="'退款订单' + (orderDetail.RefundOrderModelList.length - index)" v-if="item.RefundStatus == 4">
                <div>退款成功</div>
                <div style="background: #D7D7D7;">
                  <el-row :gutter="24">
                    <el-col :span="12">
                      <el-form-item label="退款金额（原价）">{{ item.RefundPrice | priceToYuan }}</el-form-item>
                    </el-col>
                    <el-col :span="12">
                      <el-form-item label="退款金额所属">{{ item.Type == 0 ? '参与优惠部分' : item.Type == 1 ? '不参与优惠部分' : '' }}</el-form-item>
                    </el-col>
                  </el-row>
                  <el-row :gutter="24">
                    <el-col :span="12">
                      <el-form-item label="商户实收款退款">{{ item.RefundedReceiveOrderPrice | priceToYuan }}</el-form-item>
                    </el-col>
                    <el-col :span="12">
                      <el-form-item label="补差回退金额">{{ item.RefundAllowanceAmount | priceToYuan }}</el-form-item>
                    </el-col>
                  </el-row>
                  <el-row :gutter="24">
                    <el-col :span="12">
                      <el-form-item label="用户实收退款">{{ item.RefundedUserAmount | priceToYuan }}</el-form-item>
                    </el-col>
                  </el-row>
                  <el-row :gutter="24">
                    <el-col :span="12">
                      <el-form-item label="退款人">{{ item.RefundApplyName }}</el-form-item>
                    </el-col>
                    <el-col :span="12">
                      <el-form-item label="退款时间">{{ item.UpdateTime }}</el-form-item>
                    </el-col>
                  </el-row>
                  <el-row :gutter="24">
                    <el-col :span="24">
                      <el-form-item label="退款备注">{{ item.RefundApplyMemo }}</el-form-item>
                    </el-col>
                  </el-row>
                </div>
              </el-form-item>
            </div>
          </el-form>
        </div>
      </el-drawer>

      <select-shop ref="selectShopRef" @select-info="getSelectShop" :data="formData.ShopIDList" :mid="mallId" showClear></select-shop>
    </div>
  </div>
</template>

<script>
import Pagination from '@/components/Pagination'
import SelectShop from '@/components/SelectShop'
import common from '@/utils/common'
import { getOrderList, getOrderInfo, getDiscountSet, getRoleOfRefundPeriodSetting, orderExport, orderExportPDF } from '@/api/pay'
import config from '@/utils/config'

export default {
  components: {
    Pagination,
    SelectShop,
  },
  data() {
    return {
      mallId: 0,
      pickerOptions: {
        shortcuts: [
          {
            text: '昨天',
            onClick(picker) {
              const end = new Date()
              const start = new Date()
              start.setTime(start.getTime() - 3600 * 1000 * 24 * 1)
              picker.$emit('pick', [start, end])
            },
          },
          {
            text: '今天',
            onClick(picker) {
              const end = new Date()
              const start = new Date()
              picker.$emit('pick', [start, end])
            },
          },
          {
            text: '最近一周',
            onClick(picker) {
              const end = new Date()
              const start = new Date()
              start.setTime(start.getTime() - 3600 * 1000 * 24 * 7)
              picker.$emit('pick', [start, end])
            },
          },
          {
            text: '最近一个月',
            onClick(picker) {
              const end = new Date()
              const start = new Date()
              start.setTime(start.getTime() - 3600 * 1000 * 24 * 30)
              picker.$emit('pick', [start, end])
            },
          },
          {
            text: '最近三个月',
            onClick(picker) {
              const end = new Date()
              const start = new Date()
              start.setTime(start.getTime() - 3600 * 1000 * 24 * 90)
              picker.$emit('pick', [start, end])
            },
          },
        ],
      },
      formData: {
        Mobile: '',
        BuyType: '',
        OrderTradeNo: '',
        PaymentStatus: '',
        PayChannel: '',
        PaymentTradeNo: '',
        PayStatus: '',
        SearchTime: [],
        ShopIDList: [],
        OrderRecords: [],
      },
      tableData: {
        loading: true,
        data: [],
        pageIndex: 1,
        pageSize: 15,
        total: 0,
      },
      dialogCouponVisible: false,
      dialogRefundVisible: false,
      dialogDescVisible: false,
      orderDetail: {},
      orderRecordList: [],
      shopNames: '',
      isHasEdit: false,
      isHasExportEdit: false,
      isHasExportPDF: false,
    }
  },
  filters: {
    priceToYuan: v => {
      return common.priceToYuan(v)
    },
  },
  created() {
    let { mallID, MallID, PaymentOrderTradeNo, paymentordertradeNo } = this.$route.query
    this.mallId = mallID || MallID
    this.formData.OrderTradeNo = PaymentOrderTradeNo || paymentordertradeNo || ''
    const end = new Date()
    const start = new Date()
    start.setTime(start.getTime() - 3600 * 1000 * 24 * 7)
    this.formData.SearchTime = [common.dateFormat(start, 'yyyy-MM-dd'), common.dateFormat(end, 'yyyy-MM-dd')]
    this.getRole()
    this.getDiscountSet()
    this.getOrderList()
  },
  methods: {
    async getRole() {
      let res = await getRoleOfRefundPeriodSetting({})
      if (res.m == 1) {
        this.isHasEdit = res.d.IsHasEdit
        this.isHasExportEdit = res.d.IsHasExportEdit
        this.isHasExportPDF = res.d.IsHasExportPDF
      }
    },
    gotoSet() {
      this.$router.push({ name: 'refundPeriodSetting', query: { mallID: this.$route.query.mallID } })
    },
    async exportOrder(type) {
      let startTime = ''
      let endTime = ''
      let { mallId } = this
      let { SearchTime, ...params } = this.formData
      if (SearchTime && SearchTime.length) {
        startTime = SearchTime[0]
        endTime = SearchTime[1]
      }
      let queryTypeParams = {}
      if (type === 2) {
        queryTypeParams.exportType = type
      }
      let { pageIndex, pageSize } = this.tableData

      let res = {}
      let queryData = {
        LastID: pageIndex,
        Count: pageSize,
        MallID: mallId,
        StartTime: startTime,
        EndTime: endTime,
        ...params,
        ...queryTypeParams,
      }
      if (type === 1) {
        res = await orderExport(queryData)
      } else {
        res = await orderExportPDF(queryData)
      }

      if (res.m == 1) {
        location.href = `${config.mpBase}/a/home/export/mlist?mallID=${this.mallId}&groupID=6`
      }
    },
    getSelectShop(e) {
      this.formData.ShopIDList = e.map(item => item.ID)
      this.shopNames = e.map(item => item.Name).join(';')
    },
    handleSelectShopData() {
      this.$refs.selectShopRef.show()
    },
    async getDiscountSet() {
      let res = await getDiscountSet({ MallID: this.mallId })
      if (res.m == 1) {
        if (res.d) {
          this.orderRecordList = res.d.List || []
        }
      }
    },
    async getOrderList() {
      let startTime = ''
      let endTime = ''
      let { mallId } = this
      let { SearchTime, ...params } = this.formData
      if (SearchTime && SearchTime.length) {
        startTime = SearchTime[0]
        endTime = SearchTime[1]
      }
      let { pageIndex, pageSize } = this.tableData
      let res = await getOrderList({
        LastID: pageIndex,
        Count: pageSize,
        MallID: mallId,
        StartTime: startTime,
        EndTime: endTime,
        ...params,
      })

      if (res.m == 1) {
        let result = res.d
        result.List.forEach(item => {
          item.UserHref = `${config.user}/Member/UserList?mallID=${item.MallID}&groupID=1&uid=${item.UserID}`
        })
        this.tableData.data = result.List
        this.tableData.total = result.Count
        this.tableData.loading = false
      }
    },
    async getOrderInfo(orderid) {
      let res = await getOrderInfo({
        OrderID: orderid,
      })
      if (res.m == 1) {
        this.orderDetail = res.d
      }
    },
    paginationFunc(e) {
      let { page, limit } = e
      this.getData(page, limit)
    },
    handleSearch() {
      this.tableData.total = 0
      this.getData(1, 15)
    },
    getData(pageIndex, pageSize) {
      this.tableData.loading = true
      this.tableData.pageIndex = pageIndex
      this.tableData.pageSize = pageSize
      this.getOrderList()
    },
    showModal(orderid, type) {
      this.getOrderInfo(orderid)
      if (type == 'refund') {
        this.dialogRefundVisible = !this.dialogRefundVisible
      } else if (type == 'discount') {
        this.dialogCouponVisible = !this.dialogCouponVisible
      }
    },
  },
}
</script>

<style lang="scss" scoped>
::v-deep :focus {
  outline: 0;
}
::v-deep .el-table__body-wrapper::-webkit-scrollbar {
  height: 12px;
  width: 12px;
}
::v-deep .el-table th,
::v-deep .el-table td {
  border-right: 0;
}
::v-deep .el-drawer {
  overflow-y: auto;
}
</style>

<style lang="scss">
@each $i, $color1, $color2 in (1, #8ccdfb, #e6f7ff), (2, #95de64, #d9f7be), (3, #ffc069, #ffe7ba), (4, #5dd8d0, #b5f5ec), (5, #c3ced9, #f5f5f5) {
  th.column_bg_#{$i} {
    background: #{$color1} !important;
    color: #fff !important;
  }
  th.column_lightbg_#{$i} {
    background: #{$color2} !important;
  }
}
</style>
