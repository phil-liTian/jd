<template>
  <div class="page-main">
    <pageHead name="第三方券投放管理列表"></pageHead>
    <el-form ref="form" class="search-form" size="large" label-width="170px" :model="formData">
      <el-row>
        <el-col :span="8">
          <el-form-item label="活动 ID" prop="thirdId">
            <el-input v-model="formData.thirdId" placeholder="请输入" maxlength="32" clearable></el-input>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="发放方" prop="deliveryType">
            <el-select v-model="formData.deliveryType" placeholder="请选择" clearable @change="handleDiliveryChange">
              <el-option v-for="(item, index) in deliveryTypeOptions" :key="index" :label="item.label" :value="item.value"></el-option>
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="活动名称名称" prop="activityName">
            <el-input v-model="formData.activityName" placeholder="请输入" maxlength="32" clearable></el-input>
          </el-form-item>
        </el-col>
      </el-row>
      <el-row>
        <el-col :span="8">
          <el-form-item label="状态" prop="state">
            <el-select v-model="formData.state" placeholder="请选择" clearable>
              <el-option v-for="(item, index) in statusFOptions" :key="index" :label="item.label" :value="item.value"></el-option>
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="券类型" prop="type">
            <el-select v-model="formData.type" placeholder="请选择" clearable>
              <el-option v-for="(item, index) in cvrTypeOptions" :key="index" :label="item.label" :value="item.value"></el-option>
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="券核销方" prop="useType">
            <el-select v-model="formData.useType" placeholder="请选择" clearable>
              <el-option v-for="(item, index) in deliveryTypeOptions" :key="index" :label="item.label" :value="item.value"></el-option>
            </el-select>
          </el-form-item>
        </el-col>
      </el-row>
      <el-row>
        <el-col :span="16">
          <el-form-item label="领券有效期" prop="time" class="large_content">
            <el-date-picker
              v-model="time"
              type="daterange"
              style="width: 100%"
              range-separator="至"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              value-format="yyyy-MM-dd HH:mm:ss"
              :default-time="['00:00:00', '23:59:59']"
              @change="changeTime"
            >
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
        icon="el-icon-plus"
        @click="$router.push(`/a/cougethub/alicouponRules?mallID=${$store.getters.mallId}`)"
        v-if="checkPermission('RuleEdit')"
        >添加券</el-button
      >
      <el-button type="primary" plain size="small" icon="el-icon-refresh" @click="getList()">刷新</el-button>
      <el-button type="primary" plain size="small" @click="$router.push(`/a/cougethub/aliRecordList?mallID=${$store.getters.mallId}`)">领取记录</el-button>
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
            <el-table-column prop="deliveryName" label="发放方名称" min-width="180"></el-table-column>
            <el-table-column prop="type" label="券类型" width="80">
              <template slot-scope="{ row }">
                <span>{{ getCvrType(row.type) }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="thirdId" label="活动 ID" width="180"></el-table-column>
            <el-table-column prop="activityName" label="活动名称" width="120"></el-table-column>
            <el-table-column prop="quantity" label="总库存" width="80">
              <template slot-scope="{ row }">
                <span>{{ row.quantity }}</span>
                <i class="el-icon-edit cur-icon" @click="showRestMessage(row, 'quantity')" v-if="checkPermission('RuleEdit')"></i>
              </template>
            </el-table-column>
            <el-table-column prop="receivequantity" label="已投放" width="80"></el-table-column>
            <el-table-column prop="restquantity" label="剩余量" width="100"></el-table-column>
            <el-table-column prop="usequantity" label="已核销" width="100"></el-table-column>
            <el-table-column prop="qtyLimitPerUser" label="每人领取上限" width="120">
              <template slot-scope="{ row }">
                <span>{{ row.qtyLimitPerUser || '无上限' }}</span>
                <i
                  class="el-icon-edit cur-icon"
                  @click="showRestMessage(row, 'qtyLimitPerUser')"
                  v-if="checkPermission('RuleEdit') && row.qtyLimitPerUser > 0"
                ></i>
              </template>
            </el-table-column>
            <el-table-column prop="time" label="领券有效期" width="300">
              <template slot-scope="{ row }">
                <span>{{ row.startTime }} - {{ row.endTime }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="validetime" label="券使用有效期" width="300">
              <template slot-scope="{ row }">
                <span v-if="row.useTmeType == 1">{{ row.validBeginTime }} - {{ row.validEndTime }}</span>
                <span v-else>领券后{{ row.validDaysAfterReceive }}天内有效</span>
              </template>
            </el-table-column>
            <el-table-column prop="useType" label="券核销方" width="100">
              <template slot-scope="{ row }">
                <span>{{ getVerifyType(row.useType) }} </span>
              </template>
            </el-table-column>

            <el-table-column prop="weight" label="权重" width="140">
              <template slot-scope="{ row }">
                <span>{{ row.weight }}</span>
                <i class="el-icon-edit cur-icon" @click="showRankMessage(row)" v-if="checkPermission('RuleEdit')"></i>
              </template>
            </el-table-column>
            <el-table-column prop="state" label="状态" width="120">
              <template slot-scope="{ row }">
                <el-dropdown size="middle" trigger="click" @command="statusHandle($event, row.id)" v-if="row.state !== null">
                  <el-button :type="getStatusBtn(row.state)" size="mini" :disabled="!checkPermission('RuleEdit') || row.state == 6">
                    {{ getStatusName(row.state) }}
                    <i class="el-icon-arrow-down el-icon--right"></i>
                  </el-button>
                  <el-dropdown-menu slot="dropdown">
                    <el-dropdown-item
                      v-for="(item, index) in statusOptions.filter(f => {
                        if (row.state == 1) {
                          return f.value == 3
                        } else {
                          return f.value != row.state && f.value != 1
                        }
                      })"
                      :key="index"
                      :command="item.value"
                      :disabled="item.value == -1 && row.deliveryType == 1"
                      >{{ item.label }}</el-dropdown-item
                    >
                  </el-dropdown-menu>
                </el-dropdown>
              </template>
            </el-table-column>
            <el-table-column label="操作" width="160" fixed="right">
              <template slot-scope="{ row }">
                <el-button
                  type="text"
                  size="small"
                  @click="$router.push(`/a/cougethub/alicouponRules?id=${row.id}&mallID=${$store.getters.mallId}&type=dis`)"
                  v-if="checkPermission('RuleList')"
                  >查看</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  @click="$router.push(`/a/cougethub/alicouponRules?id=${row.id}&mallID=${$store.getters.mallId}`)"
                  v-if="checkPermission('RuleEdit') && row.state !== 6 && row.state !== 2 && row.state !== 5"
                  >编辑</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  @click="$router.push(`/a/cougethub/aliRecordList?mallID=${$store.getters.mallId}&ruleId=${row.id}`)"
                  v-if="checkPermission('OrderList')"
                  >领取记录</el-button
                >
              </template>
            </el-table-column>
          </el-table>
        </transition>
        <EmptyArea v-show="!table.loading && !table.data.length" />
      </div>
    </div>
    <div class="pg-pagination-box">
      <pagination v-show="table.total > 0" :total="table.total" :page.sync="pageIndex" :limit.sync="pageSize" @pagination="pagination" />
    </div>
    <el-dialog class="main-dialog" title="更改数量" :visible.sync="dialogVisible" width="800px" :before-close="dialoghandleClose" :close-on-click-modal="false">
      <tableForm ref="tableForm" pgtype="act" :message="restMessage" :modelType="modelType" v-if="dialogVisible" />
      <span slot="footer" class="dialog-footer">
        <el-button @click="dialoghandleClose">取 消</el-button>
        <el-button type="primary" @click="submitHandle">确 定</el-button>
      </span>
    </el-dialog>
    <el-dialog
      class="main-dialog"
      title="修改排序权重"
      :visible.sync="dialogVisibleRank"
      width="800px"
      :before-close="dialogVisibleRankClose"
      :close-on-click-modal="false"
    >
      <rankForm ref="rankForm" pgtype="act" :message="restMessage" v-if="dialogVisibleRank" />
      <span slot="footer" class="dialog-footer">
        <el-button @click="dialogVisibleRankClose">取 消</el-button>
        <el-button type="primary" @click="submitHandleRank">确 定</el-button>
      </span>
    </el-dialog>
    <el-dialog
      center
      class="main-dialog"
      title="确定下线活动？"
      :visible.sync="offLineDialogObj.show"
      width="800px"
      :before-close="offLineDialogVIsibleCloase"
      :close-on-click-modal="false"
      ><span>确定要下线活动？活动一旦下线不再支持重新上线，请谨慎操作!</span>
      <span slot="footer" class="dialog-footer">
        <el-button @click="offLineDialogVIsibleCloase">取 消</el-button>
        <el-button type="primary" @click="submitHandleCancleStatus">{{
          offLineDialogObj.time > 0 ? `${offLineDialogObj.time}秒倒计时确定` : '确定'
        }}</el-button>
      </span>
    </el-dialog>
  </div>
</template>

<script>
import tableForm from './components/tableForm'
import rankForm from './components/rankForm'
import { getActivityListApi, updateQtyLimitPerUserApi, appendOrdervoucherApi, updateWeightApi, activityUpdateState } from '@/api/alicoupon'
export default {
  name: 'list',
  components: {
    tableForm,
    rankForm,
  },
  data() {
    return {
      time: '',
      formData: {
        mallId: '',
        activityName: '',
        deliveryName: '',
        deliveryType: '',
        endTime: '',
        pageIndex: 1,
        pageSize: 10,
        shopId: '',
        startTime: '',
        state: '',
        thirdId: '',
        type: '',
        useType: '',
      },
      deliveryTypeOptions: [
        { label: '全部', value: 0, type: 'danger' },
        { label: '商户', value: 1, type: 'info' },
        { label: '商场', value: 2, type: 'success' },
      ],
      statusFOptions: [
        { label: '草稿', value: 1, type: 'success' },
        { label: '上线中', value: 2, type: 'info' },
        { label: '已上线', value: 3, type: 'success' },
        { label: '上线失败', value: 4, type: 'info' },
        { label: '下线中', value: 5, type: 'success' },
        { label: '已下线', value: 6, type: 'info' },
        { label: '下线失败', value: 7, type: 'success' },
      ],
      statusOptions: [
        { label: '上线', value: 3, values: [3, 5, 7], type: 'success' },
        { label: '草稿', value: 1, values: [1, 2, 4], type: 'success' },
        { label: '下线', value: 6, values: [6], type: 'info' },
      ],
      cvrTypeOptions: [
        { label: '全部', value: 0 },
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
      dialogVisible: false,
      dialogVisibleRank: false,
      restMessage: {
        thirdId: '',
        activityName: '',
        quantity: '',
        restquantity: '',
        pgtype: 'act',
      },
      modelType: '',
      offLineDialogObj: {
        show: false,
        val: 0,
        id: 0,
        time: 5,
        setTimeInterval: null,
      },
    }
  },
  created() {
    this.getList()
  },
  methods: {
    handleDiliveryChange(e) {
      this.formData.deliveryName = this.deliveryTypeOptions.find(item => item.id == e)
    },
    changeTime(val) {
      if (val && val.length) {
        this.formData.startTime = val[0]
        this.formData.endTime = val[1]
      } else {
        this.formData.startTime = ''
        this.formData.endTime = ''
      }
    },
    clearForm() {
      this.formData = this.$options.data().formData
      this.time = ''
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
      this.table.loading = true
      getActivityListApi(_data)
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
      let obj = this.statusOptions.find(f => f.values.includes(val))
      if (obj) return obj.label
      return ''
    },
    getStatusBtn(val) {
      let obj = this.statusOptions.find(f => f.values.includes(val))
      if (obj) return obj.type
      return ''
    },
    getDeliveryType(val) {
      let obj = this.deliveryTypeOptions.find(f => f.value == val)
      if (obj) return obj.label
      return ''
    },
    getCvrType(val) {
      let obj = this.cvrTypeOptions.find(f => f.value == val)
      if (obj) return obj.label
      return ''
    },
    getVerifyType(val) {
      let obj = this.deliveryTypeOptions.find(f => f.value == val)
      if (obj) return obj.label
      return ''
    },
    statusHandle(val, id) {
      if (val == 6) {
        this.offLineDialogObj = {
          show: true,
          val,
          id,
          time: 5,
        }
        this.timeInterval()
      } else {
        this.$confirm('是否修改此状态?', '提示', {
          confirmButtonText: '确定',
          cancelButtonText: '取消',
          type: 'warning',
        })
          .then(() => {
            this.handleStatusFun(val, id)
          })
          .catch(err => {
            console.log(err)
          })
      }
    },
    timeInterval() {
      this.offLineDialogObj.setTimeInterval = setInterval(() => {
        this.offLineDialogObj.time -= 1
        if (this.offLineDialogObj.time < 1) {
          clearInterval(this.offLineDialogObj.setTimeInterval)
        }
      }, 1000)
    },
    submitHandleCancleStatus() {
      debugger
      if (this.offLineDialogObj.time < 1) {
        this.handleStatusFun(this.offLineDialogObj.val, this.offLineDialogObj.id)
        this.offLineDialogVIsibleCloase()
      }
    },
    handleStatusFun(val, id) {
      activityUpdateState({
        id: id,
        state: val,
      })
        .then(res => {
          if (res.bizCode == 1) {
            this.$message({
              message: '更改成功',
              type: 'success',
            })
            setTimeout(() => {
              this.getList()
            }, 1000)
          } else {
            this.$message.error(res.msg)
          }
        })
        .catch(err => {
          console.log(err)
        })
    },
    dialoghandleClose() {
      this.dialogVisible = false
    },
    dialogVisibleRankClose() {
      this.dialogVisibleRank = false
    },
    offLineDialogVIsibleCloase() {
      this.offLineDialogObj.show = false
      clearInterval(this.offLineDialogObj.setTimeInterval)
      this.offLineDialogObj.time = 5
    },
    submitHandleRank() {
      this.$refs.rankForm
        .getTableFormData()
        .then(res => {
          let _data = {
            id: this.restMessage.id,
            mallId: this.$store.getters.mallId,
            weight: res.value,
          }
          updateWeightApi(_data)
            .then(res => {
              if (res.bizCode == 1) {
                this.$message({
                  message: '更改成功',
                  type: 'success',
                })
                this.dialogVisibleRank = false
                this.getList()
              } else {
                this.$message.error(res.msg)
              }
            })
            .catch(err => {})
        })
        .catch(err => {})
    },
    submitHandle() {
      this.$refs.tableForm
        .getTableFormData()
        .then(res1 => {
          if (this.modelType === 'quantity') {
            this.handleQuantity(res1)
          } else {
            this.handlePerLimit(res1)
          }
        })
        .catch(err => {
          debugger
          console.log(err)
        })
    },
    handleQuantity(res1) {
      let _data = {
        id: this.restMessage.id,
        appendQuantity: res1.value,
      }
      appendOrdervoucherApi(_data)
        .then(res => {
          debugger
          if (res.bizCode == 1) {
            this.$message({
              message: '更改成功',
              type: 'success',
            })
            this.dialogVisible = false
            this.getList()
          } else {
            this.$message.error(res.msg)
          }
        })
        .catch(err => {
          debugger
          console.log(err)
        })
    },
    handlePerLimit(res1) {
      let _data = {
        id: this.restMessage.id,
        qtyLimitPerUser: res1.value,
      }
      updateQtyLimitPerUserApi(_data)
        .then(res => {
          debugger
          if (res.bizCode == 1) {
            this.$message({
              message: '更改成功',
              type: 'success',
            })
            this.dialogVisible = false
            this.getList()
          } else {
            this.$message.error(res.msg)
          }
        })
        .catch(err => {
          debugger
          console.log(err)
        })
    },
    showRestMessage(row, type) {
      this.dialogVisible = true
      this.modelType = type
      debugger
      Object.assign(this.restMessage, row)
    },
    showRankMessage(row) {
      this.dialogVisibleRank = true
      Object.assign(this.restMessage, row)
    },
  },
  getCvrType(val) {
    let obj = this.cvrTypeOptions.find(f => f.value == val)
    if (obj) return obj.label
    return ''
  },
  filters: {
    filterNumber(val) {
      if (!val) return
      if (val.length && val.length > 10) {
        return val.slice(0, 10) + '...'
      }
      return val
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
</style>
