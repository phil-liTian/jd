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
                <!-- <el-select v-model="searchData.MallID" placeholder="请选择"
                  remote 
                  :remote-method="loadMallList"
                   :loading="searchLoading"
                  clearable filterable>
                  <el-option v-for="item in matchMallList" :key="item.MallID"
                    :label="'[' + item.MallID + ']' + item.MallName" :value="item.MallID">
                  </el-option>
                </el-select> -->
                <mall-select v-model="searchData.MallID"></mall-select>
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
              <el-form-item label="TracingID">
                <el-input v-model="searchData.TracingID" placeholder="请输入TracingID"> </el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="供应商">
                <el-input v-model="searchData.Supplier" placeholder="请输入供应商"> </el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="模糊入参">
                <el-input v-model="searchData.Args" placeholder="请输入接口入参"> </el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="模糊返回">
                <el-input v-model="searchData.ReponseArgs" placeholder="请输入接口返回"> </el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="开始时间">
                <el-date-picker v-model="searchData.StartTime" style="width: 100%;" value-format="yyyy-MM-dd HH:mm:ss"
                  type="datetime" placeholder="选择开始时间">
                </el-date-picker>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="结束时间">
                <el-date-picker v-model="searchData.EndTime" style="width: 100%;" value-format="yyyy-MM-dd HH:mm:ss"
                  type="datetime" placeholder="选择结束时间">
                </el-date-picker>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="接口域名">
                <template #label>
                      接口域名
                      <el-tooltip content="访问接口的域名，不需要端口号" placement="top">
                      <i class="el-icon-question" style="cursor: pointer;"></i>
                      </el-tooltip>
                    </template>
                <el-input v-model="searchData.ServerHost" placeholder="请输入接口域名"> </el-input>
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
          <el-table-column label="结果"  width="50">
            <template slot-scope="{ row }">
              <i v-if="row.IsSuccess" style="color: #009933;font-size: 24px;font-weight: 1000;"
                class="el-icon-check"></i>
              <i v-else style="color: red;font-size: 24px;font-weight: 1000;" class="el-icon-close"></i>
            </template>
          </el-table-column>
          <el-table-column prop="MallId" label="商场ID" width="70"></el-table-column>
          <el-table-column prop="MallName" label="商场名称" width="180"></el-table-column>
          <el-table-column prop="Supplier" label="供应商" width="130"></el-table-column>
          <el-table-column label="方法(耗时毫秒)" width="200">
            <template slot-scope="{ row }">
              {{ row.Method }}({{ row.Mills }})
            </template>
          </el-table-column>
          <el-table-column label="描述[三方接口名称]" width="220">
            <template slot-scope="{ row }">
              <el-tooltip effect="light" :content="row.Description" placement="top-start">
                <span>{{ row.Description | ellipsis(18) }}</span>
              </el-tooltip>
            </template>
          </el-table-column>
          <el-table-column label="TracingID" width="250" v-if="checkPermission('TracingView')">
            <template slot-scope="{ row }">
              <el-link :href="tracingUrl+'?traceId=' + row.TracingID" target="_blank" type="primary">{{
          row.TracingID }}</el-link>
            </template>
          </el-table-column>
          <el-table-column label="输入参数" width="250">
            <template slot-scope="{ row }">
              <!-- <el-tooltip effect="light" :content="row.Request" placement="top-start">
                
              </el-tooltip> -->
              <span @click="showBwDetail(row, 1)">{{ row.Request | ellipsis(40) }}</span>
            </template>
          </el-table-column>
          <el-table-column label="返回结果" width="250">
            <template slot-scope="{ row }">
              <!-- <el-tooltip effect="light" :content="row.Response" placement="top-start">
                <span @click="showBwDetail(row, 2)">{{ row.Response | ellipsis(30) }}</span>
              </el-tooltip> -->
              <span @click="showBwDetail(row, 2)">{{ row.Response | ellipsis(40) }}</span>
            </template>
          </el-table-column>
          <el-table-column label="请求时间/记录时间" width="180">
            <template slot-scope="{ row }">
              {{ row.StartTime }}<br>
              {{ row.TimeStamp }}
            </template>
          </el-table-column>
          <el-table-column prop="operation" label="操作" width="120" fixed="right" align="center">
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
    <el-dialog :visible.sync="dialogBWVisible" width="50%">
      <template #title>
        <div class="custom-dialog-header">
          <h4 style="font-size: 16px;padding: 2px;color:#666!important">接口地址</h4>
          <span style="font-size: 16px;color: #000;font-weight: bold; word-wrap: break-word;overflow-wrap: break-word; ">{{ logRowData.Url }}</span>
        </div>
      </template>
      <div>
        <h4 style="font-size: 16px;padding: 2px;">
          {{ logRowData.type == 1 ? "请求详情" : "返回详情" }}
          <el-button @click="copyBw(logRowData.type)" id="copyBtn" style="font-size: 16px;padding-left: 20px;"
            type="text">复制</el-button>
        </h4>
        <div class="code-container" v-if="logRowData.type == 1">
          <codeFormatter :code="logRowData.RequestReal">
          </codeFormatter>
        </div>
        <div class="code-container" v-else>
          <codeFormatter :code="logRowData.Response">
          </codeFormatter>
        </div>
        <!-- <FormattedData v-if="logRowData.type == 1" :data="logRowData.RequestReal" />
        <FormattedData v-else :data="logRowData.Response" /> -->
      </div>
    </el-dialog>
    <el-dialog :visible.sync="dialogLogVisible" width="60%">
      <template #title>
        <div class="custom-dialog-header">
          <h4 style="font-size: 16px;padding: 10px 2px 8px 2px;color:#666!important">接口地址</h4>
          <span style="font-size: 16px;color: #000;font-weight: bold;word-wrap: break-word;overflow-wrap: break-word;">{{ logRowData.Url }}</span>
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
              <!-- <FormattedData :data="logRowData.RequestReal" /> -->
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

              <!-- <FormattedData :data="logRowData.Response" /> -->
            </div>
          </el-col>
        </el-row>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination";
import FormattedData from "@/components/formattedData";
import codeFormatter from "@/components/code/codeFormatter";
import MallSelect from "@/components/mallSelect";
import { LogList } from "@/api/monitor";
import { GetMallList, GetCommonApiList } from "@/api/customtools";
import { handleClipboard } from "@/utils/clipboard"

export default {
  components: { Pagination, FormattedData, codeFormatter,MallSelect },
  data() {
    return {
      searchData: {
        pageInfo: {
          pageIndex: 1,
          pageSize: 20
        },
        StartTime: this.$moment().startOf('day').format('yyyy-MM-DD HH:mm:ss'),
        EndTime: this.$moment().endOf('day').format('yyyy-MM-DD HH:mm:ss'),
        MallID: null,
        Method: null,
        Supplier:null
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
      matchMallList:[],
      dialogBWVisible: false,
      logRowData: {
        "ID": null,
        "Mills": 63,
        "Url": "https://sapapi.v4.lol580.com/webhook/mallcoo/bonuspointsx",
        "Request": "{\"TradeID\":\"comsume_20240726_4\",\"DeviceID\":\"\",\"TradeTime\":\"2024-07-26T10:37:01+08:00\",\"ConsBonusOrigin\":3,\"PayType\":0,\"AppChannelID\":\"\",\"AppChannelName\":\"\",\"BusinessSourceID\":0,\"BonusAction\":1,\"Bonus\":60.0,\"CurrentBonus\":143.0,\"Desc\":\"\",\"TradeSerialNo\":\"1213fdfddfd\",\"TradeNo\":\"1213fdfddfd\",\"ConsumePhotoList\":[],\"Amount\":30.0,\"CommercialTypeName\":\"休闲娱乐\",\"CommercialTypeID\":160,\"Mobile\":\"13642362764\",\"CardNo\":\"MPCRM0000102963\",\"UserID\":4598432,\"ShopCode\":\"246\",\"ShopName\":\"adidas\",\"ShopID\":1000068,\"MallID\":10008,\"BasicConsumeBonus\":60.0}",
        "Response": "https://sapapi.v4.lol580.com/webhook/mallcoo/bonuspointsx",
        "Method": "ConsumeBonusNotify",
        "HttpMethod": "HttpPost",
        "IsSuccess": false,
        "Exception": "接口异常，状态码:404 NotFound",
        "ExceptionMessage": "接口异常，状态码:404 NotFound",
        "MallId": 10008,
        "HttpmessageType": "Vip",
        "RequestArgs": "{\"TradeID\":\"comsume_20240726_4\",\"DeviceID\":\"\",\"TradeTime\":\"2024-07-26T10:37:01+08:00\",\"ConsBonusOrigin\":3,\"PayType\":0,\"AppChannelID\":\"\",\"AppChannelName\":\"\",\"BusinessSourceID\":0,\"BonusAction\":1,\"Bonus\":60.0,\"CurrentBonus\":143.0,\"Desc\":\"\",\"TradeSerialNo\":\"1213fdfddfd\",\"TradeNo\":\"1213fdfddfd\",\"ConsumePhotoList\":[],\"Amount\":30.0,\"CommercialTypeName\":\"休闲娱乐\",\"CommercialTypeID\":160,\"Mobile\":\"13642362764\",\"CardNo\":\"MPCRM0000102963\",\"UserID\":4598432,\"ShopCode\":\"246\",\"ShopName\":\"adidas\",\"ShopID\":1000068,\"MallID\":10008,\"BasicConsumeBonus\":60.0}",
        "ResponseEncrypt": null,
        "RequestEncrypt": null,
        "TimeStamp": "2024-07-26 10:39:53",
        "StatusCode": 404,
        "StartTime": "2024-07-26 10:39:53",
        "Description": "[webhook/mallcoo/bonuspoints]",
        "KeyWords": "",
        "RequestPlainText": "{\"TradeID\":\"comsume_20240726_4\",\"DeviceID\":\"\",\"TradeTime\":\"2024-07-26T10:37:01+08:00\",\"ConsBonusOrigin\":3,\"PayType\":0,\"AppChannelID\":\"\",\"AppChannelName\":\"\",\"BusinessSourceID\":0,\"BonusAction\":1,\"Bonus\":60.0,\"CurrentBonus\":143.0,\"Desc\":\"\",\"TradeSerialNo\":\"1213fdfddfd\",\"TradeNo\":\"1213fdfddfd\",\"ConsumePhotoList\":[],\"Amount\":30.0,\"CommercialTypeName\":\"休闲娱乐\",\"CommercialTypeID\":160,\"Mobile\":\"13642362764\",\"CardNo\":\"MPCRM0000102963\",\"UserID\":4598432,\"ShopCode\":\"246\",\"ShopName\":\"adidas\",\"ShopID\":1000068,\"MallID\":10008,\"BasicConsumeBonus\":60.0}",
        "RequestHeader": "{}",
        "RequestContentType": "application/json;charset=utf-8",
        "Supplier": "瓦松",
        "Channel": null,
        "TracingID": "66a30c797f311d959cb000100046",
        "MallName": "猫酷标准测试商场（勿动）",
        RequestReal: "",
      },
      dialogLogVisible: false,
      requestType: true,
      searchLoading:false,
      tracingUrl:process.env.VUE_APP_TRACING_URL
    };
  },
  mounted() {
    if (this.$route.query.mallid) {
      this.searchData.MallID = parseInt(this.$route.query.mallid)
    }
    if (this.$route.query.method) {
      this.searchData.Method = this.$route.query.method
    }
    if (this.$route.query.supplier) {
      this.searchData.Supplier = this.$route.query.supplier
    }
    this.getInitData();

    console.log('1',process.env.VUE_APP_TRACING_URL)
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
    async getInitData() {
      let response = await GetMallList({})
      if (response.m == 1) {
        this.mallList = response.d;
        this.matchMallList = this.mallList.slice(0, 10);
        if(this.searchData.MallID == null)
          this.searchData.MallID=response.d[0].MallID
      }
      GetCommonApiList({}).then(response => {
        if (response.m == 1) {
          this.apiList = response.d;
        }
      });
      this.getList();
    },
    getList(c) {
      if (c) {
        this.searchData.pageInfo.pageIndex = 1;
         this.table.pageIndex = 1;
      }
      // 日期判断
      if (this.searchData.StartTime && !this.searchData.EndTime) {
        this.searchData.EndTime = this.$moment(this.searchData.StartTime)
          .endOf('month').format('yyyy-MM-DD HH:mm:ss')
      }
      else if (!this.searchData.StartTime && this.searchData.EndTime) {
        this.searchData.StartTime = this.$moment(this.searchData.EndTime)
          .startOf('month').format('yyyy-MM-DD HH:mm:ss')
      }
      else if (!this.searchData.StartTime && !this.searchData.EndTime) {
        this.searchData.StartTime = this.$moment().startOf('day').format('yyyy-MM-DD HH:mm:ss')
        this.searchData.EndTime = this.$moment().endOf('day').format('yyyy-MM-DD HH:mm:ss')
      }

      if (!this.$moment(this.searchData.StartTime).isSame(this.$moment(this.searchData.EndTime), 'month')) {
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
