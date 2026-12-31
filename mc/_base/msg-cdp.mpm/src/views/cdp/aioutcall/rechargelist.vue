<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="100px">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="类型">
                  <el-select style="width: 100%" v-model="searchData.vcAccountType" placeholder="请选择" clearable>
                    <el-option label="项目账号" :value="0">项目账号</el-option>
                    <el-option label="集团账号" :value="1">集团账号</el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="项目">
                  <el-select style="width: 100%" v-model="searchData.mallId" filterable placeholder="请选择" clearable>
                    <el-option
                      v-for="(item, index) in malls"
                      :key="index"
                      :label="`[${item.id}]${item.name}`"
                      :value="item.id">
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="应用类型">
                  <el-select style="width: 100%" v-model="searchData.chargeAppType" clearable placeholder="请选择">
                    <el-option v-for="item in status.options" :value="item.value" :label="item.label" :key="item.value"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>

            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="searchFuc()">查 询</el-button>
              <el-button size="small" round @click="resetFunc">重 置</el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
          <el-button plain size="small" type="primary" @click="$router.push({ name: 'CdpMsgRechargerecord' })">充值记录</el-button>
        </div>

        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="table.data" ref="multipleTable" stripe>
            <el-table-column prop="vcAccountTypeName" label="类型"></el-table-column>
            <el-table-column prop="mallId" label="项目ID"></el-table-column>
            <el-table-column prop="mallName" label="项目名称"></el-table-column>
            <el-table-column prop="appName" label="应用类型"></el-table-column>
            <el-table-column prop="count" label="额度">
              <template slot-scope="{ row }">
                <span>{{ row.count + row.chargeUnit }}</span>
              </template>
            </el-table-column>
            <el-table-column prop="" label="操作">
              <template slot-scope="{ row }">
                <el-button type="text" size="small" @click="handleRecharge(row)">充值</el-button>
                <el-button type="text" size="small" @click="$router.push({ name: 'CdpMsgRechargerecord', query: { id: row.id } })">充值记录</el-button>
              </template>
            </el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <el-pagination v-show="table.total > 0" :total="table.total" :current-page.sync="table.pageIndex"
            :page-size.sync="table.pageSize" layout="total, prev, pager, next, jumper" @size-change="getList" @current-change="getList" />
        </div>
      </div>
    </div>
    <el-dialog
      title="提示"
      :visible.sync="dialogVisible"
      width="600px"
      :before-close="closeHandle">
      <el-form :model="rechargeItem" ref="refForm" label-width="100px" :rules="rules">
        <el-form-item label="项目名称" prop=""><span>{{ rechargeItem.mallName }}</span></el-form-item>
        <el-form-item label="应用类型" prop=""><span>{{ rechargeItem.appName }}</span></el-form-item>
        <el-form-item label="剩余额度" prop=""><span>{{ rechargeItem.count + rechargeItem.chargeUnit }}</span></el-form-item>
        <el-form-item label="充值数" prop="goodsId" v-if="rechargeItem.appType === 1">
          <el-select v-model="rechargeItem.goodsId" placeholder="请选择额度" class="wd-400" @change="changeHandle($event, 'numOptions')">
            <el-option v-for="item in numOptions" :value="item.value" :label="item.label" :key="item.value"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="充值数" prop="goodsId" v-if="rechargeItem.appType === 2">
          <el-select v-model="rechargeItem.goodsId" placeholder="请选择额度" class="wd-400" @change="changeHandle($event, 'mmsOptions')">
            <el-option v-for="item in mmsOptions" :value="item.value" :label="item.label" :key="item.value"></el-option>
          </el-select>
        </el-form-item>
      </el-form>
      <span slot="footer" class="dialog-footer">
        <el-button @click="closeHandle">取 消</el-button>
        <el-button type="primary" @click="confirmHandle">确 定</el-button>
      </span>
    </el-dialog>
  </div>
</template>

<script>
import { getMallList, getChargeList, orderRecharge } from '@/api/aioutcall'
const statusOptions = [
  { value: 1, label: '语音外呼机器人' },
  { value: 2, label: '短信中心' },
]
export default {
  data() {
    return {
      searchData: {
        chargeAppType: '',
        mallId: '',
        vcAccountType: '',
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        listLoading: false,
        data: []
      },
      status: {
        options: statusOptions,
        textOptions: statusOptions.reduce((a, b) => Object.assign(a, {[b.value]: b.label}), {}),
      },
      rechargeItem: {
        goodsId: '',
        mallName: '',
        appName: '',
        appType: '',
        count: '',
        chargeUnit: '',
        companyId: '',
        appCode: '',
        id: ''
      },
      dialogVisible: false,
      numOptions: [
        { value: '1562319240790900738', label: 1 },
        { value: '1562319329542123522', label: 100 },
        { value: '1562319396347432962', label: 1000 },
        { value: '1562319468140265473', label: 10000 },
      ],
      mmsOptions: [
        { value: '1562320378741510145', label: 100 },
        { value: '1562320427057262593', label: 1000 },
        { value: '1562320489327460354', label: 10000 },
      ],
      malls: [],
      rules: {
        goodsId: [
          { required: true, message: '请选择充值数', trigger: 'change' }
        ]
      }
    }
  },
  mounted() {
    if(this.$route.query.mallId) {
      this.searchData.mallId = Number(this.$route.query.mallId)
    }
    this.getMalls()
    this.getList()
  },
  methods: {
    async getMalls() {
      const res = await getMallList()
      if(res.m === 1 && res.d) {
        this.malls = res.d?.data || []
      }
    },
    resetFunc() {
      Object.assign(this.searchData, this.$options.data().searchData)
      this.table.pageIndex = 1
      this.table.pageSize = 10
      this.getList();
    },
    searchFuc() {
      this.table.pageIndex = 1;
      this.getList();
    },
    async getList() {
      this.table.listLoading = true;
      const { pageIndex, pageSize } = this.table
      const res = await getChargeList({...this.searchData, ...{ pageIndex, pageSize }})
      if(res.m === 1 && res.d) {
        this.table.data = (res.d.pageData || [])
        this.table.total = res.d.totalCount
      }
      this.table.listLoading = false;
    },
    handleRecharge(row) {
      Object.assign(this.rechargeItem, row)
      this.dialogVisible = true
    },
    closeHandle() {
      Object.assign(this.rechargeItem, this.$options.data().rechargeItem)
      this.dialogVisible = false
    },
    changeHandle(val, opt) {
      // const item = this[opt].find(f => f.value === val)
      // if(item) {
      //   this.rechargeItem.count = item.label
      // }
    },
    confirmHandle() {
      this.$refs['refForm'].validate(async (val) => {
        if(!val) return
        const res = await orderRecharge({
          chargeAppType: this.rechargeItem.appType,
          companyId: this.rechargeItem.companyId,
          count: 1,
          goodsId: this.rechargeItem.goodsId,
          id: this.rechargeItem.id,
          opType: 1,
        })
        if(res.d?.opStatus === 1) {
          this.$message.success(res.d.message)
          this.closeHandle()
          this.getList()
        }else {
          this.$message.error(res.d.message);
        }
      })
    }
  }
};
</script>
<style></style>
