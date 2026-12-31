<template>
  <div class="app-container">
    <div class="pg-tit-bar">
      <h1>{{this.$route.meta.title}}</h1>
    </div>
    <div class="pg-box">
      <el-form ref="form" label-width="140px">
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="创建时间">
              <el-date-picker
                v-model="searchData.DateTime"
                type="daterange"
                range-separator="至"
                style="width:100%"
                value-format="yyyy-MM-dd"
              ></el-date-picker>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="奖品名称">
              <el-input v-model="searchData.PrizeName" placeholder="奖品名称"></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="状态">
              <el-select
                style="width:100%"
                v-model="searchData.OrderStatus"
                clearable
                placeholder="请选择"
              >
                <!-- <el-option :value="0" label="未领取"></el-option> -->
                <el-option :value="0" label="充值中"></el-option>
                <!-- <el-option :value="3" label="已回库"></el-option> -->
                <el-option :value="4" label="充值成功"></el-option>
              </el-select>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="用户昵称">
              <el-input v-model="searchData.UserName" placeholder="用户昵称"></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="手机号">
              <el-input v-model="searchData.UserMobile" placeholder="手机号"></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="活动名称">
              <el-input v-model="searchData.LotteryName"></el-input>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="活动类型">
              <el-select v-model="searchData.lotteryType" clearable style="width:100%">
                <el-option
                  v-for="item in lotteryTypeList"
                  :key="item.value"
                  :label="item.label"
                  :value="item.value"
                ></el-option>
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="选择商场">
              <el-select
                v-model="searchData.MallID"
                style="width:100%"
                filterable
                clearable
                placeholder="请选择"
              >
                <el-option
                  v-for="item in mallOptions"
                  :key="item.MallID"
                  :label="item.MallName"
                  :value="item.MallID"
                ></el-option>
              </el-select>
            </el-form-item>
          </el-col>
        </el-row>

        <el-form-item>
          <el-button type="primary" @click="searchFuc" icon="el-icon-search">搜索</el-button>
        </el-form-item>
      </el-form>
      <div>
        <el-table
          v-loading="table.listLoading"
          :data="table.pageData"
          ref="multipleTable"
          border
          style="width: 99%"
        >
          <!-- <el-table-column label="序号" width="60" prop="ID">
          </el-table-column>-->
          <el-table-column prop="CreateTime" label="创建时间" width="140"></el-table-column>
          <!-- <el-table-column prop="ProductCode" label="奖品编号" min-width="80"></el-table-column> -->
          <el-table-column prop="PrizeName" label="奖品名称" min-width="140"></el-table-column>
          <!-- <el-table-column prop="PrizeCode" label="奖品编号" min-width="140"></el-table-column> -->
          <el-table-column prop="LotteryName" label="活动名称" min-width="140"></el-table-column>
          <el-table-column prop="Status" label="活动类型" min-width="80">
            <template slot-scope="scope">{{convertlotteryType(scope.row.LotteryType)}}</template>
          </el-table-column>
          <el-table-column prop="UserName" label="用户" min-width="80"></el-table-column>
          <el-table-column prop="Mobile" label="手机号" min-width="80"></el-table-column>
          <!-- <el-table-column prop="Bonus" label="消耗积分" min-width="80"></el-table-column> -->
          <el-table-column prop="PayOffPriceTotal" label="结算金额" min-width="80"></el-table-column>
          <el-table-column prop="MallID" label="商场ID" min-width="80"></el-table-column>
          <el-table-column prop="MallName" label="商场名称" min-width="80"></el-table-column>
          <!-- <el-table-column prop="Address" label="收货地址" min-width="120"></el-table-column>
          <el-table-column prop="ExpiredTime" label="过期时间" min-width="120"></el-table-column>-->
          <el-table-column prop="Status" label="状态" min-width="80">
            <template slot-scope="scope">{{convertStatus(scope.row.OrderStatus)}}</template>
          </el-table-column>
        </el-table>
        <div class="mg-t-20 mg-b-20">结算金额：{{payOffPriceTotal}}</div>
        <pagination
          v-show="table.total > 0"
          :total="table.total"
          :page.sync="table.pageIndex"
          :limit.sync="table.pageSize"
          @pagination="paginationFunc"
        />
      </div>
    </div>
  </div>
</template>

<script>
import Pagination from '@/components/Pagination' // Secondary package based on el-pagination
import { getPageListApi, groupPayOffPriceTotalApi } from '@/api/store/prizeorder'
import { getAllMallListApi ,lotteryTypes} from '@/api/common/mall.js'
export default {
  components: { Pagination },
  data() {
    return {
      searchData: {
        PrizeType: 2,
      },
      formData: {}, //表单数据
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: true,
      },
      formRules: {
        ID: [{ required: true, message: '必填', trigger: 'change' }],
        ExpNo: [{ required: true, message: '必填', trigger: 'blur' }],
      },
      dialogVisible: false,
      dialogExpVisible: false,
      ExpData: { ExpNo: '' },
      dialogOPVisible: false,
      tableOP: {
        pageData: [],
        listLoading: true,
      },
      expOptions: [],
      expOptions_2: [],
      lotteryID: 0,
      payOffPriceTotal: 0.0,
      mallOptions: [],
      lotteryTypeList:[]
    }
  },
  created() {
    var productID = this.$route.query.productID
    if (productID) {
      this.getTableData({ productID: productID })
    } else if (this.$route.query.lotteryID) {
      this.lotteryID = this.$route.query.lotteryID
      this.getTableData({ lotteryID: this.lotteryID })
    } else {
      this.getList()
    }
    //this.groupPayOffPriceTotal()
    this.getMalls()
  },
  mounted() {
    this.lotteryTypeList=lotteryTypes
  },
  methods: {
    async getMalls() {
      let res = await getAllMallListApi({})
     res.d.forEach(val => {
        val.MallName = val.MallName + '(' + val.MallID + ')'
      })
      this.mallOptions =res.d
    },
    async groupPayOffPriceTotal() {
      let res = await groupPayOffPriceTotalApi({ mallID: this.$route.query.mallID })
      this.payOffPriceTotal =res.d
    },
    convertStatus(satus) {
      switch (satus) {
        case 0:
          return '充值中'
          break
        case 4:
          return '充值成功'
        default:
          return '未知'
          break
      }
    },
    convertlotteryType(satus) {
      switch (satus) {
        case 1:
          return '幸运抽奖'
        case 2:
          return '口红机'
        case 3:
          return '砸金蛋'
        case 4:
          return '扭蛋机'
        case 5:
          return '大转盘'
        case 6:
          return '盲盒'
        case 7:
          return '幸运摇一摇'
          case 8:
          return '幸运刮刮乐'
           case 9:
          return '幸运滚滚乐'
            case 10:
          return '任务抽奖'
           case 11:
          return '口令抽奖'
        default:
          return '未知'
      }
    },
    convertPrizeType(type) {
      switch (type) {
        case 1:
          return '实物'
          break
        case 2:
          return '虚拟商品'
          break
        case 3:
          return '券'
          break
        default:
          return '积分'
          break
      }
    },
    searchFuc() {
      this.table.pageIndex =1
      this.table.listLoading = true
      this.getList()
    },
    async getList() {
      if(!this.searchData.MallID){
        delete this.searchData.MallID
      }
      if (this.searchData.DateTime) {
        this.searchData.CreateStartTime = this.searchData.DateTime[0]
        this.searchData.CreateEndTime = this.searchData.DateTime[1]
      } else {
        this.searchData.CreateStartTime = ''
        this.searchData.CreateEndTime = ''
      }
      this.searchData.pageIndex = this.table.pageIndex
      this.searchData.pageSize = this.table.pageSize
      this.getTableData(this.searchData)
    },
    async getTableData(data) {
      let res = await getPageListApi(data)
      if (res.d) {
        this.table.pageData =res.d.DataList
        this.table.total =res.d.TotalCount
        this.payOffPriceTotal = res.d.SumCount.toFixed(3)
      } else {
        this.table.pageData = []
        this.table.total = 0
        this.payOffPriceTotal = 0
      }

      this.table.listLoading = false
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page
      this.table.pageSize = e.limit
      this.table.listLoading = true
      this.getList()
    },
  },
}
</script>
<style scoped>
</style>