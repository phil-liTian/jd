<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="form" label-width="160px" size="large">
            <el-row :gutter="24">
              <el-col :span="10">
                <el-form-item label="订阅节点">
                  <el-cascader
                    :options="businessOptions"
                    :props="props"
                    filterable
                    v-model="businessOptionsStatus"
                    collapse-tags
                    clearable
                  >
                  </el-cascader>
                </el-form-item>
              </el-col>
              <el-col :span="10">
                <el-form-item label="关联业务事件">
                  <el-cascader
                    :options="businessOptions2"
                    :props="props"
                    filterable
                    v-model="businessOptionsStatus2"
                    collapse-tags
                    clearable
                  >
                  </el-cascader>
                </el-form-item>
              </el-col>
              <!-- <el-col :span="8">
                <el-form-item label="触发形式">
                  <el-select
                    style="width: 100%"
                    v-model="triggerType"
                    clearable
                    placeholder="请选择渠道"
                  >
                    <el-option
                      v-for="item in options"
                      :key="item.value"
                      :value="item.value"
                      :label="item.label"
                    ></el-option>
                  </el-select>
                </el-form-item>
              </el-col> -->
            </el-row>
            <el-form-item>
              <el-button size="small" icon="el-icon-search" @click="getList" round>查询</el-button>
              <el-button size="small" type="" @click="resetData" icon="el-icon-refresh-right" round
                >重置</el-button
              >
            </el-form-item>
          </el-form>
        </div>

        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
            <el-table-column prop="moduleName" label="节点所属业务" min-width="200"></el-table-column>
            <el-table-column prop="eventName" label="订阅节点" min-width="250">
              <template slot-scope="scope">
                <div>{{ `${scope.row.nodeName}(${scope.row.triggerType})` }}</div>
              </template>
            </el-table-column>
            <el-table-column prop="eventNames" label="关联业务事件" min-width="580"></el-table-column>
            <el-table-column prop="updateTime" label="修改时间" min-width="180">
              <template slot-scope="scope">
                {{ scope.row.updateTime ? parseTime(scope.row.updateTime) : '--'}}
              </template>
            </el-table-column>
            <el-table-column prop="updatedUser" label="最后修改人" min-width="180"></el-table-column>
            <el-table-column prop="operation" label="操作" width="150" fixed="right">
              <template slot-scope="scope">
                <el-button type="text" size="small" @click="gotoConfigPage(scope.row)"
                  >配置</el-button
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
            layout="total, prev, sizes, pager, next, jumper"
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
import { getAll, getModuleEventByMall, getNodeEventList } from "@/api/message";
import { request_auth } from "@/utils/request";
import { parseTime } from "@/utils/index";
export default {
  components: { Pagination, Editor },
  data() {
    return {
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
      props: { multiple: true },
      businessOptions: [], //业务事件数组
      channelNameList: [], //发送渠道数组
      businessOptionsStatus: [],
      businessOptionsStatus2: [],
      options: [
        {
          label: "全部",
          value: 0
        },
        {
          label: "点击按钮",
          value: 1
        },
        {
          label: "打开页面",
          value: 2
        }
      ], //
      businessOptions2: [],
      triggerType: 0,
      mallId: this.$route.query.mallID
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
      this.getList();
    }
    this.init();
    //this.getExpressCompany();
  },
  mounted() {
    // this.getActivity()
  },
  methods: {
    gotoConfigPage(row) {
      this.$router.push({
        path: `/a/msg2/configure/subscribeevent`,
        query: {
          id: row.nodeId,
          mallID: this.mallId
        }
      });
    },
    resetData() {
      this.businessOptionsStatus = [];
      this.businessOptionsStatus2 = [];
      this.triggerType = 0;
    },
    parseTime,
    request(data) {
      return request_auth({
        ...data,
        methods: "post"
      });
    },
    async init() {
      //获取所有节点
      let { d: arr } = await getAll({
        mallId: this.mallId
      });

      let { d: arr2 } = await getModuleEventByMall({
        mallId: this.mallId,
        route: this.$route.query.route || ''
      });
      this.handleData2(arr2);
      this.handleData(arr);
    },
    async getList() {
      this.table.listLoading = true;
      let list1 = this.businessOptionsStatus2.map(item => {
          return item[1];
        }),
        list2 = this.businessOptionsStatus.map(item => {
          return item[1];
        });
      let {
        d: { list: arr, totalCount: total }
      } = await getNodeEventList({
        nodeIds: list2,
        eventIds: list1,
        mallId: this.mallId,
        triggerType: this.triggerType,
        pageIndex: this.table.pageIndex,
        pageSize: this.table.pageSize
      });
      this.table.listLoading = false;
      this.tableData = arr;
      this.table.total = total;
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

      this.businessOptions2 = arr1.map(item => {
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
      this.$nextTick(() => {
        const $el = document.querySelectorAll(".el-cascader-panel .el-cascader-node[aria-owns]");
        Array.from($el).map(item => item.removeAttribute("aria-owns"));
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
</style>