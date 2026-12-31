<template>
  <div class="app-container">
    <!-- title -->
    <div class="pg-tit-bar">
      <h1>{{ this.$route.meta.title }}</h1>
      <div class="act"></div>
    </div>
    <div class="pg-box">
      <el-form ref="form" label-width="140px">
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="发放时间">
              <el-date-picker
                v-model="searchData.CreateTime"
                type="daterange"
                range-separator="至"
                style="width: 100%"
                value-format="yyyy-MM-dd"
              ></el-date-picker>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="机会发放订单号">
              <el-input
                v-model="searchData.ChannelOrderNo"
                placeholder="机会发放订单号"
              ></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="用户ID">
              <el-input
                oninput="value=value.replace(/[^\d]/g,'')"
                v-model="searchData.UserID"
                :controls="false"
                placeholder="用户ID"
              ></el-input>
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
              <el-input
                v-model="searchData.UserMobile"
                placeholder="用户手机号"
              ></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="机会发放状态">
              <el-select
                v-model="searchData.SendStatus"
                clearable
                placeholder="机会发放状态"
              >
                <el-option label="发放中" value="1"></el-option>
                <el-option label="成功" value="2"></el-option>
                <el-option label="失败" value="3"></el-option>
              </el-select>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="机会使用状态">
              <el-select
                v-model="searchData.UseStatus"
                clearable
                placeholder="机会使用状态"
              >
                <el-option label="未使用" value="1"></el-option>
                <el-option label="部分使用" value="2"></el-option>
                <el-option label="全部使用" value="3"></el-option>
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="投放渠道">
              <el-select v-model="searchData.ChannelNo" clearable style="width: 100%">
                <el-option
                  v-for="item in channelList"
                  v-if="item.IsShowLine == 0"
                  :key="item.ChannelNo"
                  :label="item.Name"
                  :value="item.ChannelNo"
                ></el-option>
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="渠道业务ID">
              <el-input
                v-model="searchData.ChannelBusinessID"
                placeholder="渠道业务ID"
              ></el-input>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="渠道业务名称">
              <el-input
                v-model="searchData.ChannelBusinessName"
                placeholder="渠道业务名称"
              ></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="活动类型">
              <el-select v-model="searchData.lotteryType" clearable style="width: 100%">
                <el-option
                  v-for="item in lotteryTypeList"
                  :key="item.TypeID"
                  :label="item.TypeName"
                  :value="item.TypeID"
                ></el-option>
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="活动ID">
              <el-input
                v-model="searchData.LotteryID"
                oninput="value=value.replace(/[^\d]/g,'')"
                placeholder="活动ID"
              ></el-input>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="活动名称">
              <el-input
                v-model="searchData.LotteryName"
                placeholder="活动名称"
              ></el-input>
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
        <el-button v-if="checkPermission('ChanceGiveOrderListExport')" type="primary" class="table-top-btn mg-b-10" @click="exportFuc">导出记录</el-button>
        <el-table
          v-loading="table.listLoading"
          :data="table.pageData"
          ref="multipleTable"
          border
          style="width: 99%"
          :header-cell-style="headerCellStyle"
        >
          <el-table-column label="机会发放信息" align="center">
            <el-table-column
              align="center"
              prop="ChannelOrderNo"
              label="机会发放订单号"
              min-width="110"
            ></el-table-column>
            <el-table-column
              align="center"
              prop="CreateTime"
              label="发放时间"
              min-width="140"
            ></el-table-column>
            <el-table-column
              align="center"
              prop="UserID"
              label="用户ID"
            ></el-table-column>
            <el-table-column
              align="center"
              prop="UserName"
              label="用户名称"
              min-width="100"
            ></el-table-column>
            <el-table-column
              align="center"
              prop="UserMobile"
              label="用户手机号"
              min-width="110"
            ></el-table-column>
            <el-table-column
              align="center"
              prop="Count"
              label="机会发放数量"
              min-width="100"
            ></el-table-column>
            <el-table-column
              align="center"
              prop="SendStatus"
              label="机会发放状态"
              min-width="100"
            >
              <template slot-scope="scope">{{
                convertSendStatus(scope.row.SendStatus)
              }}</template></el-table-column
            >
            <el-table-column
              align="center"
              prop="SendDesc"
              label="发放结果说明"
              min-width="100"
              :show-overflow-tooltip="true"
            >
              <template slot-scope="scope">{{
                scope.row.SendStatus === 2 ? "成功" : scope.row.SendDesc
              }}</template>
            </el-table-column>
          </el-table-column>
          <el-table-column label="机会使用情况" align="center">
            <el-table-column
              align="center"
              prop="UseStatus"
              label="机会使用状态"
              min-width="100"
              ><template slot-scope="scope">{{
                convertUseStatus(scope.row.UseStatus)
              }}</template></el-table-column
            >
            <el-table-column align="center" label="机会使用详情" min-width="100">
              <template slot-scope="scope">
                <el-button type="text" size="small" @click="showDetail(scope.row)"
                  >查看</el-button
                >
              </template></el-table-column
            >
          </el-table-column>
          <el-table-column label="渠道业务信息" align="center">
            <el-table-column
              align="center"
              prop="ChannelName"
              label="投放渠道"
            ></el-table-column>
            <el-table-column
              align="center"
              prop="ChannelBusinessID"
              label="渠道业务ID"
              min-width="90"
            ></el-table-column>
            <el-table-column
              align="center"
              prop="ChannelBusinessName"
              label="渠道业务名称"
              min-width="100"
              :show-overflow-tooltip="true"
            ></el-table-column>
          </el-table-column>
          <el-table-column align="center" label="游戏活动信息">
            <el-table-column
              align="center"
              prop="LotteryType"
              label="游戏类型"
              min-width="90"
            >
              <template slot-scope="scope">{{
                convertLotteryType(scope.row.LotteryType)
              }}</template></el-table-column
            >
            <el-table-column
              align="center"
              prop="LotteryID"
              label="活动ID"
            ></el-table-column>
            <el-table-column
              align="center"
              prop="LotteryName"
              label="活动名称"
              min-width="100"
              :show-overflow-tooltip="true"
            ></el-table-column>
            <el-table-column
              align="center"
              prop="LotteryTime"
              label="活动时间"
              min-width="140"
            ></el-table-column>
            <el-table-column align="center" prop="IsClearedByDay" label="次日清零"
              ><template slot-scope="scope">{{
                scope.row.IsClearedByDay === 1 ? "是" : "否"
              }}</template></el-table-column
            >
          </el-table-column>
        </el-table>

        <pagination
          v-show="table.total > 0"
          :total="table.total"
          :page.sync="table.pageIndex"
          :limit.sync="table.pageSize"
          @pagination="paginationFunc"
        />
      </div>
      <el-dialog
        :visible.sync="dialogVisible"
        width="600px"
        :before-close="handleCloseForm"
        :close-on-click-modal="false"
      >
        <span slot="title" class="header-title">
          <div>
            机会使用详情 已使用<span style="color: red">{{ this.dialogTitle }}</span>
          </div>
        </span>
        <div>
          <el-table
            v-loading="dialogTable.listLoading"
            :data="dialogTable.pageData"
            ref="dialogTable"
            border
            style="width: 99%"
          >
            <el-table-column
              align="center"
              prop="TracID"
              label="机会发放订单号"
              min-width="100"
            ></el-table-column>
            <el-table-column align="center" prop="LotteryType" label="游戏类型"
              ><template slot-scope="scope">{{
                convertLotteryType(scope.row.LotteryType)
              }}</template></el-table-column
            >
            <el-table-column
              align="center"
              prop="LotteryName"
              label="活动名称"
            ></el-table-column>
            <el-table-column
              align="center"
              prop="UseTime"
              label="机会使用时间"
              min-width="110"
            ></el-table-column>
            <el-table-column align="center" prop="UseType" label="机会使用类型"
              ><template slot-scope="scope">{{
                convertUseType(scope.row.UseType)
              }}</template></el-table-column
            >
          </el-table>
          <pagination
            v-show="dialogTable.total > 0"
            :total="dialogTable.total"
            :page.sync="dialogTable.pageIndex"
            :limit.sync="dialogTable.pageSize"
            @pagination="dialogTablePaginationFunc"
          />
        </div>
        <span slot="footer" class="dialog-footer">
          <el-button @click="dialogVisible = false" size="small">取 消</el-button>
          <el-button type="primary" @click="dialogVisible = false" size="small"
            >确 定</el-button
          >
        </span>
      </el-dialog>
    </div>
    <el-dialog
      title="提示"
      :visible.sync="tipsDialogVisible"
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
  </div>
</template>

<script>
import config from "@/utils/config";
import Pagination from "@/components/Pagination"; // Secondary package based on el-pagination
import {
  getChanceGiveOrderList,
  getChanceGiveOrderDetailList,
  exportChanceSendList,
} from "@/api/lottery/chancegiveorder";
import { getChanceChannelList } from "@/api/lottery/chancechannel";
import { GetMarketingPlugInTypeList } from "@/api/lottery/globalconfig";
export default {
  components: { Pagination },
  data() {
    return {
      searchData: { MallID: this.$route.query.mallID },
      formData: {}, //表单数据
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: true,
      },
      dialogTable: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: true,
      },
      formRules: {
        Content: [{ required: true, message: "请输入内容", trigger: "blur" }],
      },
      lotteryTypeList: [],
      channelList: [],
      dialogVisible: false,
      tipsDialogVisible:false,
      dialogTitle: "",
      OrderID: null,
    };
  },
  created() {
    this.initLotteryTypeList();
    this.getList();
  },
  mounted() {
    this.getChannelList();
  },
  methods: {
    async initLotteryTypeList() {
      let req = { MallID: this.$route.query.mallID, PubType: 2 };
      let res = await GetMarketingPlugInTypeList(req);
      if (res.d) {
        this.lotteryTypeList = res.d;
      }
    },
    showDetail(row) {
      this.dialogTitle = row.Count - row.RemainCount + "/" + row.Count;
      this.dialogVisible = true;
      this.OrderID = row.ID;
      this.getDetailList();
    },
    handleCloseForm() {
      this.dialogVisible = false;
      this.tipsDialogVisible = false;
    },
    convertLotteryType(state) {
      let lotteryType = this.lotteryTypeList.find(it=>it.TypeID==state);
      if(lotteryType){
        return lotteryType.TypeName;
      }
      return '';
    },
    convertSendStatus(state) {
      switch (state) {
        case 1:
          return "发放中";
        case 2:
          return "成功";
        case 3:
          return "失败";
      }
    },
    convertUseStatus(state) {
      switch (state) {
        case 1:
          return "未使用";
        case 2:
          return "部分使用";
        case 3:
          return "全部使用";
      }
    },
    convertUseType(state) {
      switch (state) {
        case 1:
          return "玩游戏";
        case 2:
          return "次日清零";
        case 3:
          return "撤销发放";
        case 4:
          return "开放平台扣减";
        case 5:
          return "机会扣减";
      }
    },
    openDownLoadPage() {
      window.open(
        "https://" +
          config.mpHost +
          "/Export/ExportExcelList?mallId=" +
          this.$route.query.mallID+"&groupID=6"
      );
    },
    exportFuc() {
      this.Export();
    },
    async Export() {
      if (this.searchData.CreateTime) {
        this.searchData.CreateStartTime = this.searchData.CreateTime[0];
        this.searchData.CreateEndTime = this.searchData.CreateTime[1];
      } else {
        this.searchData.CreateStartTime = null;
        this.searchData.CreateEndTime = null;
      }

      this.searchData.pageIndex = this.table.pageIndex;
      this.searchData.pageSize = this.table.pageSize;
      let res = await exportChanceSendList(this.searchData);
      this.dialogText = res.e;
      this.tipsDialogVisible = true;
    },
    async getChannelList() {
      let requestFrom = { pageIndex: 1, pageSize: 10000 };
      let res = await getChanceChannelList(requestFrom);
      if (res.d) {
        this.channelList = res.d.DataList.filter((it) => it.IsNeedOrder === true);
      }
    },
    headerCellStyle({ row, column, rowIndex, columnIndex }) {
      if (rowIndex === 0) {
        if (columnIndex === 0) return "background-color: #8ccdfb;color:black;";
        if (columnIndex === 1) return "background-color: #95de64;color:black;";
        if (columnIndex === 2) return "background-color: #f59a23;color:black;";
        if (columnIndex === 3) return "background-color: #aaaaaa;color:black;";
      }
      if (rowIndex === 1) {
        switch (columnIndex) {
          case 0:
          case 1:
          case 2:
          case 3:
          case 4:
          case 5:
          case 6:
          case 7:
            return "background-color: #e6f7ff;color:black;";
            break;
          case 8:
          case 9:
            return "background-color: #d9f7be;color:black;";
            break;
          case 10:
          case 11:
          case 12:
            return "background-color: #facd91;color:black;";
            break;
          case 13:
          case 14:
          case 15:
          case 16:
          case 17:
            return "background-color: #d7d7d7;color:black;";
            break;
          default:
            break;
        }
      }
    },
    searchFuc() {
      this.table.pageIndex = 1;
      this.table.listLoading = true;
      this.getList();
    },
    clear() {
      //  this.searchData=Object.assign({}, this.searchData,{DateTime:null})
      //  this.searchData=Object.assign({}, this.searchData,{LotteryID:null})
      this.searchData.CreateTime = null;
      this.searchData.ChannelOrderNo = "";
      this.searchData.lotteryType = null;
      this.searchData.LotteryID = null;
      this.searchData.LotteryName = "";
      this.searchData.UserID = "";
      this.searchData.UserName = "";
      this.searchData.UserMobile = "";
      this.searchData.SendStatus = null;
      this.searchData.UseStatus = null;
      this.searchData.ChannelNo = null;
      this.searchData.ChanceOperateType = "";
      this.searchData.ChannelBusinessID = "";
      this.searchData.ChannelBusinessName = "";
      this.searchData = Object.assign({}, this.searchData);
    },
    async getList() {
      if (this.searchData.CreateTime) {
        this.searchData.CreateTimeStart = this.searchData.CreateTime[0];
        this.searchData.CreateTimeEnd = this.searchData.CreateTime[1];
      } else {
        this.searchData.CreateTimeStart = null;
        this.searchData.CreateTimeEnd = null;
      }

      this.searchData.pageIndex = this.table.pageIndex;
      this.searchData.pageSize = this.table.pageSize;
      let res = await getChanceGiveOrderList(this.searchData);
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
    async getDetailList() {
      let requestFrom = { OrderID: this.OrderID };
      let res = await getChanceGiveOrderDetailList(requestFrom);
      if (res.d) {
        this.dialogTable.pageData = res.d.DataList;
        this.dialogTable.total = res.d.TotalCount;
      } else {
        this.dialogTable.pageData = [];
        this.dialogTable.total = 0;
      }

      this.dialogTable.listLoading = false;
    },
    dialogTablePaginationFunc(e) {
      this.dialogTable.pageIndex = e.page;
      this.dialogTable.pageSize = e.limit;
      this.dialogTable.listLoading = true;
      this.getDetailList();
    },
  },
};
</script>
<style scoped></style>
