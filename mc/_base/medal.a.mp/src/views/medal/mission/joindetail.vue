<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="170px" size="large">
            <el-row :gutter="0">
              <el-col :span="7">
                <el-form-item label="会员卡号">
                  <el-input
                    v-model="searchData.mallCardNo"
                    placeholder="请输入会员卡号"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="手机号">
                  <el-input
                    v-model="searchData.mobile"
                    placeholder="请输入手机号"
                    clearable
                  ></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="7">
                <el-form-item label="领取状态">
                  <el-select
                    v-model="searchData.prizeReceiveStatus"
                    style="width: 100%"
                    clearable
                    placeholder="请选择状态"
                  >
                    <el-option :value="0" label="未领取"></el-option>
                    <el-option :value="1" label="已领取"></el-option>
                    <el-option :value="2" label="领取失败"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24"> </el-row>
            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="getList">搜索</el-button>
              <el-button size="small" round @click="exprot">Excel导出</el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-result-box">
          <el-table
            v-loading="table.listLoading"
            :data="this.table.pageData"
            ref="multipleTable"
            stripe
          >
            <el-table-column prop="userID" label="用户ID" width="100"></el-table-column>
            <el-table-column prop="mallCardNo" label="会员卡号" width="170"></el-table-column>
            <el-table-column prop="mobile" label="手机号" width="140"></el-table-column>
            <el-table-column prop="completeTime" label="完成时间" width="180"></el-table-column>
            <el-table-column prop="completeprogress" label="任务进度" width="100">
              <template slot-scope="scope">
                {{ convertcompleteprogress(scope.row) }}
              </template>
            </el-table-column>
            <el-table-column label="奖励领取状态" width="130">
              <template slot-scope="scope">
                {{ convertprizeReceiveStatus(scope.row.prizeReceiveStatus) }}
              </template>
            </el-table-column>
            <el-table-column prop="completeCount" label="完成次数" width="110"></el-table-column>
            <el-table-column
              prop="prizeReceiveRemark"
              label="备注"
              width="190"
              :show-overflow-tooltip="true"
            >
            </el-table-column>

            <el-table-column min-width="220" label="操作">
              <template slot-scope="scope">
                <el-button
                  v-if="checkPermission('BlackUser')"
                  @click="UserBlack(scope.row.userID)"
                  type="text"
                  size="small"
                  >【移入黑名单】</el-button
                >
                <!-- <el-button
                  v-if="scope.row.userStatus == 0"
                  @click="RemoveUserBlack(scope.row.userID)"
                  type="text"
                  size="small"
                  >【移除黑名单】</el-button
                > -->
              </template>
            </el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <pagination
            v-show="table.totalCount > 0"
            :total="table.totalCount"
            :page.sync="table.pageIndex"
            :limit.sync="table.pageSize"
            @pagination="pagination"
          />
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import { getMissionJoinList, exportMissionJoinList } from "@/api/mission";
import { updateUserBlackStatus } from "@/api/medaluser";
import { mapGetters } from "vuex";
import config from "@/utils/config";
export default {
  components: { Pagination },
  data() {
    return {
      searchData: {},
      table: {
        pageIndex: 1,
        pageSize: 10,
        totalCount: 0,
        pageData: [],
        listLoading: true
      }
    };
  },
  created() {
    this.getList();
  },
  computed: {
    ...mapGetters(["mallId", "mallInfo"])
  },
  mounted() {},
  methods: {
    onSubmit() {},
    convertprizeReceiveStatus(status) {
      if (status == 0) {
        return "未领取";
      } else if (status == 1) {
        return "已领取";
      } else if (status == 2) {
        return "领取失败";
      }
    },
    convertcompleteprogress(row) {
      if (row.limitCount > 0) {
        return row.progressCount + "/" + row.limitCount;
      } else {
        return "";
      }
    },
    async UserBlack(userID) {
      let res = await updateUserBlackStatus({ id: userID, status: 0 });
      if (res.m == 1) {
        this.$message.success("拉入黑名单成功");
        this.getList();
      } else {
        this.$message.error("拉入黑名单失败");
      }
    },
    async RemoveUserBlack(userID) {
      let res = await updateUserBlackStatus({ id: userID, status: 1 });
      if (res.m == 1) {
        this.$message.success("移除黑名单成功");
        this.getList();
      } else {
        this.$message.error("移除黑名单失败");
      }
    },
    async getList() {
      this.table.listLoading = true;
      this.searchData.missionID = this.$route.query.id;
      this.searchData.mallID = this.mallId;
      this.searchData.pageIndex = this.table.pageIndex;
      this.searchData.pageSize = this.table.pageSize;
      getMissionJoinList(this.searchData)
        .then(res => {
          this.table.listLoading = false;
          if (res.m) {
            this.table.pageData = res.d.data;
            this.table.totalCount = res.d.totalCount;
          } else {
            this.table.pageData = [];
            this.table.totalCount = 0;
          }
        })
        .catch(async () => {
          this.table.listLoading = false;
        });
    },
    async exprot() {
      this.searchData.missionID = this.$route.query.id;
      this.searchData.mallID = this.mallId;
      this.searchData.pageIndex = this.table.pageIndex;
      this.searchData.pageSize = this.table.pageSize;
      exportMissionJoinList(this.searchData)
        .then(res => {
          setTimeout(() => {
            window.open(
              `${config.local}a/home/export/mlist?mallID=${this.mallId}&groupID=6`
            );
          }, 500);
        })
        .catch(async () => {
          this.$message.error("网络错误");
        });
    },
    pagination(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.getList();
    }
  }
};
</script>