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
            <el-form-item label="操作时间">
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
            <el-form-item label="活动类型">
              <el-select
                v-model="searchData.lotteryType"
                clearable
                style="width: 100%"
              >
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
          <el-col :span="8">
            <el-form-item label="用户名称">
              <el-input
                v-model="searchData.UserName"
                placeholder="用户名称"
              ></el-input>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="用户手机号">
              <el-input
                v-model="searchData.UserMobile"
                placeholder="用户手机号"
              ></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="操作类型">
              <el-select
                v-model="searchData.ChanceOperateType"
                clearable
                style="width: 100%"
              >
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
        </el-row>

        <el-form-item>
          <el-button type="primary" @click="searchFuc" icon="el-icon-search"
            >搜索</el-button
          >
          <el-button type="primary" @click="clear" icon="el-icon-clear"
            >重置</el-button
          >
        </el-form-item>
      </el-form>
      <div>
        <el-button v-if="checkPermission('ChanceOperate_GetListExport')" type="primary" class="table-top-btn mg-b-10" @click="exportFuc">导出记录</el-button> 
        <el-table
          v-loading="table.listLoading"
          :data="table.pageData"
          ref="multipleTable"
          border
          style="width: 99%"
        >
          <el-table-column
            prop="LotteryID"
            label="活动ID"
            width="80"
          ></el-table-column>
          <el-table-column prop="LotteryType" label="活动类型" width="140">
            <template slot-scope="scope">{{
              convertLotteryType(scope.row.LotteryType)
            }}</template>
          </el-table-column>
          <el-table-column
            prop="LotteryName"
            label="活动名称"
            width="140"
          ></el-table-column>
          <el-table-column
            prop="ChanceOperateType"
            label="操作类型"
            min-width="80"
          >
            <template slot-scope="scope">{{
              convertChanceOperateType(scope.row.ChanceOperateType)
            }}</template>
          </el-table-column>
          <el-table-column
            prop="Count"
            label="机会"
            min-width="80"
          ></el-table-column>
          <el-table-column
            prop="UserID"
            label="用户ID"
            min-width="80"
          ></el-table-column>
          <el-table-column
            prop="UserName"
            label="用户名称"
            min-width="80"
          ></el-table-column>
          <el-table-column
            prop="UserMobile"
            label="用户手机号"
            min-width="80"
          ></el-table-column>
          <el-table-column
            prop="OperateTime"
            label="操作时间"
            min-width="80"
          ></el-table-column>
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
  </div>
</template>

<script>
import Pagination from "@/components/Pagination"; // Secondary package based on el-pagination
import config from "@/utils/config";
import {
  getChanceOperateList,
  exportChanceOperateList,
} from "@/api/lottery/chanceoperate";
import { getChanceChannelList } from "@/api/lottery/chancechannel";
import {  ChanceOperateType } from "@/api/common/mall.js";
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
      formRules: {
        Content: [{ required: true, message: "请输入内容", trigger: "blur" }],
      },
      dialogVisible: false,
      lotteryTypeList: [],
      ChanceOperateType: [],
       channelList: [],
      dialogText: "请等待一段时间后去下载页面下载",
    };
  },
  created() {
    if (this.$route.query.lotteryID) {
      this.searchData.LotteryID = this.$route.query.lotteryID;
    }
     this.initLotteryTypeList();
    this.getList();
  },
  mounted() {
    this.ChanceOperateType = ChanceOperateType;
    this.getChannelList();
  },
  methods: {
     async initLotteryTypeList() {
      let req = { MallID: this.$route.query.mallID, PubType: 1 };
      let res = await GetMarketingPlugInTypeList(req);
      if (res.d) {
        this.lotteryTypeList = res.d;
      }
    },
       async getChannelList() {
      let requestFrom = { pageIndex: 1, pageSize: 10000 };
      let res = await getChanceChannelList(requestFrom);
      if (res.d) {
        this.channelList = res.d.DataList;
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
      if (this.searchData.DateTime) {
        this.searchData.CreateStartTime = this.searchData.DateTime[0];
        this.searchData.CreateEndTime = this.searchData.DateTime[1];
      } else {
        this.searchData.CreateStartTime = null;
        this.searchData.CreateEndTime = null;
      }

      this.searchData.pageIndex = this.table.pageIndex;
      this.searchData.pageSize = this.table.pageSize;
      let res = await exportChanceOperateList(this.searchData);
      this.dialogText = res.e;
      this.dialogVisible = true;
    },
    async getPassRecord(id) {
      this.$router.push({
        name: "PassRecordList",
        query: { drawrecordID: id, mallID: this.$route.query.mallID },
      });
    },
    convertLotteryType(state) {
       let lotteryType = this.lotteryTypeList.find(it=>it.TypeID==state);
      if(lotteryType){
        return lotteryType.TypeName;
      }
      return '';
    },
    convertChanceOperateType(state) {
      let channel =   this.channelList.find((it) => it.ChannelNo === state);
      if(channel){
        return channel.Name;
      }
      return ''
      // switch (state) {
      //   case 0:
      //     return "初始化";
      //   case 1:
      //     return "每日发放";
      //   case 2:
      //     return "积分兑换";
      //   case 3:
      //     return "分享获得";
      //   case 4:
      //     return "玩游戏";
      //   case 5:
      //     return "机会清零";
      //   case 6:
      //     return "初始发放";
      //}
    },
    searchFuc() {
      this.table.pageIndex = 1;
      this.table.listLoading = true;
      this.getList();
    },
    clear() {
      //  this.searchData=Object.assign({}, this.searchData,{DateTime:null})
      //  this.searchData=Object.assign({}, this.searchData,{LotteryID:null})
      this.searchData.DateTime = null;
      this.searchData.lotteryType = null;
      this.searchData.LotteryID = null;
      this.searchData.LotteryName = "";
      this.searchData.UserID = "";
      this.searchData.UserName = "";
      this.searchData.UserMobile = "";
      this.searchData.ChanceOperateType = "";
      this.searchData = Object.assign({}, this.searchData);
    },
    async getList() {
      if (this.searchData.DateTime) {
        this.searchData.OperateStartTime = this.searchData.DateTime[0];
        this.searchData.OperateEndTime = this.searchData.DateTime[1];
      } else {
        this.searchData.OperateStartTime = null;
        this.searchData.OperateEndTime = null;
      }

      this.searchData.pageIndex = this.table.pageIndex;
      this.searchData.pageSize = this.table.pageSize;
      let res = await getChanceOperateList(this.searchData);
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
  },
};
</script>
<style scoped></style>
