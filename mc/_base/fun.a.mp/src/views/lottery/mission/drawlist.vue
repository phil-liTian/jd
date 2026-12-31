<template>
  <div class="app-container">
    <!-- title -->
    <div class="pg-box">
      <el-form ref="form" label-width="140px">
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="参与时间">
              <el-date-picker
                v-model="searchData.DateTime"
                type="daterange"
                range-separator="至"
                style="width: 100%"
                value-format="yyyy-MM-dd"
              ></el-date-picker>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="活动">
              <el-select v-model="searchData.LotteryID" placeholder="请输入活动名称或活动ID" filterable :filter-method="lotterySearch"  clearable style="width: 100%">
                <el-option
                  v-for="item in  searchLotterys"
                  :key="item.Code"
                  :label="item.Code+'_'+item.Name"
                  :value="item.Code"
                ></el-option>
              </el-select>
            </el-form-item>
          </el-col>
          <!-- <el-col :span="8">
            <el-form-item label="活动名称">
              <el-input v-model="searchData.LotteryName" placeholder="活动名称"></el-input>
            </el-form-item>
          </el-col> -->

          <el-col :span="8">
            <el-form-item label="中奖状态">
              <el-select
                v-model="searchData.WinStatus"
                style="width: 100%"
                clearable
                placeholder="请选择"
              >
                <el-option :value="0" label="未中奖"></el-option>
                <el-option :value="1" label="已中奖"></el-option>
              </el-select>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="开奖状态">
              <el-select
                v-model="searchData.PrizeStatus"
                style="width: 100%"
                clearable
                placeholder="请选择"
              >
                <el-option :value="1" label="未开奖"></el-option>
                <el-option :value="2" label="已开奖"></el-option>
                <el-option :value="3" label="开奖中"></el-option>
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="用户ID">
              <el-input
                v-model="searchData.UserID"
                oninput="value=value.replace(/[^\d]/g,'')"
                placeholder="用户ID"
              ></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="用户名称">
              <el-input v-model="searchData.UserName" placeholder="用户名称"></el-input>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="用户手机号">
              <el-input v-model="searchData.Mobile" placeholder="手机号"></el-input>
            </el-form-item>
          </el-col>
        </el-row>

        <el-form-item>
          <el-button type="primary" @click="searchFuc" icon="el-icon-search"
            >搜索</el-button
          >
          <el-button type="primary" @click="clear" icon="el-icon-clear">重置</el-button>
        </el-form-item>
      </el-form>
      <div>
        <el-button type="primary" class="table-top-btn mg-b-10" @click="exportFuc"
          >导出记录</el-button
        >
        <el-table
          v-loading="table.listLoading"
          :data="table.pageData"
          ref="multipleTable"
          border
          style="width: 99%"
        >
          <el-table-column prop="LotteryID" label="活动ID" width="80"></el-table-column>
          <el-table-column prop="LotteryName" label="活动名称" width="140">
          </el-table-column>
          <el-table-column
            prop="JoinTime"
            label="参与时间"
            min-width="140"
          ></el-table-column>
          <el-table-column prop="PrizeStatus" label="开奖状态" min-width="80">
            <template slot-scope="scope">{{
              convertPrizeStatus(scope.row.PrizeStatus)
            }}</template>
          </el-table-column>
          <el-table-column
            prop="PrizeTime"
            label="开奖时间"
            min-width="140"
          ></el-table-column>
          <el-table-column prop="WinStatus" label="中奖状态" min-width="80">
            <template slot-scope="scope">{{
              convertWinStatus(scope.row.WinStatus,scope.row.PrizeStatus)
            }}</template>
          </el-table-column>
          <el-table-column prop="UserID" label="用户ID" min-width="80"></el-table-column>
          <el-table-column
            prop="UserName"
            label="用户名称"
            min-width="80"
          ></el-table-column>
          <el-table-column
            prop="Mobile"
            label="用户手机号"
            min-width="80"
          ></el-table-column>
          <el-table-column
            prop="ChanceCouponCount"
            label="机会券数量"
            min-width="80"
          ></el-table-column>
          <el-table-column
            prop="Op"
            label="机会券获取明细"
            min-width="80"
          ><template slot-scope="scope">
              <el-button
                      @click="showDetail(scope.row.LotteryID,scope.row.UserID,scope.row.MallID)"
                      type="text"
                      size="small"
                      >查看</el-button
                    >
            </template></el-table-column>
        </el-table>

        <pagination
          v-show="table.total > 0"
          :total="table.total"
          :page.sync="table.pageIndex"
          :limit.sync="table.pageSize"
          @pagination="paginationFunc"
        />
      </div>
    </div>
    <el-dialog
      title="提示"
      :visible.sync="dialogVisible"
      width="600px"
      :close-on-click-modal="false"
    >
      {{ this.dialogText }}
      <span slot="footer" class="dialog-footer">
        <el-button type="primary" @click="openDownLoadPage" size="small"
          >查看下载列表</el-button
        >
      </span>
    </el-dialog>
    <el-dialog
      title="机会券获取明细"
      :visible.sync="dialogChanceDetailVisible"
      width="600px"
      :close-on-click-modal="false"
    >
      <el-table
        v-loading="detailTable.listLoading"
        :data="detailTable.pageData"
        ref="multipleTable"
        border
        style="width: 99%"
      >
        <el-table-column prop="TriggerTime" label="获取时间" width="140"></el-table-column>
        <el-table-column prop="MissionID" label="来源任务ID" width="100"></el-table-column>
        <el-table-column
          prop="MissionName"
          label="来源任务名称"
          width="100"
        ></el-table-column>
        <el-table-column prop="Count" label="获取数量" width="80"></el-table-column>
        <el-table-column prop="CouponNo" label="机会券码" width="140"></el-table-column>
      </el-table>

      <pagination
        v-show="detailTable.total > 0"
        :total="detailTable.total"
        :page.sync="detailTable.pageIndex"
        :limit.sync="detailTable.pageSize"
        @pagination="detailPaginationFunc"
      />
    </el-dialog>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination"; // Secondary package based on el-pagination
import config from "@/utils/config";
import {
  getDrawRecordPageList,
  exportDrawRecordList,
  getAllMission,
  getAllLotteryMission,
  getMissionJoinDetailRecordPageList,
} from "@/api/lottery/mission";

export default {
  components: { Pagination },
  data() {
    return {
      searchData: { MallID: this.$route.query.mallID, LotteryType: 10 },
      formData: {}, //表单数据
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: true,
      },
      detailTable: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: true,
      },
       searchLotterys: [],
      dialogVisible: false,
      dialogText: "请等待一段时间后去下载页面下载",
      dialogChanceDetailVisible: false,
      searchDetail:{LotteryID:0,
      UserID:0,
      MallID: this.$route.query.mallID,
      LotteryType: 10,
        pageIndex: 1,
        pageSize: 10,},
      
    };
  },
  created() {
    this.initSearchLotterys();
    this.getList();
  },
  mounted() {},
  methods: {
    async showDetail(lotteryId,userId,mallId){
      this.searchDetail.LotteryID = lotteryId;
       this.searchDetail.UserID = userId;
        this.searchDetail.MallID = mallId;
      this.dialogChanceDetailVisible = true;
      this.getDetailList();
    },
    async initSearchLotterys() {
      let req={};
      if(this.$route.query.mallID){
        req.mallID = this.$route.query.mallID
      }
      let res = await getAllMission(req);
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
      let res = await getAllMission(req);
      if (res.d) {
        this.searchLotterys = res.d;
      }
    },
    openDownLoadPage() {
      window.open(
        "https://" +
          config.mpHost +
          "/Export/ExportExcelList?mallId=" +
          this.$route.query.mallID
      );
    },
    exportFuc() {
      this.Export();
    },
    async Export() {
      if (this.searchData.DateTime) {
        this.searchData.CreateStartTime = this.searchData.DateTime[0];
        this.searchData.CreateEndTime = this.searchData.DateTime[1];
      } else {
        this.searchData.CreateStartTime = null;
        this.searchData.CreateEndTime = null;
      }

      this.searchData.pageIndex = this.table.pageIndex;
      this.searchData.pageSize = this.table.pageSize;
      let res = await exportDrawRecordList(this.searchData);
      this.dialogText = res.e;
      this.dialogVisible = true;
    },
    async getPassRecord(id) {
      this.$router.push({
        name: "PassRecordList",
        query: { drawrecordID: id, mallID: this.$route.query.mallID },
      });
    },
    convertPrizeStatus(state) {
      switch (state) {
        case 1:
          return "未开奖";
            case 2:
          return "已开奖";
            case 3:
          return "开奖中";
       default:
          return "未开奖";
      }
    },
    convertWinStatus(state,PrizeStatus) {
      if(PrizeStatus!=2){
        return "";
      }
      switch (state) {
        case 1:
          return "已中奖";
       default:
          return "未中奖";
      }
    },
    async getDetailList() {
       this.detailTable.listLoading = true;
       this.searchDetail.pageIndex = this.detailTable.pageIndex;
       this.searchData.pageSize = this.detailTable.pageSize;
      let res = await getMissionJoinDetailRecordPageList(this.searchDetail);
      if (res.d) {
        this.detailTable.pageData = res.d.DataList;
        this.detailTable.total = res.d.TotalCount;
      } else {
        this.detailTable.pageData = [];
        this.detailTable.total = 0;
      }
      this.detailTable.listLoading=false;
    },
    searchFuc() {
      this.table.pageIndex = 1;
      this.table.listLoading = true;
      this.getList();
    },
    clear() {
      this.searchData.DateTime = null;
      this.searchData.LotteryID = "";
      this.searchData.LotteryName = "";
      this.searchData.WinStatus = "";
      this.searchData.PrizeStatus = "";
      this.searchData.UserID = "";
      this.searchData.UserName = "";
      this.searchData.Mobile = "";
      this.searchData = Object.assign({}, this.searchData);
    },
    async getList() {
      if (this.searchData.DateTime) {
        this.searchData.JoinStartTime = this.searchData.DateTime[0];
        this.searchData.JoinEndTime = this.searchData.DateTime[1];
      } else {
        this.searchData.JoinStartTime = null;
        this.searchData.JoinEndTime = null;
      }

if( this.$route.query.lotteryID){
   this.searchData.lotteryID = this.$route.query.lotteryID
}
      this.searchData.pageIndex = this.table.pageIndex;
      this.searchData.pageSize = this.table.pageSize;
      let res = await getDrawRecordPageList(this.searchData);
      if (res.d) {
        this.table.pageData = res.d.DataList;
        this.table.total = res.d.TotalCount;
      } else {
        this.table.pageData = [];
        this.table.total = 0;
      }

      this.table.listLoading = false;
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.getList();
    },
    detailPaginationFunc(e) {
      this.detailTable.pageIndex = e.page;
      this.detailTable.pageSize = e.limit;
      this.detailTable.listLoading = true;
      this.getDetailList();
    },
  },
};
</script>
<style scoped></style>
