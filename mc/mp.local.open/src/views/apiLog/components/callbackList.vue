<template>
  <div>
    <div class="mg-con-box">
      <div class="mg-search-box">
        <el-form
          ref="form"
          label-width="130px"
          size="large"
          class="search-form"
          :rules="rules"
          :model="searchData"
        >
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="AppID" prop="appId">
                <el-input
                  v-model="searchData.appId"
                  style="width: 100%"
                  clearable
                  placeholder="请输入"
                  filterable
                >
                </el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="公钥" prop="publicKey">
                <el-input
                  v-model="searchData.publicKey"
                  style="width: 100%"
                  clearable
                  placeholder="请输入"
                  filterable
                >
                </el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="Sign" prop="sign">
                <el-input
                  v-model="searchData.sign"
                  style="width: 100%"
                  clearable
                  placeholder="请输入"
                  filterable
                >
                </el-input>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="TraceID" prop="traceId">
                <el-input
                  v-model="searchData.traceId"
                  style="width: 100%"
                  clearable
                  placeholder="请输入"
                  filterable
                >
                </el-input>
              </el-form-item>
            </el-col>
            <el-col :span="9">
              <el-form-item label="请求时间">
                <el-date-picker
                  v-model="searchData.createTime"
                  type="datetimerange"
                  range-separator="至"
                  style="width: 100%"
                  value-format="yyyy-MM-dd HH:mm:ss"
                  :picker-options="pickerOptions"
                  align="right"
                ></el-date-picker>
              </el-form-item>
            </el-col>
          </el-row>
          <el-form-item>
            <el-button size="small" icon="el-icon-search" round @click="searchHandle">
              查询
            </el-button>
            <el-button size="small" icon="el-icon-delete" round @click="clearSearchData">
              清除
            </el-button>
          </el-form-item>
        </el-form>
      </div>
      <div class="mg-operation-box"></div>
      <div class="mg-result-box">
        <transition name="fade">
          <el-table ref="multipleTable" v-if="table.pageData.length" :data="table.pageData" stripe>
            <el-table-column label="请求时间" prop="requestTime" width="180" />
            <el-table-column label="状态" prop="status" width="80">
              <template slot-scope="scope">
                {{ scope.row.status == 1 ? "成功" : "失败" }}
              </template>
            </el-table-column>
            <el-table-column label="回调url" prop="url" width="200" show-overflow-tooltip />
            <el-table-column label="开放平台url" prop="openUrl" width="200" show-overflow-tooltip />
            <el-table-column label="APPID" prop="appId" width="200" show-overflow-tooltip />
            <el-table-column label="PublicKey" prop="publicKey" width="100" />
            <el-table-column label="Sign" prop="sign" width="160" />
            <el-table-column label="TraceID" prop="traceId" width="180" show-overflow-tooltip />
            <el-table-column label="请求数据" prop="cipherJson" show-overflow-tooltip />
            <el-table-column label="返回数据" prop="responseJson" show-overflow-tooltip />
            <el-table-column label="异常描述" prop="exceptionDesc" show-overflow-tooltip />
            <el-table-column label="操作" fixed="right" width="180"
              ><template slot-scope="scope">
                <el-button type="text" size="small" @click="detail(scope.row)">查看日志</el-button>
                <el-button type="text" size="small" @click="showApiDetail(scope.row)"
                  >查看接口日志</el-button
                >
              </template></el-table-column
            >
          </el-table>
        </transition>
      </div>
      <EmptyArea v-show="!this.table.listLoading && !this.table.pageData.length" />
      <div class="mg-pagination-box">
        <Pagination
          v-show="table.total > 0"
          :total="table.total"
          :autoScroll="false"
          :page.sync="table.pageIndex"
          :limit.sync="table.pageSize"
          @pagination="paginationFunc"
        />
      </div>
    </div>

    <el-dialog :title="'查看日志'" :visible.sync="dialogExamineVisible" width="900px">
      <el-form :model="examineForm" label-width="100px" ref="examineForm" key="examineForm">
        <el-form-item label="请求数据">
          <json-viewer :value="examineForm.request" :expand-depth="4" copyable></json-viewer>
        </el-form-item>
        <el-form-item label="返回数据">
          <json-viewer :value="examineForm.response" :expand-depth="4" copyable></json-viewer>
        </el-form-item>
      </el-form>
    </el-dialog>
  </div>
</template>
<script>
import Pagination from "@/components/Pagination";
import { getReactionLogList } from "@/api/apiLog";
import EmptyArea from "@/components/MP/empty";
import JsonViewer from "vue-json-viewer";
export default {
  name: "callbackList",
  components: {
    Pagination,
    EmptyArea,
    JsonViewer
  },
  data() {
    return {
      dialogExamineVisible: false,
      examineForm: {
        request: {}
      },
      form: {
        appId: "",
        traceId: "",
        apiName: "",
        publicKey: "",
        sign: "",
        createTime: []
      },
      rules: {},
      searchData: {
        type: 0
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 1,
        pageData: [],
        listLoading: false
      },
      pickerOptions: {
        shortcuts: [
          {
            text: "今天",
            onClick(picker) {
              const end = new Date();
              const start = new Date(new Date().toLocaleDateString());
              picker.$emit("pick", [start, end]);
            }
          },
          {
            text: "昨天",
            onClick(picker) {
              const end = new Date(new Date().toLocaleDateString());
              const start = new Date();
              start.setTime(end.getTime() - 3600 * 1000 * 24 * 1);
              picker.$emit("pick", [start, end]);
            }
          },
          {
            text: "最近3天",
            onClick(picker) {
              const end = new Date();
              const start = new Date();
              start.setTime(start.getTime() - 3600 * 1000 * 24 * 3);
              picker.$emit("pick", [start, end]);
            }
          },
          {
            text: "最近7天",
            onClick(picker) {
              const end = new Date();
              const start = new Date();
              start.setTime(start.getTime() - 3600 * 1000 * 24 * 7);
              picker.$emit("pick", [start, end]);
            }
          },
          {
            text: "最近1个月",
            onClick(picker) {
              const end = new Date();
              const start = new Date();
              start.setTime(start.getTime() - 3600 * 1000 * 24 * 30);
              picker.$emit("pick", [start, end]);
            }
          }
        ]
      }
    };
  },
  mounted() {
    this.searchHandle();
  },
  methods: {
    clearSearchData() {
      this.searchData = this.$options.data().searchData;
    },
    searchHandle() {
      this.table.pageIndex = 1;
      this.table.listLoading = true;
      this.table.pageData = [];
      this.getList();
    },
    // 调用后台列表查询接口
    async getList() {
      let submitdata = {};
      submitdata = { ...this.searchData, ...this.table };

      if (submitdata.createTime != null) {
        submitdata.requestStartTime = submitdata.createTime[0];
        submitdata.requestEndTime = submitdata.createTime[1];
      }

      let res = await getReactionLogList(submitdata);
      let result = res.d || {};
      let { data, totalCount } = result.data || {};
      this.table.listLoading = false;
      this.table.pageData = data;
      this.table.total = totalCount;
    },
    // 分页函数
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.getList();
    },
    detail(row) {
      try {
        this.examineForm.request = JSON.parse(row.cipherJson);
      } catch (e) {
        let tempJson = { context: row.cipherJson };
        this.examineForm.request = JSON.parse(JSON.stringify(tempJson));
      }

      try {
        this.examineForm.response = JSON.parse(row.responseJson);
      } catch (e) {
        let tempJson = { context: row.responseJson };
        this.examineForm.response = JSON.parse(JSON.stringify(tempJson));
      }

      this.dialogExamineVisible = true;
    },
    showApiDetail(row) {
      this.$router.push({
        name: "logList",
        query: { a: "1", traceId: row.traceId }
      });
    }
  }
};
</script>
<style scoped lang="scss">
.demo-drawer__content {
  height: 800px;
  overflow-y: scroll;
}
.demo-drawer__footer {
  text-align: right;
}
.mg-search-num {
  color: #909399;
}
.demo-title {
  font-size: 18px;
  color: #444;
}
::v-deep.birthMonthDay-Select {
  .el-icon-d-arrow-left,
  .el-icon-d-arrow-right {
    display: none;
  }
}
.wd-158 {
  width: 158px;
}
</style>
