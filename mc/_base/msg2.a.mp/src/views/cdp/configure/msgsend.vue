<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="170px" size="large">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="消息发送事件">
                  <el-cascader
                    :options="businessOptions"
                    :props="props"
                    v-model="businessOptionsStatus"
                    collapse-tags
                    clearable
                    filterable
                  >
                  </el-cascader>
                  <!-- <el-select v-model="eventId" clearable placeholder="请选择">
                    <el-option-group
                      v-for="group in businessOptions"
                      :key="group.label"
                      :label="group.label">
                      <el-option
                        v-for="item in group.children"
                        :key="item.value"
                        :label="item.label"
                        :value="item.value">
                      </el-option>
                    </el-option-group>
                  </el-select> -->
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="发送记录订单号">
                  <el-input v-model="recordId" placeholder="请输入" clearable> </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="业务发送订单号">
                  <el-input v-model="businessId" placeholder="请输入" clearable> </el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="业务发生时间">
                  <el-date-picker
                    v-model="value1"
                    type="datetimerange"
                    class="mg-el-datetimerage"
                    @change="changeTime"
                    range-separator="至"
                    start-placeholder="开始日期"
                    end-placeholder="结束日期"
                    value-format="yyyy-MM-dd HH:mm:ss"
                    format="yyyy-MM-dd HH:mm:ss"
                  >
                  </el-date-picker>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="用户类型">
                  <el-select
                    style="width: 100%"
                    v-model="userType"
                    clearable
                    @clear="userType = 0"
                    placeholder="请选择"
                  >
                    <el-option
                      v-for="item in userList"
                      :key="item.value"
                      :value="item.value"
                      :label="item.label"
                    ></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="发送结果">
                  <el-select
                    style="width: 100%"
                    v-model="sendResultType"
                    @clear="sendResultType = 0"
                    clearable
                    placeholder="请选择"
                  >
                    <el-option
                      v-for="item in sendTypeList"
                      :key="item.value"
                      :value="item.value"
                      :label="item.label"
                    ></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="业务渠道单号">
                  <el-input v-model="businessNo" placeholder="请输入" clearable> </el-input>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="el-icon-search" @click="search" round>查询</el-button>
              <el-button size="small" type="" icon="el-icon-refresh-right" @click="resetData" round
                >重置</el-button
              >
            </el-form-item>
          </el-form>
        </div>

        <div class="mg-operation-box">
          <el-button type="primary" @click="gotoDetails" plain>查看消息发送详情</el-button>
        </div>

        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
            <el-table-column label="消息来源">
              <el-table-column prop="recordId" label="发送记录订单号" width="260"></el-table-column>
              <el-table-column prop="moduleName" label="来源业务" width=""></el-table-column>
              <el-table-column prop="eventName" label="业务事件" width="180"></el-table-column>
              <el-table-column prop="businessNo" label="业务渠道单号" width="180"></el-table-column>
              <el-table-column
                prop="businessId"
                label="业务发送订单号"
                width="180"
              ></el-table-column>
            </el-table-column>
            <el-table-column label="事件发送渠道配置">
              <el-table-column prop="updateTime" label="业务事件下单时间" width="180">
                <template slot-scope="scope">
                  {{ parseTime(scope.row.createTime) }}
                </template>
              </el-table-column>
              <el-table-column prop="updateTime" label="业务指定发送时间" width="180">
                <template slot-scope="scope">
                  {{ scope.row.sendTime ? parseTime(scope.row.sendTime) : "--" }}
                </template>
              </el-table-column>
              <el-table-column
                prop="firstChannelName"
                label="首选发送渠道"
                width="180"
              ></el-table-column>
              <el-table-column
                prop="secondChannelName"
                label="补偿发送渠道"
                width="180"
              ></el-table-column>
              <el-table-column
                prop="parallelChannelName"
                label="并行发送渠道"
                width="180"
              ></el-table-column>
            </el-table-column>
            <el-table-column label="接收用户">
              <el-table-column prop="userType" label="用户类型" width=""></el-table-column>
              <el-table-column
                prop="totalNumber"
                label="接收用户数（人）"
                width="150"
              ></el-table-column>
            </el-table-column>
            <el-table-column label="发送情况">
              <el-table-column prop="sendResultType" label="发送结果" width=""></el-table-column>
              <el-table-column prop="successSendResult" label="发送结果统计" width="120">
                <template slot-scope="scope">
                  <div>{{ `${scope.row.successSendResult}/${scope.row.totalNeedSend}` }}</div>
                </template>
              </el-table-column>
              <el-table-column prop="failReason" label="发送失败原因" width="190"></el-table-column>
            </el-table-column>
            <el-table-column label="操作">
              <template slot-scope="scope">
                <el-button
                  type="text"
                  v-if="scope.row.totalNeedSend != 0"
                  size="small"
                  @click="gotoDetails(scope.row)"
                  >查看详情</el-button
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
            layout="total, sizes, prev, pager, next, jumper"
            @pagination="paginationFunc"
          />
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination"; // Secondary package based on el-pagination
import Editor from "@/components/Editor";
import { request_auth } from "@/utils/request";
import { getAll, getChannels, getModuleEventByMall, getSendRecordPage } from "@/api/message";
import { parseTime, getDay } from "@/utils/index";
export default {
  components: { Pagination, Editor },
  data() {
    return {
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
        { value: 3, label: "全部失败" },
        { value: 4, label: "部分成功" },
        { value: 5, label: "全部成功" }
      ],
      value1: [], //时间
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
      options: [], //
      beginCreateTime: "", //开始时间
      endCreateTime: "", //结束时间
      businessId: "", //id
      recordId: "", //记录id
      eventId: "", //事件id
      sendResultType: 0, //发送类型
      userType: 0, //用户类型
      mallId: this.$route.query.mallID,
      businessNo: '',
    };
  },
  created() {
    var productID = this.$route.query.productID;
    if (productID) {
      this.getTableData({ productID: productID });
    } else if (this.$route.query.lotteryID) {
      this.lotteryID = this.$route.query.lotteryID;
      this.getTableData({ lotteryID: this.lotteryID });
    } else {
      this.value1 = [getDay(-2), getDay(1)];
      this.changeTime();
      this.getList();
    }
    this.init();
    //this.getExpressCompany();
  },
  mounted() {
    // this.getActivity()
  },
  methods: {
    search() {
      this.table.pageIndex = 1;
      this.getList();
    },
    gotoDetails(row) {
      this.$router.push({
        // path: "/a/console/msg-cdp/configure/msgsenddetails",
        name:'CdpMsgsendDetails',
        query: {
          recordId: row ? row.recordId : "",
          mallID: this.mallId,
          startTime: this.value1[0],
          endTime: this.value1[1]
        }
      });
    },
    resetData() {
      this.businessId = ""; //id
      this.recordId = ""; //记录id
      this.eventId = ""; //事件id
      this.businessOptionsStatus = [];
      this.sendResultType = 0; //发送类型
      this.userType = 0; //用户类型
      this.value1 = [getDay(-2), getDay(1)];
      this.beginCreateTime = this.value1[0];
      this.endCreateTime = this.value1[1];
    },
    //去详情页
    gotoConfigPage() {},
    changeTime(row) {
      if (!row) {
        this.value1 = [getDay(-2), getDay(1)];
        this.beginCreateTime = this.value1[0];
        this.endCreateTime = this.value1[1];
        return;
      }
      this.beginCreateTime = this.value1[0];
      this.endCreateTime = this.value1[1];
    },
    parseTime,
    request(data) {
      return request_auth({
        ...data,
        methods: "post"
      });
    },
    async init() {
      // //获取所有节点
      // let { d: arr } = await getAll({
      //   mallId: this.mallId
      // });
      // this.handleData(arr);

      let { d: arr2 } = await getModuleEventByMall({
        mallId: this.mallId,
        route: this.$route.query.route || ''
      });
      this.handleData2(arr2);

      //获取发送渠道
      let { d: channelNameList } = await getChannels({});
      this.channelNameList = channelNameList;
    },
    handleData2(arr) {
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
    async getList() {
      this.table.listLoading = true;
      const route = this.$route.query.route || ''
      let list2 = this.businessOptionsStatus.length > 0 ? this.businessOptionsStatus[1] : "",
        {
          d: { list, totalCount: total }
        } = await getSendRecordPage({
          beginCreateTime: this.beginCreateTime,
          endCreateTime: this.endCreateTime,
          businessId: this.businessId,
          mallId: this.mallId,
          eventId: list2,
          pageIndex: this.table.pageIndex,
          pageSize: this.table.pageSize,
          recordId: this.recordId,
          sendResultType: this.sendResultType,
          userType: this.userType,
          route,
          businessNo: this.businessNo,
        });
      console.log(this.businessOptionsStatus);
      this.table.listLoading = false;
      this.tableData = list;
      this.table.total = total;
    },
    handleData(arr) {
      let arr1 = [];
      arr.map(item => {
        let index = arr1.findIndex(childItem => {
          return childItem.value == item.moduleName;
        });
        if (index == -1) {
          arr1.push({
            value: item.moduleName,
            label: item.moduleName
          });
        }
      });

      this.businessOptions = arr1.map(item => {
        item.children = arr.filter(childItem => {
          childItem.value = childItem.nodeId;
          childItem.label = childItem.nodeName;
          return childItem.moduleName == item.value;
        });

        return item;
      });
    },
    onSubmit() {},
    handleAvatarSuccess() {},
    deleteHandle() {
      this.$confirm("此操作将永久删除该文件, 是否继续?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          this.$message({
            type: "success",
            message: "删除成功!"
          });
        })
        .catch(() => {});
    },
    editHandle() {
      this.dialogExpInfoVisible = true;
    },
    async showExpInfo(row) {
      this.formData = row;
      this.dialogExpInfoVisible = true;
    },
    async activityChange(e) {
      this.searchData.LotteryID = e;
    },
    async getActivity() {
      let res = await getSelectListApi({});
      if (res.m == 1) {
        this.activities = res.d;
        if (this.lotteryID) {
          this.searchData.ID = this.lotteryID;
        }
      }
    },
    async getExpressCompany() {
      let res = await getExpressCompanyApi({});
      this.expOptions_2 = res.d;
    },
    async getOperateRecord(id) {
      this.dialogOPVisible = true;
      let res = await getOperateRecordApi({ id: id });
      if (res.d) {
        this.tableOP.pageData = res.d;
      }
      this.tableOP.listLoading = false;
    },

    async expDialog(id) {
      let res = await getByIDApi({ id: id });
      if (res.d) {
        this.ExpData.ExpNo = res.d.ExpNo;
        this.ExpData.ExpCode = res.d.ExpCode;
      }
      this.ExpData.ID = id;

      this.expOptions = this.expOptions_2;
      this.dialogExpVisible = true;
    },
    async btnExp() {
      this.$refs.Form.validate(valid => {
        if (valid) {
          this.updateExpress();
        }
      });
    },
    async updateExpress() {
      let res = await updateExpressApi(this.ExpData);
      if (res.m == 1) {
        this.dialogExpVisible = false;
        this.$message.success("发货成功");
        this.getList();
      } else {
        this.$message.success("发货失败");
      }
    },
    searchFuc() {
      this.table.pageIndex = 1;
      this.table.listLoading = true;
      this.getList();
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.table.listLoading = true;
      this.getList();
    }
  }
};
</script>
<style lang="scss" scoped>
.el-select {
  width: 100%;
}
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
.btn-mt10 {
  margin-bottom: 20px;
}
</style>