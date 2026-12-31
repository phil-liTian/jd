<template>
  <div class="app-container">
    <!-- title -->
    <div class="pg-box">
      <el-form ref="form" label-width="140px">
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="首次触发时间">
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
            <el-form-item label="任务">
              <el-select v-model="searchData.MissionID" placeholder="请输入任务名称或任务ID" clearable filterable :filter-method="missionSearch" style="width: 100%">
                <el-option
                  v-for="item in searchMissions"
                  :key="item.Code"
                  :label="item.Code+'_'+item.Name"
                  :value="item.Code"
                ></el-option> </el-select
            ></el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="任务性质">
              <el-select
                v-model="searchData.MissionNature"
                style="width: 100%"
                clearable
                placeholder="请选择"
              >
                <el-option :value="1" label="内置"></el-option>
                <el-option :value="2" label="IMS"></el-option>
              </el-select>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="任务规则">
              <el-select
                v-model="searchData.MissionRule"
                style="width: 100%"
                clearable
                placeholder="请选择"
              >
                <el-option :value="1" label="积分兑换"></el-option>
                <el-option :value="2" label="好友助力"></el-option>
                <el-option :value="3" label="IMS"></el-option>
              </el-select>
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
          <el-col :span="8">
            <el-form-item label="用户ID">
              <el-input
                v-model="searchData.UserID"
                oninput="value=value.replace(/[^\d]/g,'')"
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
          <el-table-column prop="MissionID" label="任务ID" width="80"></el-table-column>
          <el-table-column prop="MissionName" label="任务名称" width="140">
          </el-table-column>
          <el-table-column prop="MissionNature" label="任务性质" width="80">
            <template slot-scope="scope">{{
              convertMissionNature(scope.row.MissionNature)
            }}</template>
          </el-table-column>
          <el-table-column prop="MissionRule" :show-overflow-tooltip="true" label="任务规则" width="80">
            <template slot-scope="scope">{{
              convertMissionRule(scope.row.MissionRuleName)
            }}</template>
          </el-table-column>
          <el-table-column prop="LotteryType" label="活动类型" width="80">
            <template slot-scope="scope">{{
              convertLotteryType(scope.row.LotteryType)
            }}</template>
          </el-table-column>
          <el-table-column prop="LotteryID" label="活动ID" width="80"></el-table-column>
          <el-table-column prop="LotteryName" label="活动名称" width="140">
          </el-table-column>
          <el-table-column
            prop="FirstTriggerTime"
            label="首次触发时间"
            min-width="140"
          ></el-table-column>
          <el-table-column
            prop="CompelateCount"
            label="节点完成次数"
            min-width="100"
          ></el-table-column>
          <el-table-column prop="UserID" label="用户ID" min-width="80"></el-table-column>
          <el-table-column
            prop="UserName"
            label="用户名称"
            min-width="80"
          ></el-table-column>
          <el-table-column
            prop="Mobile"
            label="用户手机号"
            min-width="90"
          ></el-table-column>
          <el-table-column prop="Op" label="参与详情" min-width="80">
            <template slot-scope="scope">
              <el-button
                @click="
                  showDetail(
                    scope.row.LotteryID,
                    scope.row.UserID,
                    scope.row.MallID,
                    scope.row.MissionID,
                    scope.row.MissionNature,
                    scope.row.MissionRuleName,
                    scope.row.MissionName
                  )
                "
                type="text"
                size="small"
                >查看</el-button
              >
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
      width="1000px"
      :close-on-click-modal="false"
    >
      <div>
        <el-form>
          <el-form-item label="任务性质">
            <span>{{ this.detailForm.MissionNature }}</span>
          </el-form-item>
          <el-form-item label="任务名称">
            <span>{{ this.detailForm.MissionName }}</span>
          </el-form-item>
          <el-form-item label="任务规则">
            <span>{{ this.detailForm.MissionRule }}</span>
          </el-form-item>
        </el-form>
      </div>
      <div>
        <el-table
          v-loading="detailTable.listLoading"
          :data="detailTable.pageData"
          ref="multipleTable"
          border
          style="width: 99%"
        >
          <el-table-column prop="ID" label="节点编号" width="80"></el-table-column>
          <el-table-column
            prop="TriggerTime"
            label="节点触发时间"
            width="140"
          ></el-table-column>
          <el-table-column
            prop="Bonus"
            v-if="this.detailForm.MissionRule === '积分兑换'"
            label="消耗积分"
            width="90"
          ></el-table-column>
          <el-table-column prop="Progress" label="节点进度" width="80">
            <template slot-scope="scope">{{
              scope.row.CompleteValue + "/" + scope.row.NodeValue
            }}</template>
          </el-table-column>
          <el-table-column prop="NodeStatus" label="节点状态" width="80">
            <template slot-scope="scope">{{
              convertNodeStatus(scope.row.NodeStatus)
            }}</template>
          </el-table-column>
          <el-table-column prop="RewardStatus" label="奖励状态" width="80">
            <template slot-scope="scope">{{
              convertRewardStatus(scope.row.RewardStatus)
            }}</template>
          </el-table-column>
          <el-table-column prop="RewardNature" label="奖励性质" width="80">
            <template slot-scope="scope">{{
              convertRewardNature(scope.row.RewardNature)
            }}</template>
          </el-table-column>
          <el-table-column prop="RewardType" label="奖励类型" width="80">
            <template slot-scope="scope">{{
              convertRewardType(scope.row.RewardType)
            }}</template>
          </el-table-column>
          <el-table-column prop="Count" label="奖励数量" width="90"></el-table-column>
          <el-table-column prop="Desc" label="备注" width="90"></el-table-column>
       <el-table-column prop="Op" label="详情" v-if="this.detailForm.MissionRule === '好友助力'" min-width="80">
            <template slot-scope="scope">
              <el-button
                @click="
                  showAssist(
                    scope.row.ID
                  )
                "
                type="text"
                size="small"
                >查看</el-button
              >
            </template>
          </el-table-column>
          <el-table-column prop="Op" label="详情"  v-if="this.detailForm.MissionRule === 'IMS'" min-width="80">
            <template slot-scope="scope">
              <el-button
                @click="
                  showIms(
                    scope.row.ID
                  )
                "
                type="text"
                size="small"
                >查看</el-button
              >
            </template>
          </el-table-column>
        </el-table>

        <pagination
          v-show="detailTable.total > 0"
          :total="detailTable.total"
          :page.sync="detailTable.pageIndex"
          :limit.sync="detailTable.pageSize"
          @pagination="detailPaginationFunc"
        />
      </div>
    </el-dialog>
    <el-dialog
      title=""
      :visible.sync="dialogAssistVisible"
      width="600px"
      :close-on-click-modal="false"
    >
      <div>
        <el-table
          v-loading="assistTable.listLoading"
          :data="assistTable.pageData"
          ref="assistTable"
          border
          style="width: 99%"
        >
           <el-table-column label="序号" width="60">
                      <template slot-scope="scope">{{ scope.$index + 1 }}</template>
                    </el-table-column>
          <el-table-column
            prop="UserID"
            label="助力人用户ID"
            width="90"
          ></el-table-column>
          <el-table-column
            prop="UserMobile"
            label="助力人用户手机号"
            width="90"
          ></el-table-column>
          <el-table-column
            prop="UserName"
            label="助力人用户名称"
            width="90"
          ></el-table-column>
          <el-table-column
            prop="CreateTime"
            label="助力时间"
            width="140"
          ></el-table-column>
        </el-table>

        <pagination
          v-show="assistTable.total > 0"
          :total="assistTable.total"
          :page.sync="assistTable.pageIndex"
          :limit.sync="assistTable.pageSize"
          @pagination="assistPaginationFunc"
        />
      </div>
    </el-dialog>
    <el-dialog
      title=""
      :visible.sync="dialogImsVisible"
      width="600px"
      :close-on-click-modal="false"
    >
      <div>
        <el-table
          v-loading="imsTable.listLoading"
          :data="imsTable.pageData"
          ref="imsTable"
          border
          style="width: 99%"
        >
           <el-table-column label="序号" width="60">
                      <template slot-scope="scope">{{ scope.$index + 1 }}</template>
                    </el-table-column>
          <el-table-column
            prop="PlanID"
            label="IMS规则ID"
            width="90"
          ></el-table-column>
          <el-table-column
            prop="PlanName"
            label="IMS规则名称"
            width="90"
          ></el-table-column>
          <el-table-column
            prop="CreateTime"
            label="触发记录时间"
            width="140"
          ></el-table-column>
        </el-table>

        <pagination
          v-show="imsTable.total > 0"
          :total="imsTable.total"
          :page.sync="imsTable.pageIndex"
          :limit.sync="imsTable.pageSize"
          @pagination="imsPaginationFunc"
        />
      </div>
    </el-dialog>
  </div>
</template>

<script>
import config from "@/utils/config";
import Pagination from "@/components/Pagination"; // Secondary package based on el-pagination
import {
  getJoinRecordPageList,
  exportJoinRecordList,
  getAllLotteryMission,
  getAllMission,
  getMissionJoinDetailRecordPageList,
  getShareAssistRecordPageList,
  getIMSTriggerRecordPageList,
} from "@/api/lottery/mission";
import { lotteryTypes } from "@/api/common/mall";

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
      assistTable: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: true,
      },
      imsTable: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: true,
      },
       searchMissions: [],
      searchLotterys: [],
      lotteryTypeList: [],
      formRules: {
        Content: [{ required: true, message: "请输入内容", trigger: "blur" }],
      },
      dialogVisible: false,
      dialogText: "请等待一段时间后去下载页面下载",
      dialogChanceDetailVisible: false,
      dialogAssistVisible: false,
      dialogImsVisible: false,
      searchDetail: {
        LotteryID: 0,
        UserID: 0,
        MallID: this.$route.query.mallID,
        LotteryType: 10,
        MissionID: 0,
      },
       searchAssist: {
        MallID: this.$route.query.mallID,
        MissionJoinDetailID: 0,
      },
       searchIms: {
        MallID: this.$route.query.mallID,
        MissionJoinDetailID: 0,
      },
      detailForm: {
        MissionNature: "",
        MissionName: "",
        MissionRule: "",
      },
    };
  },
  created() {
    this.lotteryTypeList = lotteryTypes;
     this.initSearchmissions();
    this.initSearchLotterys();
    this.getList();
  },
  mounted() {},
  methods: {
    async showIms(id){
      this.searchIms.MissionJoinDetailID = id;
      this.dialogImsVisible=true;
      this.getImsList();
    },
    async showAssist(id){
      this.searchAssist.MissionJoinDetailID = id;
      this.dialogAssistVisible=true;
      this.getAssistList();
    },
    async showDetail(lotteryId, userId, mallId, missionId, missionNature, missionRule,missionName) {
      this.detailForm.MissionNature = this.convertMissionNature(missionNature);
      this.detailForm.MissionName = missionName;
      this.detailForm.MissionRule = this.convertMissionRule(missionRule);
      this.searchDetail.LotteryID = lotteryId;
      this.searchDetail.UserID = userId;
      this.searchDetail.MallID = mallId;
      this.searchDetail.MissionID = missionId;
      this.dialogChanceDetailVisible = true;
      this.getDetailList();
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
        async missionSearch(val){
       let req ={};
       if(val){
         req.Keyword = val;
       }
       if (this.$route.query.mallID) {
      req.mallID = this.$route.query.mallID;
    }
      let res = await getAllLotteryMission(req);
      if (res.d) {
        this.searchMissions = res.d;
      }
    },
     async initSearchmissions() {
       let req={};
      if(this.$route.query.mallID){
        req.mallID = this.$route.query.mallID
      }
      let res = await getAllLotteryMission(req);
      if (res.d) {
        this.searchMissions = res.d;
      }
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
      let res = await exportJoinRecordList(this.searchData);
      this.dialogText = res.e;
      this.dialogVisible = true;
    },
    async getPassRecord(id) {
      this.$router.push({
        name: "PassRecordList",
        query: { drawrecordID: id, mallID: this.$route.query.mallID },
      });
    },
    convertRewardType(state) {
      switch (state) {
        case 1:
          return "机会券";
      }
    },
    convertRewardNature(state) {
      switch (state) {
        case 1:
          return "内置";
      }
    },
    convertRewardStatus(state) {
      switch (state) {
        case 1:
          return "待发放";
        case 2:
          return "执行中";
        case 3:
          return "成功";
        case 4:
          return "发放失败";
        case 5:
          return "已领取";
        case 6:
          return "已回库";
      }
    },
    convertNodeStatus(state) {
      switch (state) {
        case 1:
          return "进行中";

        case 3:
          return "已完成";
      }
    },
    convertLotteryType(state) {
      let res = this.lotteryTypeList.find((it) => it.value == state);
      if (res) {
        return res.label;
      }
      return "";
    },
    convertMissionRule(state) {
      switch (state) {
        case "1":
          return "积分兑换";
        case "2":
          return "好友助力";
        case "3":
          return "IMS";
          default:
            return state;
      }
    },
    convertMissionNature(state) {
      switch (state) {
        case 1:
          return "内置";
        case 2:
          return "IMS";
      }
    },
    convertLotteryStatus(state) {
      switch (state) {
        case 1:
          return "进行中";
        case 2:
          return "未中奖";
        case 3:
          return "已中奖";
      }
    },
    searchFuc() {
      this.table.pageIndex = 1;
      this.table.listLoading = true;
      this.getList();
    },
    clear() {
      this.searchData.DateTime = null;
      this.searchData.MissionID = "";
      this.searchData.MissionNature = "";
      this.searchData.MissionRule = "";
      this.searchData.LotteryID = "";
      this.searchData.UserID = "";
      this.searchData.UserName = "";
      this.searchData.Mobile = "";
      this.searchData = Object.assign({}, this.searchData);
    },
    async getList() {
      if (this.$route.query.lotteryID) {
      this.searchData.LotteryID = this.$route.query.lotteryID;
    }
      if (this.$route.query.missionID) {
      this.searchData.missionID = this.$route.query.missionID;
    }
      if (this.searchData.DateTime) {
        this.searchData.TriggerStartTime = this.searchData.DateTime[0];
        this.searchData.TriggerEndTime = this.searchData.DateTime[1];
      } else {
        this.searchData.TriggerStartTime = null;
        this.searchData.TriggerEndTime = null;
      }

      this.searchData.pageIndex = this.table.pageIndex;
      this.searchData.pageSize = this.table.pageSize;
      let res = await getJoinRecordPageList(this.searchData);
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
      this.detailTable.listLoading = true;
      this.searchDetail.pageIndex = this.detailTable.pageIndex;
      this.searchDetail.pageSize = this.detailTable.pageSize;
      let res = await getMissionJoinDetailRecordPageList(this.searchDetail);
      if (res.d) {
        this.detailTable.pageData = res.d.DataList;
        this.detailTable.total = res.d.TotalCount;
      } else {
        this.detailTable.pageData = [];
        this.detailTable.total = 0;
      }
       this.detailTable.listLoading = false;
    },
    detailPaginationFunc(e) {
      this.detailTable.pageIndex = e.page;
      this.detailTable.pageSize = e.limit;
      this.detailTable.listLoading = true;
      this.getDetailList();
    },
    async getAssistList() {
      this.assistTable.listLoading = true;
      this.searchAssist.pageIndex = this.assistTable.pageIndex;
      this.searchAssist.pageSize = this.assistTable.pageSize;
      let res = await getShareAssistRecordPageList(this.searchAssist);
      if (res.d) {
        this.assistTable.pageData = res.d.DataList;
        this.assistTable.total = res.d.TotalCount;
      } else {
        this.assistTable.pageData = [];
        this.assistTable.total = 0;
      }
      this.assistTable.listLoading = false;
    },
    assistPaginationFunc(e) {
      this.assistTable.pageIndex = e.page;
      this.assistTable.pageSize = e.limit;
      this.assistTable.listLoading = true;
      this.getAssistList();
    },
     async getImsList() {
        this.imsTable.listLoading = true;
      this.searchIms.pageIndex = this.imsTable.pageIndex;
      this.searchIms.pageSize = this.imsTable.pageSize;
      let res = await getIMSTriggerRecordPageList(this.searchIms);
      if (res.d) {
        this.imsTable.pageData = res.d.DataList;
        this.imsTable.total = res.d.TotalCount;
      } else {
        this.imsTable.pageData = [];
        this.imsTable.total = 0;
      }
       this.imsTable.listLoading = false;
    },
    imsPaginationFunc(e) {
      this.imsTable.pageIndex = e.page;
      this.imsTable.pageSize = e.limit;
      this.imsTable.listLoading = true;
      this.getImsList();
    },
  },
};
</script>
<style scoped></style>
