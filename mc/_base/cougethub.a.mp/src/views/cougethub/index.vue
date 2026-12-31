<template>
  <div class="page-main">
    <pageHead name="券投放管理列表"></pageHead>
    <el-form ref="form" class="search-form" size="large" label-width="170px" :model="formData">
      <el-row>
        <el-col :span="8">
          <el-form-item label="券模板编号" prop="cvrNo">
            <el-input v-model="formData.cvrNo" placeholder="请输入" maxlength="32" clearable></el-input>
          </el-form-item>
        </el-col>
        <!-- <el-col :span="8">
          <el-form-item label="发放方" prop="deliveryType">
            <el-select v-model="formData.deliveryType" placeholder="请选择" clearable>
              <el-option v-for="(item, index) in deliveryTypeOptions" :key="index" :label="item.label"
                :value="item.value"></el-option>
            </el-select>
          </el-form-item>
        </el-col> -->
        <el-col :span="8">
          <el-form-item label="发放方名称" prop="deliveryName">
            <el-input v-model="formData.deliveryName" placeholder="请输入" maxlength="32" clearable></el-input>
          </el-form-item>
        </el-col>
      <!-- </el-row>
      <el-row> -->
        <el-col :span="8">
          <el-form-item label="状态" prop="status">
            <el-select v-model="formData.status" placeholder="请选择" clearable>
              <el-option v-for="(item, index) in statusFOptions" :key="index" :label="item.label"
                :value="item.value"></el-option>
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="券名称" prop="cvrName">
            <el-input v-model="formData.cvrName" placeholder="请输入" maxlength="32" clearable></el-input>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="券类型" prop="cvrType">
            <el-select v-model="formData.cvrType" placeholder="请选择" clearable>
              <el-option v-for="(item, index) in cvrTypeOptions" :key="index" :label="item.label"
                :value="item.value"></el-option>
            </el-select>
          </el-form-item>
        </el-col>
        <el-col :span="8">
          <el-form-item label="标签" prop="tagId">
            <el-select v-model="formData.tagId" placeholder="请选择" clearable>
              <el-option v-for="item in tagOptions" :key="item.id" :label="item.name"
                :value="item.id"></el-option>
            </el-select>
          </el-form-item>
        </el-col>
        <!-- <el-col :span="8">
          <el-form-item label="领取方式" prop="receiveType">
            <el-select v-model="formData.receiveType" placeholder="请选择" clearable>
              <el-option v-for="(item, index) in getTypeOptions" :key="index" :label="item.label"
                :value="item.value"></el-option>
            </el-select>
          </el-form-item>
        </el-col> -->
      </el-row>
      <el-row>
        <el-col :span="16">
          <el-form-item label="券有效期" prop="time" class="large_content">
            <el-date-picker v-model="time" type="daterange" style="width: 100%" range-separator="至"
              start-placeholder="开始日期" end-placeholder="结束日期" value-format="yyyy-MM-dd HH:mm:ss"
              :default-time="['00:00:00', '23:59:59']" @change="changeTime">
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
      <el-button type="primary" plain size="small" icon="el-icon-plus"
        @click="$router.push(`/a/cougethub/rule?mallID=${$store.getters.mallId}`)"
        v-if="checkPermission('RuleEdit')">添加券</el-button>
      <!-- <el-button 
        type="primary" 
        plain 
        size="small" 
        icon="el-icon-download"
      >导出</el-button> -->
      <el-button type="primary" plain size="small" icon="el-icon-refresh" @click="getList()">刷新</el-button>
      <el-button type="primary" plain size="small" icon="el-icon-plus"
        @click="$router.push(`/a/cougethub/seniorrule?mallID=${$store.getters.mallId}`)"
        v-if="checkPermission('AdvanceSetting')">高级配置</el-button>
      <!-- <el-button
        v-if="checkPermission('ThirdCoupon')"
        type="primary"
        plain
        size="small"
        @click="$router.push(`/a/cougethub/alicouponList?mallID=${$store.getters.mallId}`)"
        >第三方券列表</el-button
      > -->
    </div>
    <div class="page-body">
      <div class="pg-result-box hasloading">
        <LoadingArea v-show="table.loading" />
        <transition name="fade">
          <el-table v-if="table.data && table.data.length" :data="table.data" ref="multipleTable" class="list-table"
            stripe>
            <!-- <el-table-column prop="deliveryType" label="发放方" width="80">
              <template slot-scope="{ row }">
                <span>{{ getDeliveryType(row.deliveryType) }}</span>
              </template>
            </el-table-column> -->
            <el-table-column prop="deliveryName" label="发放方名称" min-width="180"></el-table-column>
            <el-table-column prop="cvrType" label="券类型" width="80">
              <template slot-scope="{ row }">
                <span>{{ getCvrType(row.cvrType) }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="cvrNo" label="券模板编号" width="180"></el-table-column>
            <el-table-column prop="cvrName" label="活动名称" width="120"></el-table-column>
            <el-table-column prop="tags" label="所属标签" min-width="120">
              <template slot-scope="{ row }">
                <span>{{ row.tags }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="stock" label="总库存" width="80"></el-table-column>
            <el-table-column prop="overStock" label="已投放" width="80"></el-table-column>
            <el-table-column prop="putInOverStock" label="剩余量" width="100"></el-table-column>

            <el-table-column prop="putInStock" label="投放量" width="100">
              <template slot-scope="{ row }">
                <span>{{ row.putInStock }}</span>
                <i class="el-icon-edit cur-icon" @click="showRestMessage(row, 'stockUpdateModel')"
                  v-if="row.deliveryType == 2 && checkPermission('RuleEdit')"></i>
              </template>
            </el-table-column>
            <!-- <el-table-column prop="receiveType" label="领取方式" widit="100">
              <template slot-scope="{ row }">
                {{getTypeOptions.find(f => f.value == row.receiveType).label}}
              </template>
            </el-table-column> -->
            <el-table-column prop="edMaxGet" label="每日上限" width="100">
              <template slot-scope="{ row }">
                <span>{{ row.edMaxGet }}</span>
                <i class="el-icon-edit cur-icon" @click="showRestMessage(row, 'edMaxUpdateModel')"
                  v-if="row.deliveryType == 2 && checkPermission('RuleEdit')"></i>
              </template>

            </el-table-column>
             <el-table-column prop="todayCanGet" label="今日可领" width="100"></el-table-column>
             <el-table-column prop="epMaxGet" label="每人领取上限" width="120">
               <template slot-scope="{row}">
                 <span>{{ row.epMaxGet }}</span>
                 <i class="el-icon-edit cur-icon" @click="showRestMessage(row, 'epMaxUpdateModel')"
                  v-if="row.deliveryType == 2 && checkPermission('RuleEdit')"></i>
                 </template>
               </el-table-column>
             <el-table-column prop="" label="每人每日领取上限" width="140">
              <template slot-scope="{row}">
                 <span>{{ row.epEDMaxGet }}</span>
                 <i class="el-icon-edit cur-icon" @click="showRestMessage(row, 'epedMaxUpdateModel')"
                  v-if="row.deliveryType == 2 && checkPermission('RuleEdit')"></i>
              </template>
            </el-table-column>
            <el-table-column prop="" label="领券有效期" width="300">
              <template slot-scope="{row}">
                <span>{{ row.startTime }} - {{ row.endTime }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="rank" label="权重" width="140">
              <template slot-scope="{ row }">
                <span>{{ row.rank }}</span>
                <i class="el-icon-edit cur-icon" @click="showRankMessage(row)" v-if="checkPermission('RuleEdit')"></i>
              </template>
            </el-table-column>
            <el-table-column prop="status" label="状态" width="120">
              <template slot-scope="{ row }">
                <el-dropdown size="middle" trigger="click" @command="statusHandle($event, row.id)"
                  v-if="row.status !== null">
                  <el-button :type="getStatusBtn(row.status)" size="mini" :disabled="!checkPermission('RuleEdit')">
                    {{ getStatusName(row.status) }}
                    <i class="el-icon-arrow-down el-icon--right"></i>
                  </el-button>
                  <el-dropdown-menu slot="dropdown">
                    <el-dropdown-item v-for="(item, index) in statusOptions.filter(f => f.value != row.status)"
                      :key="index" :command="item.value" :disabled="item.value == -1 && row.deliveryType == 1">{{
                        item.label }}</el-dropdown-item>
                  </el-dropdown-menu>
                </el-dropdown>
              </template>
            </el-table-column>
            <el-table-column label="操作" width="160" fixed="right">
              <template slot-scope="{ row }">
                <el-button type="text" size="small"
                  @click="$router.push(`/a/cougethub/detail?id=${row.id}&mallID=${$store.getters.mallId}`)"
                  v-if="checkPermission('RuleList')">查看</el-button>
                <el-button type="text" size="small"
                  @click="$router.push(`/a/cougethub/rule?id=${row.id}&mallID=${$store.getters.mallId}`)"
                  v-if="checkPermission('RuleEdit')">编辑</el-button>
                <el-button type="text" size="small"
                  @click="$router.push(`/a/cougethub/orderlist?mallID=${$store.getters.mallId}&ruleId=${row.id}`)"
                  v-if="checkPermission('OrderList')">领取记录</el-button>
              </template>
            </el-table-column>
          </el-table>
        </transition>
        <EmptyArea v-show="!table.loading && !table.data.length" />
      </div>
    </div>
    <div class="pg-pagination-box">
      <pagination v-show="table.total > 0" :total="table.total" :page.sync="pageIndex" :limit.sync="pageSize"
        @pagination="pagination" />
    </div>
    <el-dialog class="main-dialog" title="更改数量" :visible.sync="dialogVisible" width="800px"
      :before-close="dialoghandleClose" :close-on-click-modal="false">
      <tableForm ref="tableForm" :message="restMessage" :modelType="modelType" v-if="dialogVisible" />
      <span slot="footer" class="dialog-footer">
        <el-button @click="dialoghandleClose">取 消</el-button>
        <el-button type="primary" @click="submitHandle">确 定</el-button>
      </span>
    </el-dialog>
    <el-dialog class="main-dialog" title="修改排序权重" :visible.sync="dialogVisibleRank" width="800px"
      :before-close="dialogVisibleRankClose" :close-on-click-modal="false">
      <rankForm ref="rankForm" :message="restMessage" v-if="dialogVisibleRank" />
      <span slot="footer" class="dialog-footer">
        <el-button @click="dialogVisibleRankClose">取 消</el-button>
        <el-button type="primary" @click="submitHandleRank">确 定</el-button>
      </span>
    </el-dialog>
  </div>
</template>

<script>
import tableForm from './components/tableForm'
import rankForm from './components/rankForm'
import { getList, updateQuota, updateStatus, updateRank, getTagsrList } from '@/api/index.js'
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
        cvrNo: '',
        deliveryType: '',
        deliveryName: '',
        status: '',
        cvrName: '',
        cvrType: '',
        startTime: '',
        endTime: '',
        receiveType: 0,
        tagId: '',
      },
      tagOptions: [],
      deliveryTypeOptions: [
        { label: '全部', value: 0, type: 'danger' },
        { label: '商户', value: 1, type: 'info' },
        { label: '项目', value: 2, type: 'success' },
      ],
      statusFOptions: [
        { label: '禁用', value: 0, type: 'info' },
        { label: '启用', value: 1, type: 'success' },
      ],
      statusOptions: [
        { label: '删除', value: -1, type: 'danger' },
        { label: '禁用', value: 0, type: 'info' },
        { label: '启用', value: 1, type: 'success' },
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
      getTypeOptions: [
        { label: '单选', value: 1 },
        { label: '全选', value: 2 },
        { label: '不限制', value: 3 },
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
        cvrNo: '',
        cvrName: '',
        stock: '',
        overStock: '',
      },
      modelType: '',
    }
  },
  created() {
    this.getList()
    this.getTagsList()
  },
  methods: {
    getTagsList() {
      getTagsrList({
        mallId: this.$store.getters.mallId,
      })
        .then(res => {
          if (res.bizCode == 1 && res.data) {
            this.tagOptions = res.data
          }
        })
        .catch(err => {})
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
      getList(_data)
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
    getStatusBtn(val) {
      let obj = this.statusOptions.find(f => f.value == val)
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
    statusHandle(val, id) {
      this.$confirm('是否修改此状态?', '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      })
        .then(() => {
          updateStatus({
            id: id,
            mallId: this.$store.getters.mallId,
            status: val,
          })
            .then(res => {
              if (res.bizCode == 1) {
                this.$message({
                  message: '更改成功',
                  type: 'success',
                })
                this.getList()
              } else {
                this.$message.error(res.msg)
              }
            })
            .catch(err => { })
        })
        .catch(() => { })
    },
    dialoghandleClose() {
      this.dialogVisible = false
    },
    dialogVisibleRankClose() {
      this.dialogVisibleRank = false
    },
    submitHandleRank() {
      this.$refs.rankForm
        .getTableFormData()
        .then(res => {
          let _data = {
            id: this.restMessage.id,
            mallId: this.$store.getters.mallId,
            rank: res.value,
          }
          updateRank(_data)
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
            .catch(err => { })
        })
        .catch(err => { })
    },
    submitHandle() {
      this.$refs.tableForm
        .getTableFormData()
        .then(res => {
          let _data = {
            id: this.restMessage.id,
            mallId: this.$store.getters.mallId,
          }
          _data[this.modelType] = res
          updateQuota(_data)
            .then(res => {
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
            .catch(err => { })
        })
        .catch(err => { })
    },
    showRestMessage(row, type) {
      this.dialogVisible = true
      this.modelType = type
      Object.assign(this.restMessage, row)
    },
    showRankMessage(row) {
      this.dialogVisibleRank = true
      Object.assign(this.restMessage, row)
    },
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
