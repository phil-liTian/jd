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
              <el-col :span="6">
                <el-form-item label="活动名称">
                  <el-input v-model="searchData.name" clearable></el-input>
                </el-form-item>
              </el-col>
              <el-col :span="6">
                <el-form-item label="状态">
                  <el-select
                    v-model="searchData.RecruitmentStatus"
                    placeholder="领取状态"
                    clearable
                  >
                    <el-option
                      v-for="item in statusEnum"
                      :key="item"
                      :label="statusEnum[item]"
                      :value="item"
                    >
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="10">
                <el-form-item label="活动时间">
                  <custom-date-time
                    ref="showTimeStr"
                    v-model="searchData"
                    beginKey="timeStart"
                    endKey="timeEnd"
                  ></custom-date-time>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="el-icon-search" round @click="getList(1)"
                >查询</el-button
              >
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
          <el-button size="small" type="primary" plain @click="addActivity">新增活动</el-button>
          <el-button size="small" type="primary" plain @click="punchInRecord()">打卡记录</el-button>
          <el-button size="small" type="primary" plain @click="punchInConfig()">全局配置</el-button>
        </div>
        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
            <el-table-column prop="id" label="活动ID" width="100" align="center"></el-table-column>
            <el-table-column prop="name" label="活动名称" width="200"> </el-table-column>
            <el-table-column prop="distanceLimit" label="范围限制" width="100" align="center">
              <template slot-scope="{ row }">
                {{ row.distanceLimit ? `${row.distanceLimit}KM` : "不限" }}
              </template>
            </el-table-column>
            <el-table-column prop="showStartTime" label="活动展示时间" width="300">
              <template slot-scope="{ row }">
                {{
                  `${$moment(row.showStartTime).format("YYYY-MM-DD HH:mm:ss")}至${$moment(
                    row.showEndTime
                  ).format("YYYY-MM-DD HH:mm:ss")}`
                }}
              </template>
            </el-table-column>
            <el-table-column prop="startTime" label="活动时间" width="300">
              <template slot-scope="{ row }">
                {{
                  `${$moment(row.startTime).format("YYYY-MM-DD HH:mm:ss")}至${$moment(
                    row.endTime
                  ).format("YYYY-MM-DD HH:mm:ss")}`
                }}
              </template>
            </el-table-column>
            <el-table-column prop="createTime" label="创建时间" width="150">
              <template slot-scope="{ row }">
                {{ $moment(row.createTime).format("YYYY-MM-DD HH:mm:ss") }}
              </template>
            </el-table-column>
            <el-table-column label="活动状态">
              <template slot-scope="{ row }">
                {{ statusEnum[row.status] }}
              </template>
            </el-table-column>
            <el-table-column prop="updateTime" label="修改人/修改时间" width="300">
              <template slot-scope="{ row }">
                {{ `${row.updator}/${$moment(row.updateTime).format("YYYY-MM-DD HH:mm:ss")}` }}
              </template>
            </el-table-column>
            <el-table-column prop="operation" width="200" label="操作">
              <template slot-scope="{ row }">
                <el-button
                  type="text"
                  size="small"
                  @click="editActivity(row.id)"
                  v-if="row.status != -2"
                  >编辑</el-button
                >
                <el-button
                  type="text"
                  size="small"
                  @click="offActivity(row.id, row.name)"
                  v-if="row.status != -2"
                  >下架</el-button
                >
                <el-button type="text" size="small" @click="detailActivity(row.id)">查看</el-button>
                <el-button type="text" size="small" @click="punchInRecord(row.id)"
                  >打卡记录</el-button
                >
              </template>
            </el-table-column>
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
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import customDateTime from "@/components/customDateTimeV2";
import { GetPunchInActivityList, UpdatePunchInActivityStatus } from "@/api/wy-api";
import { mapGetters } from "vuex";
export default {
  components: { Pagination, customDateTime },
  data() {
    return {
      searchData: {
        pageIndex: 1,
        pageSize: 10,
        timeStart: "",
        timeEnd: "",
        name: "",
        status: ""
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        listLoading: true
      },
      tableData: [],
      statusEnum: {
        "-2": "已下架",
        "-1": "已过期",
        0: "待开始",
        1: "进行中"
      }
    };
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  mounted() {
    this.getList();
  },
  methods: {
    punchInConfig(){
        this.$router.push(`punchInConfig?mallid=${this.mallId}`);
    },
    editActivity(id) {
      this.$router.push(`PunchInActivityEdit?mallid=${this.mallId}&id=${id}`);
    },
    addActivity() {
      this.$router.push(`PunchInActivityEdit?mallid=${this.mallId}`);
    },
    detailActivity(id) {
      this.$router.push(`PunchInActivityDetail?mallid=${this.mallId}&id=${id}`);
    },
    punchInRecord(id) {
      if (id) {
        this.$router.push(`PunchInRecord?mallid=${this.mallId}&activityId=${id}`);
      } else {
        this.$router.push(`PunchInRecord?mallid=${this.mallId}`);
      }
    },
    dateChangeHandle(val) {
      if (val) {
        this.searchData.createTimeStart = val[0];
        this.searchData.createTimeEnd = val[1];
      } else {
        this.searchData.createTimeStart = "";
        this.searchData.createTimeEnd = "";
      }
    },
    offActivity(id, name) {
      this.$confirm(
        `将对【${name}】执行下架操作, 下架后不可恢复，已提交的打卡申请仍可执行，不可新增申请，是否确认?`,
        "下架",
        {
          confirmButtonText: "确定",
          cancelButtonText: "取消",
          type: "warning"
        }
      )
        .then(() => {
          UpdatePunchInActivityStatus({ id: id, status: -2 }).then(response => {
            if (response.m == 1) {
              if (response.d.bizCode == 1) {
                this.$message.success("下架成功!");
                this.getList(1);
              } else {
                this.$message.error(response.d.msg);
              }
            } else {
              this.$message.error(response.e || "网络异常，请稍后重试！");
            }
          });
        })
        .catch(() => {});
    },
    getList(c) {
      if (c) {
        this.searchData.pageIndex = 1;
        this.searchData.pageSize = 10;
      }

      GetPunchInActivityList(this.searchData).then(response => {
        if (response.m == 1 && response.d) {
          if (response.d.bizCode == 1) {
            this.tableData = response.d.data.data;
            this.table.total = response.d.data.totalCount;
            if (c) {
              this.table.pageIndex = 1;
              this.table.pageSize = 10;
            }
          } else {
            this.$message.error(response.d.msg || "网络异常，请稍后重试");
          }
        } else {
          this.$message.error(response.e || "网络异常，请稍后重试");
        }
        this.table.listLoading = false;
      });
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.searchData.pageIndex = this.table.pageIndex;
      this.searchData.pageSize = this.table.pageSize;
      this.getList();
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
.tiaozhengtip {
  margin-top: 10px;
  margin-left: 10px;
}
.upload-demo {
  display: inline-block;
  margin-left: 10px;
}
</style>
