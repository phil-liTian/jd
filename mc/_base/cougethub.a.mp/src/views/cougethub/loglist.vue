<template>
  <div class="page-main">
    <pageHead name="券领取记录列表"></pageHead>
    <el-form
      ref="form"
      class="search-form"
      size="large"
      label-width="170px"
      :model="formData"
    >
      <el-row>
        <el-col :span="8">
          <el-form-item label="用户ID" prop="userID">
            <el-input v-model="formData.userID" placeholder="请输入" maxlength="32" clearable></el-input>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="用户名" prop="userName">
            <el-input v-model="formData.userName" placeholder="请输入" maxlength="32" clearable></el-input>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="手机号" prop="mobile">
            <el-input v-model="formData.mobile" placeholder="请输入" maxlength="32" clearable></el-input>
          </el-form-item>
        </el-col>
      </el-row>
      <el-row>
        <el-col :span="8">
          <el-form-item label="发券状态" prop="orderSendStatus">
            <el-select 
              v-model="formData.orderSendStatus" 
              placeholder="请选择" 
              clearable
            >
              <el-option 
                v-for="(item, index) in statusOptions" 
                :key="index" 
                :label="item.label"
                :value="item.value"
              ></el-option>
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="16">
          <el-form-item label="领取时间" prop="receiveTime" class="large_content">
            <el-date-picker
              v-model="time"
              type="daterange"
              style="width: 100%"
              range-separator="至"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              value-format="yyyy-MM-dd HH:mm:ss"
              :default-time="['00:00:00', '23:59:59']"
              @change="changeTime">
            </el-date-picker>
          </el-form-item>
        </el-col>
      </el-row>
      <el-row>
        <el-col :span="16">
          <el-form-item label="发券时间" prop="sendTime" class="large_content">
            <el-date-picker
              v-model="sendTime"
              type="daterange"
              style="width: 100%"
              range-separator="至"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              value-format="yyyy-MM-dd HH:mm:ss"
              :default-time="['00:00:00', '23:59:59']"
              @change="changeSendTime">
            </el-date-picker>
          </el-form-item>
        </el-col>
      </el-row>
      <el-row>
        <el-col :span="8">
          <el-form-item label="" prop="">
            <el-button round size="small" icon="el-icon-search" @click="getList()">搜索</el-button>
            <el-button type="text" size="small" class="cz" @click="clearForm()">重置</el-button>
          </el-form-item>
        </el-col>
      </el-row>
    </el-form>
    <div class="btns-main">
      <el-button 
        type="primary" 
        plain 
        size="small" 
        icon="el-icon-refresh"
        @click="getList()"
      >刷新</el-button>
    </div>
    <div class="page-body">
      <div class="pg-result-box hasloading">
        <LoadingArea v-show="table.loading" />
        <transition name="fade">
          <el-table
            v-if="table.data && table.data.length"
            :data="table.data"
            ref="multipleTable"
            class="list-table"
            stripe
          >
            <!-- <el-table-column prop="deliveryType" label="发放方" width="80">
              <template slot-scope="{row}">
                <span>{{ getDeliveryType(row.deliveryType) }}</span>
              </template>
            </el-table-column> -->
            <el-table-column prop="deliveryName" label="发放方名称" min-width="180"></el-table-column>
            <el-table-column prop="cvrType" label="券类型" width="80">
              <template slot-scope="{row}">
                <span>{{ getCvrType(row.cvrType) }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="cvrNo" label="券编号" width="180">
              <template slot-scope="{row}">
                <el-link type="primary" @click="goCouponDetails(row)" target="_blank">{{ row.cvrNo }}</el-link>
              </template>
            </el-table-column>
            <el-table-column prop="cvrName" label="券名称" width="120"></el-table-column>
            <el-table-column prop="userId" label="用户ID" width="120"></el-table-column>
            <el-table-column prop="userName" label="用户名" width="120"></el-table-column>
            <el-table-column prop="mobile" label="手机号" width="120"></el-table-column>
            <el-table-column prop="receiveTime" label="领取时间" width="160">
              <template slot-scope="{row}">
                <span>{{ row.receiveTime || `-- --` }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="sendTime" label="发券时间" width="160">
              <template slot-scope="{row}">
                <span>{{ row.sendTime || `-- --` }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="count" label="数量" width="80"></el-table-column>
            <el-table-column prop="orderSendStatus" label="发券状态" width="100">
              <template slot-scope="{row}">
                <span :class="getStatusClass(row.orderSendStatus)">{{ getStatusName(row.orderSendStatus) }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="note" label="备注" min-width="160"></el-table-column>
          </el-table>
        </transition>
        <EmptyArea v-show="!table.loading && !table.data.length" />
      </div>
    </div>
    <div class="pg-pagination-box">
      <pagination
        v-show="table.total > 0"
        :total="table.total"
        :page.sync="pageIndex"
        :limit.sync="pageSize"
        @pagination="pagination"
      />
    </div>
  </div>
</template>

<script>
import tableForm from "./components/tableForm"
import { getOrderList } from "@/api/index.js"
import config from '@/utils/config'
export default {
  name: 'loglist',
  components: {
    tableForm
  },
  data() {
    return {
      time: '',
      sendTime: '',
      formData: {
        userID: '',
        userName: '',
        mobile: '',
        orderSendStatus: '',
        receiveTimeStart: '',
        receiveTimeEnd: '',
        sendTimeStart: '',
        sendTimeEnd: ''
      },
      deliveryTypeOptions: [
        { label: '全部', value: 0, type: 'danger' },
        { label: '商户', value: 1, type: 'info' },
        { label: '项目', value: 2, type: 'success' }
      ],
      statusOptions: [
        { label: '全部', value: 0, type: '' },
        { label: '领取中', value: 1, type: '' },
        { label: '领取成功', value: 2, type: 'success' },
        { label: '领取失败', value: 3, type: 'error' }
      ],
      cvrTypeOptions: [
        { label: '代金券', value: 1 },
        { label: '折扣券', value: 2 },
        { label: '兑换券', value: 3 },
        { label: '优惠券', value: 4 },
        { label: '停车券', value: 5 },
        { label: '团购券', value: 6 },
        { label: '入场券', value: 7 },
      ],
      table: {
        data: [],
        loading: false,
        total: 0
      },
      pageIndex: 1,
      pageSize: 10,
    }
  },
  created() {
    this.getList()
  },
  methods: {
    changeTime(val) {
      if(val && val.length) {
        this.formData.receiveTimeStart = val[0]
        this.formData.receiveTimeEnd = val[1]
      }else {
        this.formData.receiveTimeStart = ''
        this.formData.receiveTimeEnd = ''
      }
    },
    changeSendTime(val) {
      if(val && val.length) {
        this.formData.sendTimeStart = val[0]
        this.formData.sendTimeEnd = val[1]
      }else {
        this.formData.sendTimeStart = ''
        this.formData.sendTimeEnd = ''
      }
    },
    clearForm() {
      this.formData = this.$options.data().formData
      this.time = ''
      this.sendTime = ''
    },
    pagination(val) {
      this.pageSize = val.limit;
      this.pageIndex = val.page;
      this.getList();
    },
    getList() {
      let _data = {
        ...this.formData,
        pageIndex: this.pageIndex,
        pageSize: this.pageSize,
        mallId: this.$store.getters.mallId
      }
      if(this.$route.query.ruleId) {
        _data.ruleId = this.$route.query.ruleId
      }
      this.table.loading = true
      getOrderList(_data).then(res => {
        this.table.loading = false
        if(res.bizCode == 1 && res.data && res.data.data) {
          this.table.data = res.data.data
          this.table.total = res.data.totalCount
        }else {
          this.table.data = []
          this.table.total = 0
          this.$message.error(res.msg)
        }
      }).catch(err => {
        this.table.loading = false
      })
    },
    getStatusName(val) {
      let obj = this.statusOptions.find(f => f.value == val)
      if(obj) return obj.label
      return ''
    },
    getStatusClass(val) {
      let obj = this.statusOptions.find(f => f.value == val)
      if(obj) return 'color_'+obj.type
      return ''
    },
    getCvrType(val) {
      let obj = this.cvrTypeOptions.find(f => f.value == val)
      if(obj) return obj.label
      return ''
    },
    getDeliveryType(val) {
      let obj = this.deliveryTypeOptions.find(f => f.value == val)
      if(obj) return obj.label
      return ''
    },
    goCouponDetails(row){
      window.open(`${config.couponMp}/GroupCouponInfo/VoucherDetailsList?mgroupID=2801&appId=9&ruleNo=${row.cvrNo}`,'_blank')
    }
  }
}
</script>

<style lang="scss" scoped>
  .cur-icon {
    cursor: pointer;
    margin-left: 8px;
    font-size: 16px;
  }
  span.color_success {
    color: #67C23A;
  }
  span.color_error {
    color: #F56C6C;
  }
</style>