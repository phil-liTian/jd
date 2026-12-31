<template>
  <div class="mg-con-box">
    <div class="mg-search-box" v-if="showSearchForm">
      <el-form ref="form" label-width="120px" size="large" v-if="!isims">
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="消息发送事件">
              <el-cascader :options="businessOptions" :props="props" v-model="businessOptionsStatus" collapse-tags
                clearable filterable @change="businessOptionsStatusHandle">
              </el-cascader>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="发送完成时间">
              <el-date-picker v-model="value1" type="datetimerange" @change="changeTime" range-separator="至"
                start-placeholder="开始日期" end-placeholder="结束日期" value-format="yyyy-MM-dd HH:mm:ss"
                format="yyyy-MM-dd HH:mm:ss" style="width: 100%">
              </el-date-picker>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="发送记录订单号">
              <el-input v-model="formData.recordId" placeholder="请输入"> </el-input>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="发送详情单号">
              <el-input v-model="formData.detailId" placeholder="请输入"> </el-input>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="发送渠道">
              <el-select style="width: 100%" v-model="formData.sendChannelId" clearable
                @clear="formData.sendChannelId = 0" placeholder="请选择">
                <el-option v-for="item in channelNameList" :key="item.value" :value="item.value"
                  :label="item.label"></el-option>
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="业务渠道单号">
              <el-input v-model="formData.businessNo" placeholder="请输入" clearable> </el-input>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="触发类型">
              <el-select style="width: 100%" v-model="formData.priorityType" clearable
                @clear="formData.priorityType = 0" placeholder="请选择">
                <el-option v-for="item in options" :key="item.value" :value="item.value"
                  :label="item.label"></el-option>
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="用户类型">
              <el-select style="width: 100%" v-model="formData.userType" clearable @clear="formData.userType = 0"
                placeholder="请选择">
                <el-option v-for="item in userList" :key="item.value" :value="item.value"
                  :label="item.label"></el-option>
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="模板名称">
              <el-input v-model="formData.templateName" placeholder="请输入"></el-input>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="用户ID">
              <el-input v-model="formData.userId" placeholder="请输入"></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="用户手机号">
              <el-input v-model="formData.mobile" placeholder="请输入"></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="发送结果">
              <el-select style="width: 100%" v-model="formData.sendResultType" clearable
                @clear="formData.sendResultType = 0" placeholder="请选择">
                <el-option v-for="item in sendTypeList" :key="item.value" :value="item.value"
                  :label="item.label"></el-option>
              </el-select>
            </el-form-item>
          </el-col>
        </el-row>
        <div class="divider" v-show="showMore">
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="发送流水单号">
                <el-input v-model="formData.flowId" placeholder="请输入"></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="模板ID">
                <el-input v-model="formData.templateId" placeholder="请输入"></el-input>
              </el-form-item>
            </el-col>
            <el-col :span="8">
              <el-form-item label="第三方渠道ID">
                <el-input v-model="formData.sourceUserId" placeholder="请输入"></el-input>
              </el-form-item>
            </el-col>
          </el-row>
        </div>
        <el-form-item>
          <el-button size="small" icon="el-icon-search" @click="getList(1)" round>查询</el-button>
          <el-button size="small" type="" icon="el-icon-refresh-right" @click="resetData" round>重置</el-button>
          <el-button size="small" @click="showMore = !showMore" round type="text">{{ showMore ? '收起' : '高级筛选'
            }}</el-button>
        </el-form-item>
      </el-form>
      <el-form ref="form" label-width="120px" size="small" v-else>
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="发送完成时间">
              <el-date-picker v-model="value1" type="datetimerange" @change="changeTime" range-separator="至"
                start-placeholder="开始日期" end-placeholder="结束日期" value-format="yyyy-MM-dd HH:mm:ss"
                format="yyyy-MM-dd HH:mm:ss" style="width: 100%">
              </el-date-picker>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="发送详情单号">
              <el-input v-model="formData.detailId" placeholder="请输入"> </el-input>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="发送渠道">
              <el-select style="width: 100%" v-model="formData.sendChannelId" clearable
                @clear="formData.sendChannelId = 0" placeholder="请选择">
                <el-option v-for="item in channelNameList" :key="item.value" :value="item.value"
                  :label="item.label"></el-option>
              </el-select>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="触发类型">
              <el-select style="width: 100%" v-model="formData.priorityType" clearable
                @clear="formData.priorityType = 0" placeholder="请选择">
                <el-option v-for="item in options" :key="item.value" :value="item.value"
                  :label="item.label"></el-option>
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="用户ID">
              <el-input v-model="formData.userId" placeholder="请输入"></el-input>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="用户手机号">
              <el-input v-model="formData.mobile" placeholder="请输入"></el-input>
            </el-form-item>
          </el-col>
        </el-row>
        <el-row :gutter="24">
          <el-col :span="8">
            <el-form-item label="发送结果">
              <el-select style="width: 100%" v-model="formData.sendResultType" clearable
                @clear="formData.sendResultType = 0" placeholder="请选择">
                <el-option v-for="item in sendTypeList" :key="item.value" :value="item.value"
                  :label="item.label"></el-option>
              </el-select>
            </el-form-item>
          </el-col>
          <el-col :span="8">
            <el-form-item label="第三方渠道ID">
              <el-input v-model="formData.sourceUserId" placeholder="请输入"></el-input>
            </el-form-item>
          </el-col>
        </el-row>
        <el-form-item>
          <el-button size="small" icon="el-icon-search" @click="getList(1)" round>查询</el-button>
          <el-button size="small" type="" icon="el-icon-refresh-right" @click="resetData" round>重置</el-button>
          <el-button size="small" @click="showMore = !showMore" round type="text" v-if="!isims">{{ showMore ? '收起' :
            '高级筛选' }}</el-button>
        </el-form-item>
      </el-form>
    </div>
    <div class="mg-operation-box" :class="{ 'padding-20': isims }">
      <el-button plain size="small" icon="el-icon-download" type="primary" @click="downloadHandle"
        :loading="downloading">下载</el-button>
    </div>

    <div class="mg-result-box" :class="{ 'padding-20': isims }">
      <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
        <el-table-column label="消息中心订单号"
          v-if="filterTableProp('recordId') || filterTableProp('detailId') || filterTableProp('flowId')">
          <el-table-column prop="recordId" label="发送记录订单号" width="260"
            v-if="filterTableProp('recordId')"></el-table-column>
          <el-table-column prop="detailId" label="发送详情单号" width="260"
            v-if="filterTableProp('detailId')"></el-table-column>
          <el-table-column prop="flowId" label="发送流水单号" width="260" v-if="filterTableProp('flowId')"></el-table-column>
        </el-table-column>
        <el-table-column label="消息来源业务"
          v-if="filterTableProp('moduleName') || filterTableProp('eventName') || filterTableProp('priorityType') || filterTableProp('businessNo')">
          <el-table-column prop="businessNo" label="业务渠道单号" width="180"
            v-if="filterTableProp('businessNo')"></el-table-column>
          <el-table-column prop="moduleName" label="来源业务" width=""
            v-if="filterTableProp('moduleName')"></el-table-column>
          <el-table-column prop="eventName" label="业务事件" width="130"
            v-if="filterTableProp('eventName')"></el-table-column>
          <el-table-column prop="priorityType" label="触发类型" width=""
            v-if="filterTableProp('priorityType')"></el-table-column>
        </el-table-column>
        <el-table-column label="消息发送内容"
          v-if="filterTableProp('sendChannelName') || filterTableProp('templateName') || filterTableProp('templateId') || filterTableProp('msgContent')">
          <el-table-column prop="sendChannelName" label="发送渠道" width="150"
            v-if="filterTableProp('sendChannelName')"></el-table-column>
          <el-table-column prop="templateName" label="消息模板" width="180"
            v-if="filterTableProp('templateName')"></el-table-column>
          <el-table-column prop="templateId" label="模板ID" width="400"
            v-if="filterTableProp('templateId')"></el-table-column>
          <el-table-column prop="msgContent" label="消息内容" width="380" v-if="filterTableProp('msgContent')">
            <template slot-scope="{ row }">
              <div v-html="row.msgContent"></div>
            </template>
          </el-table-column>
        </el-table-column>
        <el-table-column label="接收用户"
          v-if="filterTableProp('userType') || filterTableProp('userId') || filterTableProp('uuid') || filterTableProp('mobile') || filterTableProp('sourceType') || filterTableProp('sourceUserId')">
          <el-table-column prop="userType" label="用户类型" width="100"
            v-if="filterTableProp('userType')"></el-table-column>
          <el-table-column prop="userId" label="用户ID" width="100" v-if="filterTableProp('userId')"></el-table-column>
          <el-table-column prop="uuid" label="游客ID" width="260" v-if="filterTableProp('uuid')"></el-table-column>
          <el-table-column prop="mobile" label="用户手机号" width="120" v-if="filterTableProp('mobile')"></el-table-column>
          <el-table-column prop="sourceType" label="消息渠道ID类型" width="150"
            v-if="filterTableProp('sourceType')"></el-table-column>
          <el-table-column prop="sourceUserId" label="第三方渠道用户ID" width="280"
            v-if="filterTableProp('sourceUserId')"></el-table-column>
        </el-table-column>
        <el-table-column label="发送情况"
          v-if="filterTableProp('sendResultType') || filterTableProp('failReason') || filterTableProp('sendTime') || filterTableProp('completeTime')">
          <el-table-column prop="sendResultType" label="发送结果" width=""
            v-if="filterTableProp('sendResultType')"></el-table-column>
          <el-table-column prop="failReason" label="发送失败原因" width="340"
            v-if="filterTableProp('failReason')"></el-table-column>
          <el-table-column prop="sendTime" label="消息发送时间" width="180" v-if="filterTableProp('sendTime')">
            <template slot-scope="scope">
              {{ scope.row.sendTime ? scope.row.sendTime : "--" }}
            </template>
          </el-table-column>
          <el-table-column prop="completeTime" label="发送完成时间" width="180" v-if="filterTableProp('completeTime')">
            <template slot-scope="scope">
              {{ scope.row.completeTime ? parseTime(scope.row.completeTime) : "--" }}
            </template>
          </el-table-column>
        </el-table-column>
      </el-table>
    </div>
    <div class="mg-pagination-box">
      <el-pagination v-show="table.total > 0" @size-change="handleSizeChange" :current-page.sync="table.pageIndex"
        :page-size="table.pageSize" layout="total, sizes, prev, pager, next, jumper" @current-change="paginationFunc"
        :total="table.total">
      </el-pagination>
    </div>
  </div>
</template>

<script>
import { getChannels, getSendDetailPage, getModuleEventByMall, exportSendDetail, isCdpRoute } from "./api";
const getDay = (day, time, type = 1) => {
  var today = time ? new Date(time) : new Date();
  var targetday_milliseconds = today.getTime() + 1000 * 60 * 60 * 24 * day;
  today.setTime(targetday_milliseconds); //注意，这行是关键代码
  var tYear = today.getFullYear();
  var tMonth = today.getMonth();
  var tDate = today.getDate();
  tMonth = doHandleMonth(tMonth + 1);
  tDate = doHandleMonth(tDate);
  // return today
  return type == 1 ? tYear + "-" + tMonth + "-" + tDate + " 00:00:00" : tYear + "-" + tMonth + "-" + tDate + " 23:59:59";
}
function doHandleMonth (month) {
  var m = month;
  if (month.toString().length == 1) {
    m = "0" + month;
  }
  return m;
}
export default {
  name: 'msgSendDetail',
  data () {
    return {
      showMore: false,
      userList: [
        { value: 0, label: "全部" },
        { value: 1, label: "顾客" },
        { value: 2, label: "商户" },
        { value: 3, label: "项目" }
      ],
      sendTypeList: [
        { value: 0, label: "全部" },
        { value: 1, label: "等待发送" },
        { value: 2, label: "发送中" },
        { value: 3, label: "发送失败" },
        { value: 4, label: "发送成功" },
        { value: 5, label: "未获取发送结果" }
      ],
      sendChannelList: [
        { value: 0, label: "全部" },
        // { value: 1, label: "微信公众号订阅消息" },
        { value: 2, label: "微信小程序订阅消息" },
        { value: 3, label: "微信模板消息" },
        { value: 4, label: "短信" }
      ],
      form: {
        name: "",
        region: "",
        date1: "",
        date2: "",
        delivery: false,
        type: [],
        resource: "",
        desc: ""
      },
      route: '',
      searchData: {
        // LotteryType: 1,
        PrizeType: 1
      },
      formData: {}, //表单数据
      table: {
        pageIndex: 1,
        pageSize: 20,
        total: 20,
        pageData: [],
        listLoading: true
      },
      formRules: {
        ID: [{ required: true, message: "必填", trigger: "change" }],
        ExpNo: [{ required: true, message: "必填", trigger: "blur" }]
      },
      dialogVisible: false,
      dialogExpVisible: false,
      dialogExpInfoVisible: false,
      ExpData: { ExpNo: "" },
      dialogOPVisible: false,
      tableOP: {
        pageData: [],
        listLoading: true
      },
      imageUrl: "",
      expOptions: [],
      expOptions_2: [],
      lotteryID: 0,
      tableData: [],
      props: { multiple: false },
      businessOptions: [], //业务事件数组
      channelNameList: [], //发送渠道数组
      businessOptionsStatus: [],
      options: [
        {
          label: "全部",
          value: 0
        },
        {
          label: "首次发送",
          value: 1
        },
        {
          label: "补偿发送",
          value: 2
        },
        {
          label: "并行发送",
          value: 3
        }
      ], //
      value1: [], //时间数组
      formData: {
        msgId: "", //发送记录订单号
        beginCompleteTime: "",
        endCompleteTime: "",
        detailId: "",
        eventId: "",
        eventLabel: "",
        flowId: "",
        mobile: "",
        msgId: "",
        priorityType: "",
        sendChannelId: 0,
        sendResultType: 0,
        templateId: "",
        templateName: "",
        transactionId: "",
        userType: 0,
        userId: "",
        priorityType: 0,
        recordId: "",
        businessNo: '',
      },
      mallId: this.$store.getters.mallInfo.MallID || this.$route.query.mallID,
      filterData: [],
      showSearchForm: true,
      downloading: false,
      isims: false,
    };
  },
  methods: {
    handleCurrentChange (row) {
      this.table.pageIndex = row
      this.getList()
    },
    handleSizeChange (row) {
      this.table.pageSize = row
      this.getList()
    },
    show (props) {
      const { formData, filterData, mallId, route, isims } = props
      if (mallId) {
        this.mallId = mallId
      }
      if (formData && Object.keys(formData) && Object.keys(formData).length) {
        Object.assign(this.formData, formData)
        if (formData.businessOptionsStatus) {
          this.businessOptionsStatus = formData.businessOptionsStatus
        }
        // this.showSearchForm = false
      }
      if (filterData) {
        this.filterData = filterData
      }
      if (route) {
        this.route = route
      }
      if (isims) {
        this.isims = true
      }
      if (formData && formData.beginCompleteTime && formData.endCompleteTime) {
        this.value1 = [formData.beginCompleteTime, formData.endCompleteTime];
      } else {
        this.value1 = [getDay(-2), getDay(1)];
      }
      if (formData.eventId) {
        this.formData.eventId = formData.eventId
      }
      if (formData.eventLabel) {
        this.formData.eventLabel = formData.eventLabel
      }
      this.changeTime(true);
      this.getList();
      this.init();
      this.dialogVisible = true
    },
    filterTableProp (prop) {
      if (!prop) return true
      if (!this.filterData || !this.filterData.length) return true
      return this.filterData.findIndex(f => f === prop) === -1
    },
    resetData () {
      this.value1 = [getDay(-2), getDay(1)];
      this.businessOptionsStatus = [];
      this.formData = {
        msgId: "", //发送记录订单号
        beginCompleteTime: this.value1[0],
        endCompleteTime: this.value1[1],
        detailId: "",
        eventId: "",
        eventLabel: "",
        flowId: "",
        mobile: "",
        msgId: "",
        priorityType: "",
        sendChannelId: 0,
        sendResultType: 0,
        templateId: "",
        templateName: "",
        transactionId: "",
        userType: 0,
        userId: "",
        priorityType: 0
      };
    },
    changeTime (row) {
      if (!row) {
        this.value1 = [getDay(-2), getDay(1)];
        this.formData.beginCompleteTime = this.value1[0];
        this.formData.endCompleteTime = this.value1[1];
        return;
      }
      this.formData.beginCompleteTime = this.value1[0];
      this.formData.endCompleteTime = this.value1[1];
    },
    parseTime (time, cFormat) {
      if (arguments.length === 0) {
        return null;
      }
      const format = cFormat || "{y}-{m}-{d} {h}:{i}:{s}";
      let date;
      if (typeof time === "object") {
        date = time;
      } else {
        if (typeof time === "string" && /^[0-9]+$/.test(time)) {
          time = time.replace(/\-/g, "/");
          time = parseInt(time);
        }
        if (typeof time === "number" && time.toString().length === 10) {
          time = time * 1000;
        }
        date = new Date(time);
      }
      const formatObj = {
        y: date.getFullYear(),
        m: date.getMonth() + 1,
        d: date.getDate(),
        h: date.getHours(),
        i: date.getMinutes(),
        s: date.getSeconds(),
        a: date.getDay()
      };
      const time_str = format.replace(/{([ymdhisa])+}/g, (result, key) => {
        const value = formatObj[key];
        // Note: getDay() returns 0 on Sunday
        if (key === "a") {
          return ["日", "一", "二", "三", "四", "五", "六"][value];
        }
        return value.toString().padStart(2, "0");
      });
      return time_str;
    },
    async init () {
      let { d: arr2 } = await getModuleEventByMall({
        mallId: this.mallId,
        route: this.$route.query.route || ''
      });
      this.handleData2(arr2);

      //获取发送渠道
      let { d: channelNameList } = await getChannels({ mallId: this.mallId });
      let arr = channelNameList.map(m => {
        return {
          value: m.channelId,
          label: m.channelName
        }
      })
      arr.unshift({ value: 0, label: '全部' })
      this.channelNameList = arr
    },
    businessOptionsStatusHandle () {
      this.formData.eventId = this.businessOptionsStatus.length > 0 ? this.businessOptionsStatus[1] : "";
    },
    async getList (page) {
      this.table.listLoading = true;
      if (page) {
        this.table.pageIndex = page
      }
      let {
        d: { list: arr, totalCount: total }
      } = await getSendDetailPage({
        mallId: this.mallId,
        ...this.formData,
        pageSize: this.table.pageSize,
        pageIndex: this.table.pageIndex,
        route: this.route
      });

      this.table.listLoading = false;
      this.tableData = arr;
      this.table.total = total;
    },
    handleData2 (arr) {
      if (this.formData.eventId) {
        const _item = arr.find(f => f.eventId == this.formData.eventId)
        if (_item) {
          this.businessOptionsStatus = [_item.modelId, _item.eventId]
        }
      } else if (this.formData.eventLabel) {
        const _item = arr.find(f => f.eventLabel == this.formData.eventLabel)
        if (_item) {
          this.businessOptionsStatus = [_item.modelId, _item.eventId]
          this.formData.eventId = _item.eventId
        }
      } else {
        this.formData.eventId = this.businessOptionsStatus.length > 0 ? this.businessOptionsStatus[1] : "";
      }
      let arr1 = [];
      arr.map(item => {
        let index = arr1.findIndex(childItem => {
          return childItem.value == item.modelId;
        });
        if (index == -1) {
          arr1.push({
            value: item.modelId,
            label: item.moduleName
          });
        }
      });

      this.businessOptions = arr1.map(item => {
        item.children = arr.filter(childItem => {
          childItem.value = childItem.eventId;
          childItem.label = childItem.eventName;
          return childItem.modelId == item.value;
        });

        return item;
      });
      this.$nextTick(() => {
        const $el = document.querySelectorAll(".el-cascader-panel .el-cascader-node[aria-owns]");
        Array.from($el).map(item => item.removeAttribute("aria-owns"));
      });
    },
    paginationFunc (val) {
      this.table.pageIndex = val;
      this.table.listLoading = true;
      this.getList();
    },
    handleClose () {
      this.dialogVisible = false
    },
    async downloadHandle () {
      this.formData.eventId = this.businessOptionsStatus.length > 0 ? this.businessOptionsStatus[1] : ""
      const route = this.route
      const _data = {
        mallId: this.mallId,
        ...this.formData,
        pageSize: this.table.pageSize,
        pageIndex: this.table.pageIndex,
        route
      }
      this.downloading = true
      const res = await exportSendDetail(_data)
      this.downloading = false
      if (res.m === 1) {
        let _origin = ''
        const lh = location.origin;
        _origin = `${lh}/`
        this.$alert('请等待一段时间后去下载页面下载', '提示', {
          confirmButtonText: '下载列表',
          callback: action => {
            // CDP 兼容：cdp 路由跳转下载中心，mall 走导出列表
            const url = isCdpRoute()
              ? `${_origin}a/console/bim/manage/downCenter`
              : `${_origin}Export/ExportExcelList?mallID=${this.mallId}&groupID=6`
            window.open(url)
          }
        })
      } else {
        this.$message.error(res.d.msg)
      }
    }
  }
};
</script>
<style>
.avatar-uploader .el-upload {
  border: 1px dashed #d9d9d9;
  border-radius: 6px;
  cursor: pointer;
  position: relative;
  overflow: hidden;
}

.avatar-uploader .el-upload:hover {
  border-color: #409eff;
}

.avatar-uploader-icon {
  font-size: 28px;
  color: #8c939d;
  width: 120px;
  height: 120px;
  line-height: 120px;
  text-align: center;
}

.avatar {
  width: 120px;
  height: 120px;
  display: block;
}

.el-cascader {
  width: 100%;
}

.padding-20 {
  padding-left: 20px;
  padding-right: 20px;
}
</style>