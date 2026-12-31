<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>云闪付接口日志</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" :model="form" label-width="100px" size="large">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="请求时间" prop="RequestTime">
                  <el-date-picker
                    style="width:100%"
                    popper-class="requestTimeClass"
                    v-model="form.RequestTime"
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
                <el-form-item label="TraceID">
                  <el-input
                  style="width:100%"
                    placeholder="与tracing调用链日志中的TraceID一致"
                    v-model="form.TraceID"
                    clearable
                  >
                  </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="接口名">
                  <el-select v-model="form.Method" clearable placeholder="请选择" style="width:100%">
                    <el-option
                      v-for="item in methodList"
                      :key="item.value"
                      :label="item.label"
                      :value="item.value"
                    >
                    </el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="响应时间">
                  <el-col :span="11" style="padding-left: 0px">
                    <el-input placeholder="毫秒" v-model="form.TimeStart" clearable> </el-input>
                  </el-col>
                  <el-col :span="2">-</el-col>
                  <el-col :span="11" style="padding-right: 0px">
                    <el-input placeholder="毫秒" v-model="form.TimeEnd" clearable></el-input>
                  </el-col>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="查询标识">
                  <el-input placeholder="请输入入参标识" v-model="form.SearchID" clearable>
                  </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="状态码">
                  <el-input placeholder="云闪付接口原始状态码" v-model="form.Code" clearable>
                  </el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="商场ID">
                  <el-input placeholder="商场MallID" v-model="form.MallID" clearable> </el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="异常日志">
                  <el-checkbox v-model="form.IsError"></el-checkbox>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="el-icon-search" @click="getList()" round
                >搜索</el-button
              >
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
            <el-table-column prop="RequestDate" label="请求时间" width="170">
              <template slot-scope="scope">
                {{ formatTime(scope.row.CreateTime) }}
              </template>
            </el-table-column>
            <el-table-column prop="MallID" label="商场ID" width="90"></el-table-column>
            <el-table-column
              prop="TraceID"
              label="TraceID"
              width="220"
              show-overflow-tooltip
            ></el-table-column>
            <el-table-column prop="Method" label="接口名" width="160"></el-table-column>
            <el-table-column prop="Time" label="耗时(毫秒)" width="100"></el-table-column>
            <el-table-column prop="IsError" label="请求状态" width="100">
              <template slot-scope="scope">
                <span v-if="scope.row.IsError">
                      <el-tag type="danger" effect="dark">Error</el-tag>
                    </span>
                    <span v-else>
                      <el-tag type="success" effect="dark">Success</el-tag>
                    </span>
              </template>
            </el-table-column>
            <el-table-column prop="Code" label="状态码" width="90"></el-table-column>
            <el-table-column
              prop="SearchID"
              label="查询标识"
              width="200"
              show-overflow-tooltip
            ></el-table-column>
            <el-table-column
              prop="Url"
              label="访问url"
              width="150"
              show-overflow-tooltip
            ></el-table-column>
            <el-table-column
              prop="Request"
              label="请求入参"
              width="150"
              show-overflow-tooltip
            >
            </el-table-column>
            <el-table-column
              prop="Response"
              label="请求回参"
              width="150"
              show-overflow-tooltip
            ></el-table-column>
            <el-table-column
              prop="Desc"
              label="描述"
              min-width="130"
              show-overflow-tooltip
            ></el-table-column>
            <el-table-column prop="operation" label="操作" width="80" fixed="right">
                <template slot-scope="scope">
                  <el-button
                    type="text"
                    class="status-blue"
                    size="small"
                    @click="toDetail(scope.row)"
                    >查看</el-button>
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
    <!-- 启用券模板 -->
    <el-dialog :title="'查看明细'" :visible.sync="dialogExamineVisible" width="900px" class="abow_dialog">
      <el-form :model="examineForm" label-width="100px" ref="examineForm" key="examineForm">
        <el-form-item label="请求入参">
          <json-viewer :value="examineForm.Request" :expand-depth=4 copyable></json-viewer> 
        </el-form-item>
        <el-form-item label="请求回参">
          <json-viewer :value="examineForm.Response" :expand-depth=4 copyable></json-viewer> 
        </el-form-item>
      </el-form>

      <div slot="footer" class="dialog-footer">
        <el-button @click="dialogExamineVisible = false">确 定</el-button>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination"; // Secondary package based on el-pagination
import { listYsfApiLogPage } from "@/api/log";
import { formatTime } from "@/utils/common";
import JsonViewer from "vue-json-viewer";
export default {
  components: { Pagination,JsonViewer },
  data() {
    return {
      form: {
        MallID: "",
        TraceID: "",
        Method: "",
        SearchID: "",
        Code: "",
        TimeStart: "",
        TimeEnd: "",
        IsError: "",
        RequestTime: [],
        CreateTimeStart: "",
        CreateTimeEnd: "",
        PageIndex: 1,
        PageSize: 10
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 0,
        pageData: [],
        listLoading: true
      },
      methodList: [
        { lable: "发券", value: "发券" },
        { lable: "券状态变更通知", value: "券状态变更通知" }
      ],
      examineForm: {
        Request: null,
        Response: null,
        Desc: ""
      },
      dialogExamineVisible: false
    };
  },
  created() {
    const start = new Date();
    const end = new Date();
    start.setHours(start.getHours() - 24);
    end.setHours(end.getHours() + 24);
    this.form.RequestTime = [this.formatTime(start), this.formatTime(end)];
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
      this.form.CreateTimeStart = this.form.RequestTime[0];
      this.form.CreateTimeEnd = this.form.RequestTime[1];
      listYsfApiLogPage(this.form).then(res => {
        if (res.m == 1) {
          this.table.pageData = res.d.LogList;
          this.table.total = res.d.TotalCount;
        }
        this.table.listLoading = false;
      });
    },

    //显示明细弹窗
    toDetail(info) {
      try{
        this.examineForm.Request = JSON.parse(info.Request);
      }catch(e){ 
        this.examineForm.Request = info.Request;
      }
      try{
        this.examineForm.Response = JSON.parse(info.Response);
      }catch(e){
        this.examineForm.Response = info.Response;
      }
      this.examineForm.Desc = info.Desc;

      this.dialogExamineVisible = true;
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
//dialog自适应高度，仅body内容部分滚动
.abow_dialog {
    display: flex;
    justify-content: center;
    align-items: Center;
    overflow: hidden;
    .el-dialog {
        margin: 0 auto !important;
        height: 90%;
        overflow: hidden;
        .el-dialog__body {
            position: absolute;
            left: 0;
            top: 54px;
            bottom: 0;
            right: 0;
            padding: 0;
            z-index: 1;
            overflow: hidden;
            overflow-y: auto;
        }
    }
}
</style>