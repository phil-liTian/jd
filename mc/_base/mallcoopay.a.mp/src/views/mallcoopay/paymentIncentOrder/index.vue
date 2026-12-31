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
                <el-form-item label="买单订单号：">
                  <el-input v-model="formData.PaymentOrderTradeNo" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="付款中心订单号：">
                  <el-input v-model="formData.TransferOrderTradeNo" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="店员账号：">
                  <el-input v-model="formData.MPAccountName" clearable></el-input>
                </el-form-item>
              </el-col>
            </el-row>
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
                <el-form-item label="所属商户：">
                  <div @click="handleSelectShopData">
                    <el-input v-model="shopNames" :readonly="true" placeholder="请选择商户" suffix-icon="el-icon-arrow-down"></el-input>
                  </div>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="激励单状态：">
                  <el-select v-model="formData.PIAStatusShow" placeholder="请选择" clearable style="width: 100%;">
                    <el-option label="冻结中" value="1"></el-option>
                    <el-option label="待提现" value="2"></el-option>
                    <el-option label="已提现" value="3"></el-option>
                    <el-option label="已取消" value="4"></el-option>
                    <el-option label="手动取消" value="5"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
    
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="成功提现订单号：">
                  <el-input v-model="formData.PaymentTradeNo" clearable></el-input>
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
        <h1>店员收款激励单</h1>
        <div class="act" v-if="isHasEdit">
          <el-button type="primary" @click="gotoSet">激励政策配置</el-button>
        </div>
      </div>

      <div class="mg-con-box">
        <el-table v-loading="tableData.loading" :data="tableData.data" style="width: 100%">
          <el-table-column prop="PaymentIncentNodeDesc" label="激励节点" width="140"></el-table-column>
          <el-table-column prop="PaymentOrderTradeNo" label="买单订单号" width="300">
            <template slot-scope="scope">
              <el-link type="primary" v-if="scope.row.PaymentOrderTradeNo" :href="scope.row.PaymentOrderTradeNoHref" target="_blank">{{
                scope.row.PaymentOrderTradeNo
              }}</el-link>
            </template>
          </el-table-column>
          <el-table-column prop="TransferOrderTradeNo" label="付款中心订单号" width="300">
            <template slot-scope="scope">
              <el-link type="primary" v-if="scope.row.TransferOrderTradeNo" :href="scope.row.TransferOrderTradeNoHref" target="_blank">{{
                scope.row.TransferOrderTradeNo
              }}</el-link>
            </template>
          </el-table-column>
          <el-table-column prop="MPAccountName" label="店员账号" width="120"></el-table-column>
          <el-table-column prop="ShopName" label="所属商户" width="300"></el-table-column>
          <el-table-column prop="IncentAmountShow" show-overflow-tooltip label="激励金金额" width="120"></el-table-column>
          <el-table-column prop="CreateTime" show-overflow-tooltip label="激励单生成时间" width="140"></el-table-column>
          <el-table-column prop="UnFreezeTime" show-overflow-tooltip label="激励单解冻时间" width="140"></el-table-column>
          <el-table-column prop="PIAStatusDesc" show-overflow-tooltip label="激励单状态" width="120"></el-table-column>
          <el-table-column prop="Memo" show-overflow-tooltip label="激励单取消原因" width="300" min-width="300"></el-table-column>
          <el-table-column prop="CashOutOrderNo" show-overflow-tooltip label="成功提现单号" width="300">
            <template slot-scope="scope">
              <el-link type="primary" v-if="scope.row.CashOutOrderNo" :href="scope.row.CashOutOrderNoHref" target="_blank">{{
                scope.row.CashOutOrderNo
              }}</el-link>
            </template>
          </el-table-column>
          <el-table-column prop="CashOutUser" show-overflow-tooltip label="提现人姓名" width="120"></el-table-column>
          <el-table-column prop="CashOutTime" show-overflow-tooltip label="提现完成时间" width="140"></el-table-column>
          <el-table-column fixed="right" label="操作" min-width="100">
            <template v-if="isHasEdit && scope.row.PIAStatus == 1" slot-scope="scope">
              <el-link type="primary" @click="showModal(scope.row)">取消激励单</el-link>
            </template>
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

      <el-dialog title="取消激励单" :visible.sync="dialogCancelVisible" width="550px">
        <div style="margin-bottom:20px;"><span style="color:red;">取消操作不可撤回，</span>是否确认取消该激励单？</div>
        <div>
          <div style="margin-bottom:8px;">取消原因（150字内）</div>
          <div>
            <el-form>
              <el-form-item label=" ">
                <el-input style="width:400px" type="textarea" rows="8" placeholder="请输入取消原因" v-model="Desc" maxlength="150" show-word-limit> </el-input>
              </el-form-item>
            </el-form>
          </div>
        </div>
        <span slot="footer" class="dialog-footer">
          <el-button @click="handleCancelEdit">取 消</el-button>
          <el-button type="primary" @click="handleConfirmEdit">确 定</el-button>
        </span>
      </el-dialog>

      <select-shop ref="selectShopRef" @select-info="getSelectShop" :data="formData.ShopIDList" :mid="mallId" showClear></select-shop>
    </div>
  </div>
</template>

<script>
import Pagination from '@/components/Pagination'
import SelectShop from '@/components/SelectShop'
import common from '@/utils/common'
import { getIncentOrderList, getRoleOfIncentConfig, cancelIncentOrder } from '@/api/pay'
import config from '@/utils/config'

export default {
  components: {
    Pagination,
    SelectShop,
  },
  data() {
    return {
      mallId: 0,
      dialogCancelVisible: false,
      Desc: '',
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
        PIAStatusShow: '',
        PIAStatus: 0,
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
      shopNames: '',
      isHasEdit: false,
      curItem: {},
    }
  },
  filters: {
    priceToYuan: v => {
      return common.priceToYuan(v)
    },
  },
  created() {
    let { mallID, MallID } = this.$route.query
    this.mallId = mallID || MallID
    const end = new Date()
    const start = new Date()
    start.setTime(start.getTime() - 3600 * 1000 * 24 * 7)
    this.formData.SearchTime = [common.dateFormat(start, 'yyyy-MM-dd'), common.dateFormat(end, 'yyyy-MM-dd')]
    this.getRole()
    this.getOrderList()
  },
  methods: {
    async getRole() {
      let res = await getRoleOfIncentConfig({})
      this.isHasEdit = res.m == 1 && res.d && res.d.IsHasEdit
    },
    gotoSet(e) {
      this.$router.push({ name: 'incentSetting', query: { mallID: this.$route.query.mallID } })
    },
    getSelectShop(e) {
      this.formData.ShopIDList = e.map(item => item.ID)
      this.shopNames = e.map(item => item.Name).join(';')
    },
    handleSelectShopData() {
      this.$refs.selectShopRef.show()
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
      this.formData.PIAStatus = this.formData.PIAStatusShow == '' ? 0 : this.formData.PIAStatusShow
      let res = await getIncentOrderList({
        PageIndex: pageIndex,
        PageSize: pageSize,
        MallID: mallId,
        PaymentOrderTradeNo: this.formData.PaymentOrderTradeNo,
        TransferOrderTradeNo: this.formData.TransferOrderTradeNo,
        MPAccountName: this.formData.MPAccountName,
        PaymentTradeNo: this.formData.PaymentTradeNo,
        StartTime: startTime,
        EndTime: endTime,
        ShopIDList: this.formData.ShopIDList,
        PIAStatus: this.formData.PIAStatus,
      })

      if (res.m == 1) {
        let result = res.d
        if (!!result) {
          result.list.forEach(item => {
            item.IncentAmountShow = common.signFigures(item.IncentAmount / 100)
            item.PaymentOrderTradeNoHref = `${config.mpBase}/a/mallcoopay/payOrderList?mallID=${mallId}&groupID=6&PaymentOrderTradeNo=${
              item.PaymentOrderTradeNo
            }`
            item.TransferOrderTradeNoHref = `${config.transfer}/Order/TransferOrderList?mallID=${mallId}&groupID=3&TranferOrderId=${
              item.TransferOrderTradeNo
            }`
            item.CashOutOrderNoHref = `${config.transfer}/Order/WithdrawOrderList?mallID=${mallId}&groupID=3&WithdrawOrderId=${
              item.CashOutOrderNo
            }`
          })
          this.tableData.data = result.list
          this.tableData.total = result.Count
        } else {
          this.tableData.data = []
          this.tableData.total = 0
        }
        this.tableData.loading = false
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
    handleConfirmEdit(e) {
      if (this.Desc.length == 0 || this.Desc.length > 150) {
        this.$message.error('取消原因不能为空且在150字以内')
        return
      }
      this.cancelOprate()
    },
    handleCancelEdit(e) {
      this.dialogCancelVisible = !this.dialogCancelVisible
    },
    showModal(item) {
      console.log('item', item)
      this.curItem = item
      this.dialogCancelVisible = !this.dialogCancelVisible
      this.Desc = ''
    },
    async cancelOprate() {
      let res = await cancelIncentOrder({
        MallID: this.mallId,
        PaymentOrderTradeNo: this.curItem.PaymentOrderTradeNo,
        Memo: this.Desc,
      })

      if (res.m == 1) {
        this.dialogCancelVisible = false
        this.$message.success('取消成功')
        this.getOrderList()
        // setTimeout(() => {
        //   this.$router.go(0)
        // }, 1500)
      } else {
        this.dialogCancelVisible = false
        this.$message.error(res.e || '取消异常，刷新后重试')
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
