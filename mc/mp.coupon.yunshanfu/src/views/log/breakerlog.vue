<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>熔断日志</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" :model="form" label-width="100px" size="large">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="记录时间" prop="LogTime">
                  <el-date-picker
                    popper-class="requestTimeClass"
                    v-model="form.LogTime"
                    type="datetimerange"
                    range-separator="至"
                    start-placeholder="开始日期"
                    end-placeholder="结束日期"
                    value-format="yyyy-MM-dd HH:mm:ss"
                    :clearable="false"
                  >
                  </el-date-picker>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="本地IP">
                  <el-input
                    placeholder="请输入内网本地IP"
                    v-model="form.IP"
                    clearable
                  >
                  </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="本地机器名">
                  <el-input
                    placeholder="请输入本地机器HostName"
                    v-model="form.HostName"
                    clearable
                  >
                  </el-input>
                </el-form-item>
              </el-col>
            </el-row>
            
            <el-form-item>
              <el-button size="small" icon="el-icon-search" @click="getList()" round>搜索</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
      <div class="mg-con-box">
        <div class="mg-result-box">
          <el-table
            v-loading="table.listLoading"
            :data="this.table.pageData"
            ref="multipleTable"
            stripe
          >
            <el-table-column prop="CreateTime" label="记录时间" width="200">
              <template slot-scope="scope">
                {{ formatTime(scope.row.CreateTime) }}
              </template>
            </el-table-column>
            <el-table-column prop="BreakerStatus" label="熔断状态" width="150">
                <template slot-scope="scope">
                <span v-if="scope.row.BreakerStatus == 1">
                      <el-tag type="danger" effect="dark">熔断</el-tag>
                    </span>
                    <span v-else-if="scope.row.BreakerStatus == 2">
                      <el-tag type="success" effect="dark">放行</el-tag>
                    </span>
                    <span v-else>
                      <el-tag type="warning" effect="dark">半断</el-tag>
                    </span>
              </template>
            </el-table-column>
            <el-table-column prop="IP" label="本地IP" width="200"></el-table-column>
            <el-table-column prop="HostName" label="本地机器名" width="240"></el-table-column>
            <el-table-column prop="Desc" label="描述" min-width="500" show-overflow-tooltip></el-table-column>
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
import Pagination from "@/components/Pagination"; // Secondary package based on el-pagination
import { listBreakerLogPage } from "@/api/log";
import { formatTime } from "@/utils/common";
export default {
  components: { Pagination },
  data() {
    return {
      form: {
        IP: "",
        HostName: "",
        LogTime: [],
        CreateTimeStart:null,
        CreateTimeEnd:null,
        PageIndex: 1,
        PageSize: 10
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: true
      }
    };
  },
  created() {
    const start = new Date();
    const end = new Date();
    start.setMonth(start.getMonth() - 1);
    end.setHours(end.getHours() + 24);
    this.form.LogTime = [this.formatTime(start), this.formatTime(end)];
    this.getList();
  },
  mounted() {},
  methods: {
    formatTime(time) {
      return formatTime(time, "yyyy-MM-dd HH:mm:ss");
    },

    //分页获取列表数据
    getList(pageindex = 1) {
      this.table.listLoading = true;
      this.form.PageIndex = pageindex;
      this.table.PageIndex = pageindex;
      //请求时间查询条件处理
      this.form.CreateTimeStart = this.form.LogTime[0];
      this.form.CreateTimeEnd = this.form.LogTime[1];
      listBreakerLogPage(this.form).then(res => {
        if (res.m == 1) {
          this.table.pageData = res.d.LogList;
          this.table.total = res.d.TotalCount;
        }
        this.table.listLoading = false;
      });
    },

    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.getList(e.page);
    }
  }
};
</script>

<style lang="scss">
//不让时间控件的清空按钮展示
.requestTimeClass {
  .el-picker-panel__footer {
    .el-button--text {
      display: none;
    }
  }
}
</style>