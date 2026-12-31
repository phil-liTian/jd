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
              <el-col :span="11">
                <el-form-item label="业务事件">
                  <el-cascader
                    :options="businessOptions"
                    :props="props"
                    v-model="businessOptionsStatus"
                    collapse-tags
                    filterable
                    clearable
                  >
                  </el-cascader>
                </el-form-item>
              </el-col>
              <el-col :span="11">
                <el-form-item label="发送渠道">
                  <el-select
                    style="width: 100%"
                    v-model="channelName"
                    multiple
                    collapse-tags
                    clearable
                    placeholder="请选择渠道"
                  >
                    <el-option
                      v-for="item in channelNameList"
                      :key="item.channelId"
                      :value="item.channelId"
                      :label="item.channelName"
                    ></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button size="small" icon="el-icon-search" @click="getList" round>查询</el-button>
              <el-button size="small" type="" icon="el-icon-refresh-right" @click="resetData" round
                >重置</el-button
              >
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-operation-box">
          <el-button plain size="small" type="primary" @click="addHandle">新增</el-button>
        </div>

        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="tableData" ref="multipleTable" stripe>
            <el-table-column prop="moduleName" label="业务" width="120"></el-table-column>
            <el-table-column prop="eventName" label="事件" width="120"></el-table-column>
            <el-table-column
              prop="firstChannelName"
              label="首选发送渠道"
              width="180"
            ></el-table-column>
            <el-table-column
              prop="firstChannelTemp"
              label="首选发送渠道模板"
              width="280"
            ></el-table-column>
            <el-table-column
              prop="compensateChannelName"
              label="补偿发送渠道"
              width="280"
            ></el-table-column>
            <el-table-column
              prop="compensateChannelTemp"
              label="补偿发送渠道模板"
              width="280"
            ></el-table-column>
            <el-table-column
              prop="parallelChannelName"
              label="并行发送渠道"
              width="180"
            ></el-table-column>
            <el-table-column
              prop="parallelChannelTemp"
              label="并行发送渠道模板"
              width="180"
            ></el-table-column>
            <el-table-column prop="updateTime" label="修改时间" width="180">
              <template slot-scope="scope">
                {{ scope.row.updateTime ? parseTime(scope.row.updateTime) : "--" }}
              </template>
            </el-table-column>
            <el-table-column prop="updatedByName" label="最后修改人" width="180"></el-table-column>
            <el-table-column prop="operation" label="操作" width="150" fixed="right">
              <template slot-scope="scope">
                <el-button type="text" size="small" @click="edit(scope.row)">修改</el-button>
                <el-button type="text" size="small" @click="deleteHandle(scope.row)"
                  >删除</el-button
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
import { mapGetters } from "vuex";
import Pagination from "@/components/Pagination"; // Secondary package based on el-pagination
import Editor from "@/components/Editor";
import {
  getModuleEventRecord,
  getChannels,
  getModuleEventByMall,
  deleteEventAllTemp
} from "@/api/message";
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
      channelName: []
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
  computed: {
    ...mapGetters(["mallId"])
  },
  methods: {
    edit(row) {
      this.$router.push({
        name: "CdpConfigureAdd",
        query: {
          mallID: this.mallId,
          moduleId: row.moduleId,
          eventId: row.eventId
        }
      });
    },
    parseTime,
    addHandle() {
      let { mallId: mallID } = this;
      this.$router.push({
        name: "CdpConfigureAdd",
        query: { mallID }
      });
    },
    resetData() {
      this.channelName = [];
      this.businessOptionsStatus = [];
    },
    request(data) {
      return request_auth({
        ...data,
        methods: "post"
      });
    },
    async init() {
      let { d: arr } = await getModuleEventByMall({
        mallId: this.mallId,
        showHide: false,
        route: this.$route.query.route || ""
      });
      this.handleData(arr);

      //获取发送渠道
      let { d: channelNameList } = await getChannels({});
      this.channelNameList = channelNameList;
    },
    async getList() {
      this.table.listLoading = true;
      let list2 = this.businessOptionsStatus.map(item => {
          return item[1];
        }),
        {
          d: { list: arr, totalCount: total }
        } = await getModuleEventRecord({
          channelIds: this.channelName,
          eventIds: list2,
          mallId: this.mallId,
          pageNum: this.table.pageIndex,
          pageSize: this.table.pageSize
        });
      this.table.listLoading = false;
      this.table.total = total;
      this.tableData = arr;
    },
    handleData(arr) {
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
    onSubmit() {},
    handleAvatarSuccess() {},
    deleteHandle(row) {
      this.$confirm("此操作将永久删除该文件, 是否继续?", "提示", {
        confirmButtonText: "确定",
        cancelButtonText: "取消",
        type: "warning"
      })
        .then(() => {
          deleteEventAllTemp({
            eventId: row.eventId,
            mallId: this.mallId
          }).then(res => {
            this.$message({
              type: "success",
              message: "删除成功!"
            });
            this.getList();
          });
        })
        .catch(() => {});
    },
    editHandle() {
      this.dialogExpInfoVisible = true;
    },
    async backStoreDesc(row) {
      this.$alert(row.RemarkBack, "回库说明", { showConfirmButton: false });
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
