<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-search-box">
        <el-form ref="form" label-width="120px" size="large">
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="商场">
                <el-select v-model="searchData.MallID" placeholder="请选择" filterable clearable>
                  <el-option v-for="item in mallList" :key="item.MallID"
                    :label="'[' + item.MallID + ']' + item.MallName" :value="item.MallID">
                  </el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="是否成功">
                <el-select v-model="searchData.IsSuccess" clearable>
                  <el-option :value="1" label="成功"></el-option>
                  <el-option :value="0" label="失败"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="接口名称">
                <el-select filterable v-model="searchData.Method" clearable allow-create placeholder="请选择">
                  <el-option v-for="item in apiList" :key="item.ApiCode" :label="item.ApiCode" :value="item.ApiCode">
                    <span style="float: left">{{ item.ApiCode }}</span>
                    <span style="float: right; color: #8492a6; font-size: 13px">{{ item.ApiName }}</span>
                  </el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="模糊参数">
                <el-input v-model="searchData.Args" placeholder="请输入接口入参"> </el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="开始时间">
                <el-date-picker v-model="searchData.StartTime" style="width: 100%;" value-format="yyyy-MM-dd HH:mm:ss" type="datetime" placeholder="选择开始时间">
                </el-date-picker>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="结束时间">
                <el-date-picker v-model="searchData.EndTime" style="width: 100%;"  value-format="yyyy-MM-dd HH:mm:ss"  type="datetime" placeholder="选择结束时间">
                </el-date-picker>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="是否超时">
                <el-select v-model="searchData.IsTimeout" clearable>
                  <el-option :value="1" label="是"></el-option>
                  <el-option :value="0" label="否"></el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="耗时大于">
                <el-select v-model="searchData.SpendTimeMin" clearable>
                  <el-option :value="10" label="10秒"></el-option>
                  <el-option :value="9" label="9秒"></el-option>
                  <el-option :value="8" label="8秒"></el-option>
                  <el-option :value="7" label="7秒"></el-option>
                  <el-option :value="6" label="6秒"></el-option>
                  <el-option :value="5" label="5秒"></el-option>
                  <el-option :value="4" label="4秒"></el-option>
                  <el-option :value="3" label="3秒"></el-option>
                  <el-option :value="2" label="2秒"></el-option>
                  <el-option :value="1" label="1秒"></el-option>
                </el-select>
              </el-form-item>
            </el-col>



          </el-row>
          <el-form-item>
            <el-button size="small" icon="el-icon-search" @click="getList" type="primary" plain>查询</el-button>
          </el-form-item>
        </el-form>
      </div>

      <div class="mg-result-box">
        <el-table v-loading="table.listLoading" :data="tableData" stripe>
          <el-table-column label="是否成功" >
            <template slot-scope="{ row }">
              <i v-if="row.IsSuccess" style="color: #009933;font-size: 24px;font-weight: 1000;"
                class="el-icon-check"></i>
              <i v-else style="color: red;font-size: 24px;font-weight: 1000;" class="el-icon-close"></i>
            </template>
          </el-table-column>
          <el-table-column prop="MallId" label="商场ID" ></el-table-column>
          <el-table-column label="方法(耗时毫秒)" >
            <template slot-scope="{ row }">
              {{ row.Method }}({{ row.Mills }})
            </template>
          </el-table-column>
          <el-table-column label="请求时间" >
            <template slot-scope="{ row }">
              {{ row.StartTime }}
            </template>
          </el-table-column>
          <el-table-column label="记录时间">
            <template slot-scope="{ row }">
              {{ row.TimeStamp }}
            </template>
          </el-table-column>
          <el-table-column prop="operation" label="操作" width="130" fixed="right" align="center">
            <template slot-scope="{ row }">
              <el-button type="text" size="small" @click="showLogDetail(row, 1)">查看详情</el-button>
            </template>
          </el-table-column>
        </el-table>
      </div>
      <div class="mg-pagination-box">
        <pagination v-show="table.total > 0" :total="table.total" :page.sync="table.pageIndex"
          :limit.sync="table.pageSize" @pagination="paginationFunc" />
      </div>
    </div>
    <el-dialog :visible.sync="dialogBWVisible"  width="50%">
      <template #title>
        <div class="custom-dialog-header">
          <h4 style="font-size: 16px;padding: 2px;color:#666!important">接口地址</h4>
          <span style="font-size: 16px;color: #000;font-weight: bold; word-wrap: break-word;overflow-wrap: break-word;">{{ logRowData.Url }}</span>
        </div>
      </template>
      <div>
        <h4 style="font-size: 16px;padding: 2px;">
          {{ logRowData.type == 1 ? "请求详情" : "返回详情" }}
          <el-button @click="copyBw(logRowData.type)" id="copyBtn" style="font-size: 16px;padding-left: 20px;"
            type="text">复制</el-button>
        </h4>
        <div class="code-container">
                <codeFormatter v-if="logRowData.type == 1" :code="logRowData.RequestReal" />
        <codeFormatter v-else :code="logRowData.Response" />
              </div>
        
      </div>
    </el-dialog>
    <el-dialog :visible.sync="dialogLogVisible"  width="60%">
      <template #title>
        <div class="custom-dialog-header">
          <h4 style="font-size: 16px;padding: 10px 2px 8px 2px;color:#666!important">接口地址</h4>
          <span style="font-size: 16px;color: #000;font-weight: bold; word-wrap: break-word;overflow-wrap: break-word;">{{ logRowData.Url }}</span>
        </div>
      </template>
      <div class="custom-table-container">
        <el-row>
          <el-col :span="7"><span class="title_pre">商场ID：</span>{{ logRowData.MallId }}</el-col>
          <el-col :span="7"><span class="title_pre">是否成功：</span><i v-if="logRowData.IsSuccess"
              style="color: #009933;font-size: 16px;font-weight: 1000;" class="el-icon-check"></i>
            <i v-else style="color: red;font-size: 16px;font-weight: 1000;" class="el-icon-close"></i></el-col>
          <el-col :span="10"><span class="title_pre">方法(耗时毫秒)：</span>{{ logRowData.Method }}({{ logRowData.Mills
            }})</el-col>
        </el-row>
        <el-row :gutter="20">
          <el-col :span="12"><span class="title_pre">请求时间：</span> {{ logRowData.StartTime }}~{{ logRowData.TimeStamp
            }}</el-col>
          <el-col :span="12"><span class="title_pre">第三方接口返回异常：</span><span style="color:red;">{{
          logRowData.ExceptionMessage }}</span></el-col>
        </el-row>
        <el-row :gutter="20">
          <el-col :span="12"><span class="title_pre">ContentType：</span>
            {{ logRowData.RequestContentType }}</el-col>
          <el-col :span="12"><span class="title_pre">Headers：</span>{{ logRowData.RequestHeader }}</el-col>
        </el-row>

        <el-row :gutter="20">
          <el-col :span="12">
            <div>
              <h4 style="font-size: 16px;padding: 8px 2px;">
                请求详情
                <el-button @click="copyBw(1)" id="copyBtn" style="font-size: 16px;padding-left: 20px;"
                  type="text">复制</el-button>
                <el-switch style="display: block;padding: 9px 15px;" @change="requestSwitch" v-model="requestType" active-color="#409EFF"
                  inactive-color="#ff4949" active-text="实际报文" inactive-text="原始报文">
                </el-switch>
              </h4>
              <div class="code-container">
                <codeFormatter  :code="logRowData.RequestReal">
                </codeFormatter>
              </div>
            </div>
          </el-col>
          <el-col :span="12">
            <div>
              <h4 style="font-size: 16px;padding: 8px 2px;">
                返回详情<el-button @click="copyBw(2)" id="copyBtn" style="font-size: 16px;padding-left: 20px;"
                  type="text">复制</el-button>
              </h4>
              <div class="code-container">
                <codeFormatter  :code="logRowData.Response">
                </codeFormatter>
              </div>
            </div>
          </el-col>
        </el-row>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import codeFormatter from "@/components/code/codeFormatter";
import FormattedData from "@/components/formattedData";
import {
  LogList,GetCommonApiList
} from "@/api/park";
import { GetMallList } from "@/api/customtools";
import { handleClipboard } from "@/utils/clipboard"
export default {
  components: { Pagination,FormattedData, codeFormatter},
  data() {
    return {
      searchData: {
        pageInfo: {
          PageIndex: 1,
          PageSize: 20
        },
        StartTime: this.$moment().startOf('day').format('yyyy-MM-DD HH:mm:ss'),
        EndTime: this.$moment().endOf('day').format('yyyy-MM-DD HH:mm:ss'),
        MallID: null,
        Method: null
      },
      table: {
        pageIndex: 1,
        pageSize: 20,
        total: 20,
        pageData: [],
        listLoading: true
      },
      tableData: [],
      apiList: [],
      mallList: [],
      dialogBWVisible: false,
      logRowData: {},
      dialogLogVisible: false,
      requestType: true
    };
  },
  mounted() {
    this.getInitData();
  },

  methods: {
    showLogDetail(row, type) {
      row.type = type
      row.RequestReal = row.Request
      this.requestType = true
      this.logRowData = row
      this.dialogLogVisible = true
    },
    requestSwitch() {
      if (this.requestType) {
        this.logRowData.RequestReal = this.logRowData.Request
      }
      else if (this.logRowData.RequestPlainText)
        this.logRowData.RequestReal = this.logRowData.RequestPlainText
    },
    showBwDetail(row, type) {
      row.type = type
      row.RequestReal = row.Request
      this.logRowData = row
      this.dialogBWVisible = true
    },
    getInitData() {
      GetMallList({}).then(response => {
        if (response.m == 1) {
          this.mallList = response.d;
          if (this.$route.query.mallid) {
            this.searchData.MallID = parseInt(this.$route.query.mallid)
            
          }
          else if(response.d!=null&&response.d.length>0){
            this.searchData.MallID = parseInt(response.d[0].MallID)
          }
          this.getList();
        }
      });
      GetCommonApiList({}).then(response => {
        if (response.m == 1) {
          this.apiList = response.d;
          // 带参处理
          if (this.$route.query.method) {
            this.searchData.Method = this.$route.query.method
            this.getList();
          }
        }
      });
      this.getList();
    },
    getList(c) {
      if (c) {
        this.searchData.pageInfo.pageIndex = 1;
      }
      // 日期判断
      if(this.searchData.StartTime&&!this.searchData.EndTime){
        this.searchData.EndTime = this.$moment(this.searchData.StartTime)
          .endOf('month').format('yyyy-MM-DD HH:mm:ss')
      }
      else if(!this.searchData.StartTime&&this.searchData.EndTime){
        this.searchData.StartTime = this.$moment(this.searchData.EndTime)
        .startOf('month').format('yyyy-MM-DD HH:mm:ss')
      }
      else if(!this.searchData.StartTime&&!this.searchData.EndTime)
      {
        this.searchData.StartTime = this.$moment().startOf('day').format('yyyy-MM-DD HH:mm:ss')
        this.searchData.EndTime = this.$moment().endOf('day').format('yyyy-MM-DD HH:mm:ss')
      }
      
      if(!this.$moment(this.searchData.StartTime).isSame(this.$moment(this.searchData.EndTime), 'month')){
        this.$message.error("不支持跨月查询")
        return;
      }
      this.table.listLoading = true
      LogList(this.searchData).then(response => {
        if (response.m == 1) {
          this.tableData = response.d;
          this.table.total = response.c;
        }
        this.table.listLoading = false;
      });
    },
    paginationFunc(e) {
      this.table.pageIndex = this.searchData.pageInfo.pageIndex = e.page;
      this.table.pageSize = this.searchData.pageInfo.pageSize = e.limit;
      this.table.listLoading = true;
      this.getList();
    },
    copyBw(ty) {
      // 复制报文
      handleClipboard(ty == 1 ? this.logRowData.RequestReal : this.logRowData.Response, "#copyBtn")
    }
  },
  filters: {
    ellipsis(value, len) {
      if (!value) return "";
      if (value.length > len) {
        return value.slice(0, len) + "...";
      }
      return value;
    }
  }
};
</script>
<style scoped>
::v-deep .el-dialog__body {
  padding: 10px 20px;
}

::v-deep .el-row {
  margin-top: 20px;
  font-size: 16px;
}

::v-deep .el-switch {
  display: unset !important;
  padding-left: 20px;
}

.title_pre {
  font-weight: bold;
  color: #666;
}

.code-container {
  height: 300px;
  overflow-y: scroll;
}
</style>
