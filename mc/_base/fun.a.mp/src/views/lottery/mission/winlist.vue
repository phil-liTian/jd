<template>
  <div class="app-container">
    <div class="pg-box">
      <el-form ref="form" label-width="140px">
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="中奖时间">
              <el-date-picker v-model="searchData.DateTime" type="daterange" range-separator="至" style="width:100%" value-format="yyyy-MM-dd"></el-date-picker>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="活动">
              <el-select v-model="searchData.LotteryID" placeholder="请输入活动名称或活动ID" filterable :filter-method="lotterySearch"  clearable style="width: 100%">
                <el-option
                  v-for="item in allLotterys"
                  :key="item.Code"
                  :label="item.Code+'_'+item.Name"
                  :value="item.Code"
                ></el-option>
              </el-select>
                </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="奖品类型">
              <el-select v-model="searchData.PrizeType" style="width:100%" clearable>
                <el-option :value="1" label="实物"></el-option>
                <el-option :value="2" v-if="isShowVPrize == true" label="虚拟商品"></el-option>
                <el-option :value="3" label="券"></el-option>
                <el-option :value="4" label="积分"></el-option>
              </el-select>
            </el-form-item>
          </el-col>
            </el-row>
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="奖品编号">
              <el-input v-model="searchData.Code" placeholder="奖品编号"></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="奖品名称">
              <el-input v-model="searchData.Name" placeholder="奖品名称"></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="用户ID">
              <el-input v-model="searchData.UserID" oninput="value=value.replace(/[^\d]/g,'')" placeholder="用户ID"></el-input>
            </el-form-item>
          </el-col>
 </el-row>
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="用户名称">
              <el-input v-model="searchData.UserName" placeholder="用户名称"></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="用户手机号">
              <el-input v-model="searchData.UserMobile" placeholder="手机号"></el-input>
            </el-form-item>
          </el-col>
       
          <el-col :span="8">
            <el-form-item label="领奖状态">
              <el-select style="width:100%" v-model="searchData.Status" clearable placeholder="请选择">
                <el-option :value="0" label="未领取"></el-option>
                <el-option :value="1" label="已领取"></el-option>
                <el-option :value="2" label="已发货"></el-option>
                <el-option :value="3" label="已回库"></el-option>
                <el-option :value="4" label="已完成"></el-option>
                <!-- <el-option :value="5" label="已过期"></el-option> -->
              </el-select>
            </el-form-item>
          </el-col>
           </el-row>
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="回库方式">
              <el-select v-model="searchData.ReStockeType" style="width:100%" clearable>
                <el-option :value="1" label="手动回库"></el-option>
                <el-option :value="2" label="过期回库"></el-option>
              </el-select>
            </el-form-item>
          </el-col>
        </el-row>

        <el-form-item>
          <el-button type="primary" @click="searchFuc" icon="el-icon-search">搜索</el-button>
          <el-button type="primary" @click="clear" icon="el-icon-clear">重置</el-button>
        </el-form-item>
      </el-form>
      <div>
        <el-button type="primary" class="table-top-btn mg-b-10" @click="exportFuc">导出记录</el-button>
        <el-table v-loading="table.listLoading" :data="table.pageData" ref="multipleTable" border style="width: 99%">
          <el-table-column prop="LotteryID" label="活动ID" min-width="80"></el-table-column>
          <el-table-column prop="LotteryName" label="活动名称" min-width="120"></el-table-column>
          <el-table-column prop="WinTime" label="中奖时间" min-width="140"></el-table-column>
           <el-table-column prop="WinCode" label="中奖券码" min-width="100"></el-table-column>
          <el-table-column prop="PrizeType" label="奖品类型" min-width="80">
            <template slot-scope="scope">{{ convertPrizeType(scope.row.PrizeType) }}</template>
          </el-table-column>
          <el-table-column prop="PrizeCode" label="奖品编号" min-width="80"></el-table-column>
          <el-table-column prop="PrizeName" label="奖品名称" min-width="140"></el-table-column>
          <el-table-column prop="ExpiredTime" label="过期时间" min-width="140"></el-table-column>
          <el-table-column prop="UserID" label="用户ID" min-width="80"></el-table-column>
          <el-table-column prop="UserName" label="用户名称" min-width="80"></el-table-column>
          <el-table-column prop="UserMobile" label="用户手机号" min-width="100"></el-table-column>
          <el-table-column prop="Receiver" label="收货人" min-width="80"></el-table-column>
          <el-table-column prop="ReceiverPhone" label="收货人手机号" min-width="100"></el-table-column>
          <el-table-column prop="Address" label="收货地址" min-width="120"></el-table-column>
          <el-table-column prop="ReStockeType" label="回库方式" min-width="80">
            <template slot-scope="scope">{{ convertReStockeType(scope.row.ReStockeType) }}</template>
          </el-table-column>
          <el-table-column prop="Status" label="领奖状态" min-width="80">
            <template slot-scope="scope">{{ convertStatus(scope.row.Status) }}</template>
          </el-table-column>
          <el-table-column fixed="right" label="操作" min-width="180">
            <template slot-scope="scope">
              <el-button
                v-if="
                  scope.row.PrizeType == 1 &&
                    scope.row.Status != 2 &&
                    scope.row.Status != 3 &&
                    scope.row.Status != 4 &&
                    checkPermission('WinRecord_BackToStore')
                "
                @click="backtoStore(scope.row.ID)"
                type="text"
                size="small"
                >【回库】</el-button
              >
              <el-button
                v-if="
                  scope.row.PrizeType == 1 &&
                    scope.row.Status != 0 &&
                    scope.row.Status != 2 &&
                    scope.row.Status != 3 &&
                    scope.row.Status != 4 &&
                    checkPermission('WinRecord_UpdateExpress')
                "
                @click="expDialog(scope.row.ID)"
                type="text"
                size="small"
                >【发货】</el-button
              >
              <el-button v-if="checkPermission('WinRecord_GetOperateRecord')" @click="getOperateRecord(scope.row.ID)" type="text" size="small"
                >【操作记录】</el-button
              >
              <el-button
                v-if="scope.row.PrizeType == 1 && (scope.row.Status == 2 || scope.row.Status == 4)"
                @click="showExpInfo(scope.row)"
                type="text"
                size="small"
                >【查看物流信息】</el-button
              >
              <el-button v-if="scope.row.PrizeType == 1 && scope.row.Status == 3" @click="backStoreDesc(scope.row)" type="text" size="small"
                >【查看回库说明】</el-button
              >
            </template>
          </el-table-column>
        </el-table>
        <pagination v-show="table.total > 0" :total="table.total" :page.sync="table.pageIndex" :limit.sync="table.pageSize" @pagination="paginationFunc" />
      </div>
      <!-- 发货-->
      <el-dialog :title="ExpData.FormTitle" :visible.sync="dialogExpVisible" width="60%">
        <div class>
          <el-form :model="ExpData" ref="Form" label-width="100px" :rules="formRules">
            <el-form-item label="快递公司" prop="ExpCode">
              <el-select v-model="ExpData.ExpressItem" style="width:50%" filterable placeholder="请选择">
                <el-option
                  v-for="item in expOptions"
                  :key="item.CompanyCode"
                  :label="item.CompanyName"
                  :value="item.CompanyCode + '_' + item.CompanyName"
                ></el-option>
              </el-select>
            </el-form-item>
            <el-form-item label="快递单号" prop="ExpNo">
              <el-input v-model.trim="ExpData.ExpNo" style="width:50%"></el-input>
            </el-form-item>
          </el-form>
        </div>
        <span slot="footer" class="dialog-footer">
          <el-button @click="dialogExpVisible = false">取 消</el-button>
          <el-button type="primary" @click="btnExp">确 定</el-button>
        </span>
      </el-dialog>
      <!--操作流程-->
      <el-dialog :title="'操作流程'" :visible.sync="dialogOPVisible" width="60%">
        <div class>
          <el-table v-loading="tableOP.listLoading" :data="tableOP.pageData" ref="multipleTable" border style="width: 99%">
            <!-- <el-table-column label="序号" width="60" prop="ID">
              <template slot-scope="scope">{{scope.$index+1}}</template>
            </el-table-column>-->
            <el-table-column prop="OptionTime" label="操作时间" width="140"></el-table-column>
            <el-table-column prop="ActionName" label="动作" width="140"></el-table-column>
            <el-table-column prop="OptionUserName" label="操作人" min-width="60"></el-table-column>
          </el-table>
        </div>
      </el-dialog>
      <!--查看物流信息-->
      <el-dialog :title="'物流信息'" :visible.sync="dialogExpInfoVisible" width="60%">
        <div class="app-container">
          <el-form v-model="formData" label-width="100px">
            <el-form-item label="快递公司：" prop="ExpComany">{{ formData.ExpComany }}</el-form-item>
            <el-form-item label="快递单号：" prop="ExpNo">{{ formData.ExpNo }}</el-form-item>
            <el-form-item label="物流信息：">
              <div class="express-follow">
                <el-timeline>
                  <el-timeline-item v-for="(item, index) in formData.ExpressFollow" :key="index" :timestamp="item.FollowTime">{{
                    item.ExpressConetext
                  }}</el-timeline-item>
                </el-timeline>
              </div>
            </el-form-item>
          </el-form>
        </div>
      </el-dialog>
    </div>
    <el-dialog title="提示" :visible.sync="dialogVisible" width="600px" :close-on-click-modal="false">
      {{ this.dialogText }}
      <span slot="footer" class="dialog-footer">
        <el-button type="primary" @click="openDownLoadPage" size="small">查看下载列表</el-button>
      </span>
    </el-dialog>
  </div>
</template>

<script>
import config from "@/utils/config";
import Pagination from '@/components/Pagination' // Secondary package based on el-pagination
import {
  getExpressByCode,
  updateExpressApi,
  backtoStoreApi,
  getOperateRecordApi,
  getExpressCompanyApi,
  getByIDApi,
  getSelectListApi,
} from '@/api/lottery/winrecord'

import { getWinRecordPageList, exportWinRecordList,getAllMission,
   } from '@/api/lottery/mission'

export default {
  components: { Pagination },
  props:{
    isShowVPrize: {
      type: Boolean,
      default: process.env.VUE_APP_ISSHOW_VPRIZE=='1',
    },    
  },
  data() {
    return {
      searchData: {
        LotteryType: 10,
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
      dialogExpInfoVisible: false,
      ExpData: { ExpNo: '' },
       allLotterys: [],
      dialogOPVisible: false,
      tableOP: {
        pageData: [],
        listLoading: true,
      },
      expOptions: [],
      expOptions_2: [],
      lotteryID: 0,
      dialogText: '请等待一段时间后去下载页面下载',
    }
  },
  created() {
    this.initAllLotterys();
    var productID = this.$route.query.productID
    if (productID) {
      this.getTableData({ productID: productID })
    } else {
      if (this.$route.query.lotteryID) {
        this.searchData.LotteryID = this.$route.query.lotteryID
      }
      this.getList()
    }
    this.getExpressCompany()
  },
  mounted() {
    // this.getActivity()
  },
  methods: {
     async lotterySearch(val){
       let req ={};
       if(val){
         req.Keyword = val;
       }
       if (this.$route.query.mallID) {
      this.searchData.mallID = this.$route.query.mallID;
    }
      let res = await getAllMission(req);
      if (res.d) {
        this.allLotterys = res.d;
      }
    },
    async initAllLotterys() {
      let req={All:1};
       if (this.$route.query.mallID) {
      this.searchData.mallID = this.$route.query.mallID;
    }
      let res = await getAllMission(req);
      if (res.d) {
        this.allLotterys = res.d;
      }
    },
    openDownLoadPage() {
      window.open('https://' + config.mpHost + '/Export/ExportExcelList?mallId=' + this.$route.query.mallID)
    },
    exportFuc() {
      this.Export()
    },
    async Export() {
      if (this.searchData.DateTime) {
        this.searchData.CreateStartTime = this.searchData.DateTime[0]
        this.searchData.CreateEndTime = this.searchData.DateTime[1]
      } else {
        this.searchData.CreateStartTime = null
        this.searchData.CreateEndTime = null
      }

      this.searchData.pageIndex = this.table.pageIndex
      this.searchData.pageSize = this.table.pageSize
      let res = await exportWinRecordList(this.searchData)
      this.dialogText = res.e
      this.dialogVisible = true
    },
    async backStoreDesc(row) {
      this.$alert(row.RemarkBack, '回库说明', { showConfirmButton: false })
    },
    async showExpInfo(row) {
      this.formData = row
      let res = await getExpressByCode({ ExpNo: row.ExpNo, CompanyCode: row.CompanyCode })
      this.dialogExpInfoVisible = true
      console.log(res)
      if (res.m == 1) {
        this.formData.ExpressFollow = res.d.ExpressFollowList
        this.formData.ExpComany = res.d.CompanyName
      }
    },
    async activityChange(e) {
      this.searchData.LotteryID = e
    },
    async getActivity() {
      let res = await getSelectListApi({})
      if (res.m == 1) {
        this.activities = res.d
        if (this.lotteryID) {
          this.searchData.ID = this.lotteryID
        }
      }
    },
    async getExpressCompany() {
      let res = await getExpressCompanyApi({})
      this.expOptions_2 = res.d
    },
    async getOperateRecord(id) {
      this.dialogOPVisible = true
      let res = await getOperateRecordApi({ id: id })
      if (res.d) {
        this.tableOP.pageData = res.d
      }
      this.tableOP.listLoading = false
    },
    async backtoStore(id) {
      this.$prompt('填写原因:', '', {
        inputValidator: value => {
          if (!value) {
            return '输入不能为空'
          }
        },
        confirmButtonText: '递交',
        inputErrorMessage: '原因必填',
        inputPlaceholder: '原因（必填）',
      })
        .then(async ({ value }) => {
          var res = await backtoStoreApi({ ID: id, RemarkBack: value })
          if (res.m == 1) {
            this.$message.success('回库成功')
            this.getList()
          } else {
            this.$message.error(res.e)
          }
        })
        .catch(async () => {})
    },
    async expDialog(id) {
      let res = await getByIDApi({ id: id })
      if (res.d) {
        this.ExpData.ExpNo = res.d.ExpNo
        this.ExpData.ExpCode = res.d.ExpCode
      }
      this.ExpData.ID = id

      this.expOptions = this.expOptions_2
      this.dialogExpVisible = true
    },
    async btnExp() {
      this.$refs.Form.validate(valid => {
        if (valid) {
          this.ExpData.CompanyCode = this.ExpData.ExpressItem.split('_')[0]
          this.ExpData.ExpComany = this.ExpData.ExpressItem.split('_')[1]
          console.log(this.ExpData)
          this.updateExpress()
        }
      })
    },
    async updateExpress() {
      let res = await updateExpressApi(this.ExpData)
      if (res.m == 1) {
        this.dialogExpVisible = false
        this.$message.success('发货成功')
        this.getList()
      } else {
        this.$message.success('发货失败')
      }
    },
    convertStatus(satus) {
      switch (satus) {
        case 0:
          return '未领取'
          break
        case 1:
          return '已领取'
          break
        case 2:
          return '已发货'
          break
        case 3:
          return '已回库'
          break
        case 4:
          return '已完成'
          break
        default:
          return '已过期'
          break
      }
    },
    convertReStockeType(reStockeType) {
      switch (reStockeType) {
        case 1:
          return '手动回库'
          break
        case 2:
          return '过期回库'
          break
        default:
          return ''
          break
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
    convertStockEventType(state) {
      switch (state) {
        case 1:
        case 2:
        case 5:
          return '增加'
        default:
          return '减少'
      }
    },
    searchFuc() {
      this.table.pageIndex = 1
      this.table.listLoading = true
      this.table.listLoading = true
      this.getList()
    },
    clear() {
      this.searchData.DateTime = null
      this.searchData.LotteryID = ''
      this.searchData.LotteryName = ''
      this.searchData.PrizeType = ''
      this.searchData.Code = ''
      this.searchData.Name = ''
      this.searchData.UserID = ''
      this.searchData.UserName = ''
      this.searchData.UserMobile = ''
      this.searchData.Status = ''
      this.searchData.ReStockeType = ''
      this.searchData = Object.assign({}, this.searchData)
    },
    async getList() {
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
      let res = await getWinRecordPageList(data)
      if (res.d) {
        this.table.pageData = res.d.DataList
        this.table.total = res.d.TotalCount
      } else {
        this.table.pageData = []
        this.table.total = 0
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