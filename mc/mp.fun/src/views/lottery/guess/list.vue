<template>
  <div class="app-container">
    <!-- title -->
    <!-- 容器 -->
    <div class="pg-box">
      <el-form ref="form" label-width="140px">
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="发布时间">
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
            <el-form-item label="操作人">
              <el-input v-model="searchData.Updator" placeholder="操作人账号"></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="8">
           <el-form-item label="活动">
              <el-select v-model="searchData.LotteryID" placeholder="请输入活动名称或活动ID" filterable :filter-method="lotterySearch" clearable style="width: 100%">
                <el-option
                  v-for="item in searchLotterys"
                  :key="item.Code"
                  :label="item.Code+'_'+item.Name"
                  :value="item.Code"
                ></el-option> </el-select
            ></el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="活动状态">
              <el-select v-model="searchData.Status" clearable placeholder="请选择">
                <el-option :value="0" label="未发布"></el-option>
                <el-option :value="1" label="已发布"></el-option>
                <el-option :value="2" label="已下架"></el-option>
                <el-option :value="3" label="已完成"></el-option>
              </el-select>
            </el-form-item>
          </el-col>
           <el-col :span="8">
            <el-form-item label="开奖状态">
              <el-select v-model="searchData.PrizeStatus" clearable placeholder="请选择">
                <el-option :value="1" label="未开奖"></el-option>
                <el-option :value="2" label="已开奖"></el-option>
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
        <el-button
          v-if="checkPermission('Guess_Add')"
          type="primary"
          @click="addDialog"
          class="mg-b-10"
          icon="el-icon-plus"
        >新增活动</el-button>
        <el-table
          v-loading="table.listLoading"
          :data="table.pageData"
          ref="multipleTable"
          border
          style="width: 99%"
        >
          <el-table-column prop="ID" label="活动ID" min-width="80"></el-table-column>
          <el-table-column prop="Name" label="活动名称" min-width="140"></el-table-column>
          <el-table-column prop="PublishTime" label="发布时间" width="140"></el-table-column>
          <el-table-column prop="StartTime" label="活动时间" min-width="140">
            <template slot-scope="scope">
              <p>{{scope.row.StartTime}}</p>
              <p>{{scope.row.EndTime}}</p>
            </template>
          </el-table-column>
          <el-table-column prop="JoinEndTime" label="参与截止时间" min-width="100">
             <template slot-scope="scope">
              <p>{{scope.row.JoinEndTime}}</p>
            </template>
          </el-table-column>
          <el-table-column prop="TotalPrizeCount" label="奖品总数" min-width="80"></el-table-column>
          <el-table-column prop="JoinCount" label="参与人数" min-width="80"></el-table-column>
          <el-table-column prop="IncomeBonus" label="积分消耗数" min-width="80"></el-table-column>

          <el-table-column prop="WinCount" label="中奖人数" min-width="80"></el-table-column>
          <el-table-column prop="Status" label="活动状态" min-width="80">
            <template slot-scope="scope">{{convertStatus(scope.row.Status)}}</template>
          </el-table-column>
           <el-table-column prop="PrizeStatus" label="开奖状态" min-width="80">
            <template slot-scope="scope">{{
              convertPrizeStatus(scope.row.PrizeStatus)
            }}</template>
          </el-table-column>
          <el-table-column prop="UpdateTime" label="最后操作时间" min-width="140">
            <template slot-scope="scope">{{converTime(scope.row)}}</template>
          </el-table-column>
          <el-table-column prop="Updator" label="操作人" min-width="100">
            <template slot-scope="scope">{{converUpdator(scope.row)}}</template>
          </el-table-column>
          <el-table-column fixed="right" label="操作" min-width="160">
            <template slot-scope="scope">
              <el-button
                v-if="checkPermission('Guess_Publish') && scope.row.IsAttainCondition==false &&(scope.row.Status == 0||scope.row.Status == 2)"
                @click="publishOp(scope.row.ID)"
                type="text"
                size="small"
              >【发布】</el-button>
              <el-button
                v-if="checkPermission('Guess_ShelfOff')&&scope.row.Status==1"
                @click="shelfOffOp(scope.row.ID)"
                type="text"
                size="small"
              >【下架】</el-button>
              <el-button
                v-if="scope.row.Status==2 && checkPermission('Guess_Close')"
                @click="confirmCloseGuess(scope.row.ID)"
                type="text"
                size="small"
              >【关闭】</el-button>
              <el-dropdown>
                <span class="el-dropdown-link">
                  操作
                  <i class="el-icon-arrow-down el-icon--right"></i>
                </span>
                <el-dropdown-menu slot="dropdown">
                  <el-dropdown-item>
                    <el-button
                      v-if="scope.row.Status!=3 && scope.row.PrizeStatus==1 && checkPermission('Guess_Add')"
                      @click="updateOp(scope.row)"
                      type="text"
                      size="small"
                    >【编辑】</el-button>
                  </el-dropdown-item>
                  <el-dropdown-item>
                    <el-button
                    v-if="scope.row.Status==3 || scope.row.PrizeStatus!=1"
                      @click="findDetail(scope.row.ID)"
                      type="text"
                      size="small"
                    >【详情】</el-button>
                  </el-dropdown-item>
                  <el-dropdown-item>
                    <el-button
                      v-if="scope.row.Status!=3 && checkPermission('Guess_Add') && scope.row.IsAttainCondition==false"
                      @click="updateOp(scope.row,true)"
                      type="text"
                      size="small"
                    >【奖池列表】</el-button>
                  </el-dropdown-item>
                  <el-dropdown-item>
                    <el-button
                      v-if="scope.row.Status==0 && checkPermission('Guess_Del')"
                      @click="confirmDelGuess(scope.row.ID)"
                      type="text"
                      size="small"
                    >【删除】</el-button>
                  </el-dropdown-item>
                  <el-dropdown-item>
                    <el-button
                      v-if="(scope.row.Status==2||scope.row.Status==3)"
                      @click="showShelf(scope.row.ShelfOffReason)"
                      type="text"
                      size="small"
                    >【下架说明】</el-button>
                  </el-dropdown-item>
                  <el-dropdown-item>
                    <el-button
                      v-if="checkPermission('Guess_Copy')"
                      @click="copyGuess(scope.row.ID)"
                      type="text"
                      size="small"
                    >【复制】</el-button>
                  </el-dropdown-item>
                  <el-dropdown-item>
                    <el-button
                      v-if="scope.row.Status!=3"
                      @click="copy(scope.row.GuessUrl,$event)"
                      type="text"
                      size="small"
                    >【复制链接】</el-button>
                  </el-dropdown-item>
                  <el-dropdown-item>
                    <el-button
                      v-if="scope.row.Status!=0 && scope.row.PrizeStatus==2"
                      @click="getWinList(scope.row.ID)"
                      type="text"
                      size="small"
                    >【中奖记录】</el-button>
                  </el-dropdown-item>
                  <el-dropdown-item>
                    <el-button
                      v-if="scope.row.Status!=0"
                      @click="redirectDrawList(scope.row.ID)"
                      type="text"
                      size="small"
                    >【参与记录】</el-button>
                  </el-dropdown-item>
                  <el-dropdown-item>
                    <el-button
                      v-if="scope.row.Status!=0"
                      @click="redirecChanceOperateList(scope.row.ID)"
                      type="text"
                      size="small"
                    >【机会操作记录】</el-button>
                  </el-dropdown-item>
                </el-dropdown-menu>
              </el-dropdown>
            </template>
          </el-table-column>
        </el-table>
        <pagination
          v-show="table.total > 0"
          :total="table.total"
          :page.sync="table.pageIndex"
          :limit.sync="table.pageSize"
          @pagination="paginationFunc"
        />
        <el-dialog
          title="调整配额"
          :visible.sync="dialogPrizeCountVisible"
          style="width:50%;margin:0 auto"
        >
          <el-form :model="formData">
            <el-form-item label-width="100px" label="奖品数量">{{formData.PrizeCount}}</el-form-item>
            <el-form-item label-width="100px" label="中奖人数">{{formData.UsedChance}}</el-form-item>
            <el-form-item label="调整配额" label-width="100px">
              <el-input-number v-model="formData.ChangeCount"></el-input-number>
            </el-form-item>
          </el-form>
          <div slot="footer" class="dialog-footer">
            <el-button @click="dialogPrizeCountVisible = false">取 消</el-button>
            <el-button type="primary" @click="saveChangePrizeCount">确 定</el-button>
          </div>
        </el-dialog>
      </div>
    </div>
  </div>
</template>

<script>
import Pagination from '@/components/Pagination'
import { getGuessList,publish,deleteGuess,shelfOff,closeGuess,copyGuess,getAllLotteryGuess } from '@/api/lottery/guess'
import handleClipboard from '@/utils/clipboard'
export default {
  components: { Pagination },
  data() {
    return {
      searchData: { mallID: 10008 },
      formData: {}, //表单数据
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: true,
      },
      formRules: {
        Content: [{ required: true, message: '请输入内容', trigger: 'blur' }],
      },
      dialogVisible1: false,
      dialogPrizeCountVisible: false,
      searchLotterys: [],
    }
  },
  created() {
    this.getList()
    this.initSearchLotterys();
  },
  mounted() {},
  methods: {
    copy(text, event) {
      handleClipboard(text, event)
    },
    async copyGuess(id) {
     let res = await copyGuess({ ID: id })
     if(res.d>0){
        this.$router.push({ name: 'GuessAdd', query: { id: res.d, mallID: this.$route.query.mallID} })
     }
    },
    showShelf(msg) {
      this.$alert(msg, '下架原因', {
        confirmButtonText: '确定',
        callback: action => {},
      })
    },
    async confirmDelGuess(id) {
      this.$confirm('活动尚未发布，删除后该活动无法恢复，是否确认删除', '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      })
        .then(() => {
          this.deleteGuess(id)
        })
        .catch(() => {})
    },
    async deleteGuess(id) {
      let res = await deleteGuess({ ID: id })
      if (res.m == 1) {
        this.$message.success('删除成功')
        this.getList()
      } else {
        this.$message.error(res.e)
      }
    },
    async initSearchLotterys() {
      let req={};
      if(this.$route.query.mallID){
        req.mallID = this.$route.query.mallID
      }
      let res = await getAllLotteryGuess(req);
      if (res.d) {
        this.searchLotterys = res.d;
      }
    },
         async lotterySearch(val){
       let req ={};
       if(val){
         req.Keyword = val;
       }
       if (this.$route.query.mallID) {
      req.mallID = this.$route.query.mallID;
    }
      let res = await getAllLotteryGuess(req);
      if (res.d) {
        this.searchLotterys = res.d;
      }
    },
    async confirmCloseGuess(id) {
      this.$confirm('关闭后该活动状态变更为已完成，是否确认关闭', '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      })
        .then(() => {
          this.closeGuess(id)
        })
        .catch(() => {})
    },
    async closeGuess(id) {
      let res = await closeGuess({ ID: id })
      if (res.m == 1) {
        this.$message.success('关闭成功')
        this.getList()
      } else {
        this.$message.error(res.e)
      }
    },
    async saveChangePrizeCount() {
      let res = await changeCountApi(this.formData)
      if (res.m == 1) {
        this.dialogPrizeCountVisible = false
        this.$message.success('调整成功')
        this.getList()
      } else {
        this.$message.error(res.e)
      }
    },
    async showPrizeCount(row) {
      this.dialogPrizeCountVisible = true
      let res = await getByIDApi({ id: row.ID })
      this.formData = res.d
    },
    convertStatus(status) {
      switch (status) {
        case 1:
          return '已发布'
          break
        case 2:
          return '已下架'
          break
        case 3:
          return '已完成'
          break
        default:
          return '未发布'
          break
      }
    },
    convertPrizeStatus(status) {
      switch (status) {
        case 1:
          return "未开奖";
          break;
        case 2:
          return "已开奖";
          break;
        default:
          return "";
          break;
      }
    },
    converTime(data) {
      if (data.UpdateTime) {
        return data.UpdateTime
      } else {
        return data.CreateTime
      }
    },
    converUpdator(data) {
      if (data.Updator) {
        return data.Updator
      } else {
        return data.Creator
      }
    },
    getWinList(id) {
      this.$router.push({ name: 'GuessWinList', query: { lotteryID: id, mallID: this.$route.query.mallID, lotteryType: 6 } })
    },
    //下架
    async shelfOffOp(id) {
      this.$prompt('填写下架原因:', '', {
        inputValidator: value => {
          if (!value) {
            return '输入不能为空'
          }
          if (value.length > 20) {
            return '限制20个字符'
          }
        },
        confirmButtonText: '递交',
        inputErrorMessage: '下架原因必填',
        inputPlaceholder: '下架原因（必填）',
      })
        .then(async ({ value }) => {
          var res = await shelfOff({ ID: id, ShelfOffReason: value })
          if (res.m == 1) {
            this.$message.success('下架成功')
            this.getList()
          } else {
            this.$message.error(res.e)
          }
        })
        .catch(async () => {})
    },
    updateOp(row,isPrizeList=false) {
      if (row.Status == 1) {
        this.$confirm('该活动已发布, 请谨慎编辑', '提示', {
          confirmButtonText: '确定',
          cancelButtonText: '取消',
          type: 'warning',
        })
          .then(() => {
            this.redirectAdd(row.ID,isPrizeList)
          })
          .catch(() => {})
      } else {
        this.redirectAdd(row.ID,isPrizeList)
      }
    },
    redirectAdd(id,isPrizeList) {
      if(isPrizeList){
        this.$router.push({ name: 'GuessAdd', query: { id: id, mallID: this.$route.query.mallID,isPrizeList:'true' } })
      }else{
        this.$router.push({ name: 'GuessAdd', query: { id: id, mallID: this.$route.query.mallID } })
      }
      
    },
    redirectDrawList(id) {
       this.$router.push({ name: 'GuessDrawList', query: { lotteryID: id, mallID: this.$route.query.mallID } })
    },
    redirecChanceOperateList(id) {
       this.$router.push({ name: 'ChanceOperateList', query: { lotteryID: id, mallID: this.$route.query.mallID } })
    },
    //详情
    findDetail(id) {
      this.$router.push({ name: 'GuessAdd', query: { id: id, isDetail: 'true', mallID: this.$route.query.mallID } })
    },
    async publishOp(id) {
      let res = await publish({ id: id })
      if (res.m == 1) {
        this.$message.success('发布成功')
      } else {
        this.$message.error(res.e)
      }
      this.getList()
    },
    rowSelected(e) {},
    test() {
      this.$refs.prizeRef.showDialog()
    },

    addDialog() {
      this.$router.push({ name: 'GuessAdd', query: { mallID: this.$store.getters.mallInfo.MallID } })
    },
    convertPrizeType(state) {
      switch (state) {
        case 1:
          return '实物'
        case 2:
          return '虚拟商品'
        case 3:
          return '券'
        default:
          return '积分'
      }
    },
    searchFuc() {
      this.table.pageIndex = 1
      this.table.listLoading = true
      this.getList()
    },
    clear(){
      this.searchData.DateTime=null
      this.searchData.Updator=""
      this.searchData.LotteryID=""
      this.searchData.LotteryName=""
      this.searchData.Status=""
      this.searchData.PrizeStatus=""
      this.searchData = Object.assign({}, this.searchData)

    },
    async getList() {
      if (this.searchData.DateTime) {
        this.searchData.PublishStartTime = this.searchData.DateTime[0]
        this.searchData.PublishEndTime = this.searchData.DateTime[1]
      } else {
        this.searchData.PublishStartTime = ''
        this.searchData.PublishEndTime = ''
      }      
      this.searchData.pageIndex = this.table.pageIndex
      this.searchData.pageSize = this.table.pageSize
      this.getTableData(this.searchData)
    },
    async getTableData(data) {
      let res = await getGuessList(data)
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