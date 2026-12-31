<template>
  <div class="page-main">
    <pageHead name="券领取记录列表"></pageHead>
    <el-form ref="form" class="search-form" size="large" label-width="170px" :model="formData">
      <el-row>
        <el-col :span="8">
          <el-form-item label="支付宝UID" prop="thirdUId">
            <el-input v-model="formData.thirdUId" placeholder="请输入" maxlength="32" clearable></el-input>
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
          <el-form-item label="券状态" prop="receiveState">
            <el-select v-model="formData.receiveState" placeholder="请选择" clearable>
              <el-option v-for="(item, index) in statusOptions" :key="index" :label="item.label" :value="item.value"></el-option>
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="发券时间" prop="receiveTime" class="large_content">
            <el-date-picker
              v-model="formData.receiveTime"
              type="daterange"
              style="width: 100%"
              range-separator="至"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              value-format="yyyy-MM-dd HH:mm:ss"
              :default-time="['00:00:00', '23:59:59']"
              @change="changeTime($event, ['receiveStartTime', 'receiveEndTime'])"
            >
            </el-date-picker>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="活动 ID" prop="thirdId">
            <el-input v-model="formData.thirdId" placeholder="请输入" maxlength="32" clearable></el-input>
          </el-form-item>
        </el-col>
      </el-row>
      <el-row>
        <el-col :span="8">
          <el-form-item label="核销时间" prop="useTime" class="large_content">
            <el-date-picker
              v-model="formData.useTime"
              type="daterange"
              style="width: 100%"
              range-separator="至"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              value-format="yyyy-MM-dd HH:mm:ss"
              :default-time="['00:00:00', '23:59:59']"
              @change="changeTime($event, ['useStartTime','useEndTime'])"
            >
            </el-date-picker>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="活动 名称" prop="activityName">
            <el-input v-model="formData.activityName" placeholder="请输入" maxlength="32" clearable></el-input>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="核销状态" prop="useState">
            <el-select v-model="formData.useState" placeholder="请选择" clearable>
              <el-option v-for="(item, index) in verifyStatus" :key="index" :label="item.label" :value="item.value"></el-option>
            </el-select>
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
      <el-button type="primary" plain size="small" icon="el-icon-refresh" @click="getList()">刷新</el-button>
    </div>
    <div class="page-body">
      <div class="pg-result-box hasloading">
        <LoadingArea v-show="table.loading" />
        <transition name="fade">
          <el-table v-if="table.data && table.data.length" :data="table.data" ref="multipleTable" class="list-table" stripe>
            <el-table-column prop="deliveryType" label="发放方" width="80">
              <template slot-scope="{ row }">
                <span>{{ getDeliveryType(row.deliveryType) }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="deliveryName" label="发放方名称" min-width="200"></el-table-column>
            <el-table-column prop="type" label="券类型" width="80">
              <template slot-scope="{ row }">
                <span>{{ getCvrType(row.type) }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="thirdId" label="活动 ID" width="200"></el-table-column>
            <el-table-column prop="activityName" label="活动名称" width="120"></el-table-column>
            <el-table-column prop="thirdUId" label="支付宝 UID" width="180"></el-table-column>
            <el-table-column prop="userName" label="用户名" width="120"></el-table-column>
            <el-table-column prop="mobile" label="手机号" width="120"></el-table-column>
            <el-table-column prop="receiveTime" label="发券时间" width="160">
              <template slot-scope="{ row }">
                <span>{{ row.receiveTime || `-- --` }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="useTime" label="核销时间" width="160">
              <template slot-scope="{ row }">
                <span>{{ row.useTime || `-- --` }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="couponCode" label="券码" width="150"></el-table-column>
            <el-table-column prop="count" label="数量" width="80"></el-table-column>
            <el-table-column prop="receiveState" label="券状态" width="100">
              <template slot-scope="{ row }">
                <span :class="getStatusClass(row.receiveState)">{{ getStatusName(row.receiveState) }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="useState" label="核销状态" width="160">
              <template slot-scope="{ row }">
                <span :class="verifyStatus.find(item => item.value == row.useState).type">{{
                  verifyStatus.find(item => item.value == row.useState).label
                }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="useType" label="核销方" min-width="160">
              <template slot-scope="{ row }">
                <span>{{ getDeliveryType(row.useType) }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="useName" label="核销人" min-width="160"></el-table-column>
            <el-table-column prop="desc" label="备注" min-width="160"></el-table-column>
          </el-table>
        </transition>
        <EmptyArea v-show="!table.loading && !table.data.length" />
      </div>
    </div>
    <div class="pg-pagination-box">
      <pagination v-show="table.total > 0" :total="table.total" :page.sync="pageIndex" :limit.sync="pageSize" @pagination="pagination" />
    </div>
  </div>
</template>

<script>
import { getOrderListApi } from '@/api/alicoupon.js'
export default {
  name: 'loglist',
  components: {},
  data() {
    return {
      time: '',
      sendTime: '',
      formData: {
        mallId: '',
        activityName: '',
        mobile: '',
        pageIndex: 1,
        pageSize: 10,
        receiveTime: '',
        receiveEndTime: '',
        receiveStartTime: '',
        receiveState: '',
        thirdId: '',
        thirdUId: '',
        useTime: '',
        useEndTime: '',
        useStartTime: '',
        useState: '',
        userName: '',
      },
      deliveryTypeOptions: [
        { label: '全部', value: 0, type: 'danger' },
        { label: '商户', value: 1, type: 'info' },
        { label: '商场', value: 2, type: 'success' },
      ],
      statusOptions: [
        { label: '全部', value: 0, type: '' },
        { label: '已发券', value: 2, type: 'success' },
        { label: '发券中', value: 1, type: 'success' },
        { label: '已过期', value: 3, type: 'error' },
        { label: '未生效', value: 4, type: 'error' },
      ],
      verifyStatus: [
        { label: '全部', value: 0, type: '' },
        { label: '核销成功', value: 2, type: 'success' },
        { label: '未核销', value: 1, type: 'success' },
        { label: '撤回核销', value: 3, type: 'error' },
      ],
      cvrTypeOptions: [
        { label: '满减券', value: 1 },
        { label: '折扣券', value: 2 },
      ],
      table: {
        data: [],
        loading: false,
        total: 0,
      },
      pageIndex: 1,
      pageSize: 10,
    }
  },
  created() {
    this.getList()
  },
  methods: {
    changeTime(val, type) {
      if (val && val.length) {
        this.formData[type[0]] = val[0]
        this.formData[type[1]] = val[1]
      } else {
        this.formData[type[0]] = ''
        this.formData[type[1]] = ''
      }
    },
    clearForm() {
      this.formData = this.$options.data().formData
      this.time = ''
      this.sendTime = ''
    },
    pagination(val) {
      this.pageSize = val.limit
      this.pageIndex = val.page
      this.getList()
    },
    getList() {
      let _data = {
        ...this.formData,
        pageIndex: this.pageIndex,
        pageSize: this.pageSize,
        mallId: this.$store.getters.mallId,
      }
      if (this.$route.query.ruleId) {
        _data.id = this.$route.query.ruleId
      }
      this.table.loading = true
      getOrderListApi(_data)
        .then(res => {
          this.table.loading = false
          if (res.bizCode == 1 && res.data && res.data.data) {
            this.table.data = res.data.data
            this.table.total = res.data.totalCount
          } else {
            this.table.data = []
            this.table.total = 0
            this.$message.error(res.msg)
          }
        })
        .catch(err => {
          this.table.loading = false
        })
    },
    getStatusName(val) {
      let obj = this.statusOptions.find(f => f.value == val)
      if (obj) return obj.label
      return ''
    },
    getStatusClass(val) {
      let obj = this.statusOptions.find(f => f.value == val)
      if (obj) return 'color_' + obj.type
      return ''
    },
    getCvrType(val) {
      let obj = this.cvrTypeOptions.find(f => f.value == val)
      if (obj) return obj.label
      return ''
    },
    getDeliveryType(val) {
      let obj = this.deliveryTypeOptions.find(f => f.value == val)
      if (obj) return obj.label
      return ''
    },
  },
}
</script>

<style lang="scss" scoped>
.cur-icon {
  cursor: pointer;
  margin-left: 8px;
  font-size: 16px;
}
span.color_success {
  color: #67c23a;
}
span.color_error {
  color: #f56c6c;
}
</style>
