<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="170px" size="large">
            <el-row>
              <el-col :span="5" v-if="isGroup">
                <el-form-item label="商场名称">
                  <el-select
                    style="width: 100%"
                    filterable
                    v-model="searchDataMallID"
                    clearable
                    placeholder="全部"
                  >
                    <el-option :value="0" label="全部"></el-option>
                    <el-option
                      v-for="item in mallList"
                      :key="item.id"
                      :value="item.id"
                      :label="item.name"
                    ></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="5">
                <el-form-item label="一级渠道">
                  <el-select
                    style="width: 100%"
                    v-model="searchData.Channel"
                    clearable
                    placeholder="全部"
                  >
                    <el-option :value="1" label="IMS"></el-option>
                    <el-option :value="2" label="手动"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="手机号">
                  <el-input placeholder="请输入手机号" v-model="searchData.Mobile" clearable>
                  </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="变更时间">
                  <el-date-picker
                    v-model="searchdate"
                    @change="SearchDateChange(searchdate)"
                    type="datetimerange"
                    range-separator="至"
                    start-placeholder="开始日期"
                    end-placeholder="结束日期"
                  >
                  </el-date-picker>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="getList(1)"
                >查询</el-button
              >
              <el-button size="small" round @click="reset">重 置</el-button>
            </el-form-item>
          </el-form>
        </div>

        <div class="mg-operation-box">
          <el-button
            plain
            size="small"
            @click="adjustmentVisible = !adjustmentVisible"
            type="primary"
            >调整幸福值</el-button
          >
          <el-button plain size="small" @click="exportdata" type="primary">导出</el-button>
        </div>

        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
            <el-table-column prop="MallID" label="商场ID"></el-table-column>
            <el-table-column prop="MallName" label="商场名称"></el-table-column>
            <el-table-column prop="UserID" label="用户ID"></el-table-column>
            <el-table-column prop="Mobile" label="手机号"></el-table-column>
            <el-table-column prop="strPrimaryChannel" label="一级渠道"></el-table-column>
            <el-table-column prop="SecondaryChannel" label="二级渠道"></el-table-column>
            <el-table-column prop="strActionType" label="变更类型"></el-table-column>
            <el-table-column prop="Reason" label="变更原因"></el-table-column>
            <el-table-column prop="Value" label="变动值"></el-table-column>
            <el-table-column prop="CreateTime" width="180" label="变更时间"></el-table-column>
            <el-table-column prop="Creator" label="操作人"></el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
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
    <el-dialog
      :title="'调整幸福值'"
      @closed="adjustmentVisibleClose"
      :visible.sync="adjustmentVisible"
      width="800px"
    >
      <el-row v-if="isGroup" class="top20">
        <el-col :span="4" :offset="2">商场：</el-col>
        <el-col :span="8"
          ><el-select
            style="width: 100%"
            filterable
            v-model="adjustmentMallid"
            clearable
            placeholder="全部"
          >
            <el-option :value="0" label="全部"></el-option>
            <el-option
              v-for="item in mallList"
              :key="item.id"
              :value="item.id"
              :label="item.name"
            ></el-option> </el-select
        ></el-col>
      </el-row>
      <el-row class="top20">
        <el-col :span="4" :offset="2">会员卡号/手机号：</el-col>
        <el-col :span="8"
          ><el-input
            @blur="SearchMenberHappinesChange"
            v-model="adjustmentM.CardNoOrMobile"
            placeholder="会员卡号/手机号"
          ></el-input
        ></el-col>
      </el-row>
      <el-row v-if="memberDetail" class="top20">
        <el-col :span="3" :offset="4"> 会员卡号： </el-col>
        <el-col :span="7"
          >{{ memberDetail.CardNo
          }}<el-link type="primary" :href="UserDetailUrl" target="_blank"
            >【查看详情】</el-link
          ></el-col
        >
        <el-col :span="2">手机号： </el-col>
        <el-col :span="4">{{ memberDetail.Mobile }}</el-col>
      </el-row>
      <el-row v-if="memberDetail" class="top20">
        <el-col :span="3" :offset="4"> 会员等级： </el-col>
        <el-col :span="6">&nbsp;{{ memberDetail.CardTypeName }}</el-col>
        <el-col :span="3"> 当前幸福值： </el-col>
        <el-col :span="4">{{ memberDetail.HappinessValue }}</el-col>
      </el-row>

      <el-row class="top20">
        <el-col :span="4" :offset="2">调整值:
        </el-col>
        <el-col :span="7"
          ><el-input-number
            v-model="adjustmentM.Value"
            class="max"
            :step-strictly="true"
            :step="1"
            placeholder="调整值"
          ></el-input-number
        ></el-col>
        <el-col class="tiaozhengtip" :span="7">手动调整不受幸福值上限影响</el-col>
      </el-row>

      <el-row class="top20">
        <el-col :span="4" :offset="2">原因：</el-col>
        <el-col :span="10">
          <el-input type="textarea" :rows="2" placeholder="调整原因" v-model="adjustmentM.Reason">
          </el-input>
        </el-col>
      </el-row>
      <div slot="footer" class="dialog-footer">
        <el-button type="primary" @click="btnAdjustHappinessValue">确 认</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination"; // Secondary package based on el-pagination
import { GetHappinessValueRecord, MenberHappines, AdjustHappinessValue } from "@/api/wuyeu-api";
import { GetmallByGroupId } from "@/api/mall-api";
import { mapGetters } from "vuex";
export default {
  components: { Pagination },
  data() {
    return {
      searchDataMallID: 0,
      adjustmentMallid: 0,
      adjustmentM: {
        CardNoOrMobile: "",
        UserID: 0,
        Value: null,
        Reason: ""
      },
      adjustmentVisible: false,
      memberDetail: null,
      searchdate: null,
      searchData: {
        Channel: null,
        Mobile: null,
        UpBeginTime: null,
        UpEndTime: null,
        pageInfo: {
          PageIndex: 1,
          PageSize: 10
        }
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 20,
        listLoading: true
      },
      tableData: [],
      mallList: [],
      isGroup: false
    };
  },
  mounted() {
    if (this.$route.query.mgroupID) {
      this.isGroup = true;
      GetmallByGroupId({ value: this.$route.query.mgroupID }).then(res => {
        if (res.m == 1) {
          this.mallList = res.d;
        }
      });
    }
    this.getList();
  },
  computed: {
    ...mapGetters(["mallId"]),
    UserDetailUrl() {
      return (
        process.env.VUE_APP_UserDetailUrl.format({
          userId: this.memberDetail.CardID,
          mallID: this.memberDetail.MallID
        }) + "&groupID=5"
      );
    }
  },
  methods: {
    reset() {
      this.searchData = {
        Channel: null,
        Mobile: null,
        UpBeginTime: null,
        UpEndTime: null,
        pageInfo: {
          PageIndex: 1,
          PageSize: 10
        }
      };
    },
    exportdata() {
      let then = this;
      let mallid = this.mallId;
      if (then.isGroup) {
        mallid = then.searchDataMallID | 0;
      }
      let path =
        process.env.VUE_APP_WebApiHref +
        `WuYueCustom/DownLoadHappinessValueRecord?NeedPage=false&Mallid=${mallid}&Channel=${
          this.searchData.Channel ? this.searchData.Channel : ""
        }&Mobile=${this.searchData.Mobile? this.searchData.Mobile : ""}&UpBeginTime=${
          this.searchData.UpBeginTime ? this.searchData.UpBeginTime : ""
        }&UpEndTime=${this.searchData.UpEndTime ? this.searchData.UpEndTime : ""}`;
      console.info(path);
      window.open(path);
    },
    async getList(c) {
      let then = this;
      if (c) {
        this.searchData.pageInfo = {
          PageIndex: 1,
          PageSize: 10
        };
      }
      GetHappinessValueRecord(this.searchData, data => {
        if (then.isGroup) {
          then.searchDataMallID = then.searchDataMallID | 0;
          data.data.MallID = then.searchDataMallID;
        }
      }).then(response => {
        if (response.m == 1) {
          this.tableData = response.d;
          this.table.total = response.c;
        }
        this.table.listLoading = false;
      });
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.searchData.pageInfo = { pageIndex: this.table.pageIndex, pageSize: this.table.pageSize };
      this.getList();
    },
    SearchDateChange(val) {
      if (val) {
        this.searchData.UpBeginTime = val[0];
        this.searchData.UpEndTime = val[1];
      } else {
        this.searchData.UpBeginTime = null;
        this.searchData.UpEndTime = null;
      }
    },
    SearchMenberHappinesChange() {
      let then = this;
      MenberHappines({ value: this.adjustmentM.CardNoOrMobile }, data => {
        if (then.isGroup) {
          data.data.MallID = then.adjustmentMallid;
        }
      }).then(res => {
        if (res.d) {
          this.memberDetail = res.d;
          this.adjustmentM.UserID = res.d.UserID;
        } else {
          this.memberDetail = null;
          this.adjustmentM.UserID = 0;
        }
      });
    },
    adjustmentVisibleClose() {
      this.memberDetail = null;
      this.adjustmentM = {
        CardNoOrMobile: "",
        UserID: 0,
        Value: null,
        Reason: ""
      };
    },
    btnAdjustHappinessValue() {
      let then = this;
      if (this.adjustmentM.UserID == 0) {
        this.$message.warning("输入的会员卡号或手机号未找到匹配的会员");
        return;
      }
      AdjustHappinessValue(this.adjustmentM, data => {
        if (this.isGroup) {
          data.data.MallID = then.adjustmentMallid;
        }
      }).then(res => {
        if (res.d) {
          this.getList();
          this.$message.success("调整成功");
          this.adjustmentVisible = false;
        }
      });
    }
  }
};
</script>
<style scoped>
.top20 {
  margin-top: 20px;
}
.max {
  width: 100%;
}
.tiaozhengtip{
  margin-top: 10px;
  margin-left: 10px;
}
</style>
