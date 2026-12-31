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
              <el-col :span="24">
                <el-form-item label="订阅节点所属业务">
                  <div>{{ eventObj.moduleName }}</div>
                </el-form-item>
              </el-col>
              <el-col :span="24">
                <el-form-item label="订阅节点">
                  <div>{{ eventObj.nodeName }}</div>
                </el-form-item>
              </el-col>
              <el-col :span="24">
                <el-form-item label="触发订阅方式">
                  <div>{{ eventObj.trigger }}</div>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </div>

        <div class="btn-offset">
          <el-button type="primary" icon="el-icon-plus" @click="showPop">添加关联事件</el-button>
          <div class="offset-f1">建议不要关联超过3个事件</div>
        </div>
        <div class="mg-result-box">
          <el-table
            v-loading="table.listLoading"
            :data="eventObj.events"
            ref="multipleTable1"
            stripe
          >
            <el-table-column prop="moduleName" label="业务" width=""></el-table-column>
            <el-table-column prop="eventName" label="事件" width=""></el-table-column>
            <el-table-column prop="route" label="模板配置版本号" width=""></el-table-column>
            <el-table-column prop="firstChannel" label="首选发送渠道" width=""></el-table-column>
            <el-table-column prop="secondChannel" label="补偿发送渠道" width=""></el-table-column>
            <el-table-column prop="parallelChannel" label="并行发送渠道" width=""></el-table-column>
            <el-table-column prop="eventSourceDesc" label="事件来源" width=""></el-table-column>
            <el-table-column prop="createTime" label="添加时间" width="">
              <template slot-scope="scope">
                {{ scope.row.createTime ? parseTime(scope.row.createTime) : "--" }}
              </template>
            </el-table-column>
            <el-table-column prop="updateUser" label="最后修改人" width="180"></el-table-column>
            <el-table-column prop="operation" label="操作" width="150" fixed="right">
              <template slot-scope="scope">
                <el-button
                  type="text"
                  size="small"
                  @click="edit(scope.row)"
                  v-if="scope.row.moduleLabel != 'InitiativePush' && scope.row.route == '' "
                  >编辑</el-button
                >
                <el-button type="text" size="small" @click="changeEventstatus(scope.row)">{{
                  scope.row.eventSource == 1
                    ? scope.row.eventStatus == 1
                      ? "停用"
                      : "重新启动"
                    : scope.row.eventStatus == 1
                    ? "删除"
                    : "启用"
                }}</el-button>
              </template>
            </el-table-column>
          </el-table>
          <div class="text-font">
            <div>系统将根据用户使用时所在环境，在配置的范围内自动匹配模板供用户授权</div>
            <div>此处关联业务事件后，仍需配置该业务事件对应各消息渠道模板</div>
          </div>
          <div class="btn-list">
            <el-button size="medium" type="primary" @click="saveNodeEvent" :loading="saveLoading"
              >提交</el-button
            >
            <el-button size="medium" type="" @click="goBack">取消</el-button>
          </div>
        </div>
      </div>
    </div>
    <!-- 弹窗 -->
    <el-dialog title="选择关联的业务事件" width="80%" :visible.sync="dialogTableVisible">
      <div class="mg-search-box">
        <el-form ref="form" label-width="170px" size="large">
          <el-row :gutter="24">
            <el-col :span="8">
              <el-form-item label="业务选择">
                <el-select
                  style="width: 100%"
                  v-model="moduleIds"
                  multiple
                  collapse-tags
                  clearable
                  placeholder="请选择渠道"
                >
                  <el-option
                    v-for="(item, index) in selectArr"
                    :key="index"
                    :value="item.moduleId"
                    :label="item.moduleName"
                  ></el-option>
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>
          <el-form-item label-width="170px">
            <el-button size="small" icon="el-icon-search" @click="getPopList" round>查询</el-button>
            <el-button size="small" type="" @click="resetPopData" icon="el-icon-refresh-right" round
              >重置</el-button
            >
          </el-form-item>
        </el-form>
        <div class="pop-list">
          <h4>可选业务事件</h4>
          <div>已选择 {{ popNum }} 个事件</div>
        </div>
        <div>
          <el-table
            v-loading="tablepop.listLoading"
            @selection-change="handleSelectionChange"
            @row-click="rowClick"
            :data="tableDataPop"
            ref="multipleTable2"
            stripe
          >
            <el-table-column type="selection" width="55"></el-table-column>
            <el-table-column prop="moduleName" label="业务" width=""></el-table-column>
            <el-table-column prop="eventName" label="业务事件" width=""></el-table-column>
            <el-table-column prop="route" label="模板配置版本号" width=""></el-table-column>
            <el-table-column prop="firstChannel" label="首选发送渠道" width=""></el-table-column>
            <el-table-column prop="secondChannel" label="补偿发送渠道" width=""></el-table-column>
            <el-table-column prop="parallelChannel" label="并行发送渠道" width=""></el-table-column>
            <el-table-column prop="operation" label="操作" width="150" fixed="right">
              <template slot-scope="scope">
                <el-button
                  type="text"
                  size="small"
                  @click="edit(scope.row, 1)"
                  v-if="scope.row.moduleLabel != 'InitiativePush'"
                  >修改</el-button
                >
              </template>
            </el-table-column>
          </el-table>
          <div class="mg-pagination-box">
            <pagination
              v-show="tablepop.total > 0"
              :total="tablepop.total"
              :page.sync="tablepop.pageIndex"
              :limit.sync="tablepop.pageSize"
              layout="total, prev, sizes, pager, next, jumper"
              @pagination="paginationFunc"
            />
          </div>
        </div>
        <div class="pop-btn"><el-button @click="saveEvent" type="primary">确定</el-button></div>
      </div>
    </el-dialog>
  </div>
</template>

<script>
import Pagination from "@/components/Pagination"; // Secondary package based on el-pagination
import Editor from "@/components/Editor";
import { getModules, saveNodeEvent, getEventsByModuleId, getNodeConfig } from "@/api/message";
import { request_auth } from "@/utils/request";
import { parseTime } from "@/utils/index";
export default {
  components: { Pagination, Editor },
  data() {
    return {
      dialogTableVisible: false,
      moduleIds: [],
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
      tablepop: {
        pageIndex: 1,
        pageSize: 10,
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
      channelName: "",
      props: { multiple: true },
      businessOptions: [], //业务事件数组
      channelNameList: [], //发送渠道数组
      businessOptionsStatus: [],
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
      multipleSelection: [],
      eventObj: {}, //接点对象
      selectArr: [],
      tableDataPop: [],
      popNum: 0,
      popSelectArr: [], //弹窗选择的数组
      saveLoading: false,
      mallId: this.$route.query.mallID,
      allTableData: [],
      deleteList: []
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
  },
  mounted() {
    // this.getActivity()
  },
  methods: {
    //一行被点击
    rowClick(row) {
      this.$refs.multipleTable2.toggleRowSelection(row);
    },
    edit(row, type = 2) {
      window.open(
        `/a/msg2/cdp/configure/add?mallID=${this.mallId}&moduleId=${row.moduleId}&eventId=${row.eventId}`,
        "_blank"
      );
    },
    showPop() {
      this.dialogTableVisible = true;
      this.getPopList();
    },
    //切换选择
    toggleSelection(rows) {
      if (rows) {
        rows.forEach(row => {
          this.$refs.multipleTable.toggleRowSelection(row);
        });
      } else {
        this.$refs.multipleTable.clearSelection();
      }
    },
    goBack() {
      this.$router.go(-1);
    },
    handleSelectionChange(val) {
      this.multipleSelection = val;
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
      let { d } = await getModules({
        mallId: this.mallId
      });
      this.selectArr = d;
    },
    //改变启用和停用的状态
    changeEventstatus(row) {
      // //如果是默认预置
      if (row.eventSource == 1) {
        this.eventObj.events = this.eventObj.events.map(item => {
          if (item.eventId == row.eventId) {
            item.eventStatus == 1 ? (item.eventStatus = 2) : (item.eventStatus = 1);
          }
          return item;
        });
      } else {
        //先取出顺序，然后删除对应的元素 todo
        this.eventObj.events = this.eventObj.events.filter(item => {
          return item.eventId != row.eventId || item.route != row.route;
        });
        row.eventRelatedStatus = 2
        this.deleteList.push(row)
      }

      // this.eventObj.events = this.eventObj.events.map(item => {
      //   if (item.eventId == row.eventId) {
      //     item.eventStatus == 1 ? (item.eventStatus = 2) : (item.eventStatus = 1);
      //   }
      //   return item;
      // });
    },
    //保存节点关联列表
    async saveNodeEvent() {
      this.saveLoading = true;
      let arr = this.eventObj.events.map(item => {
        return {
          eventId: item.eventId,
          eventRelatedStatus: item.eventStatus == 1 ? 1 : 2,
          route:item.route,
          nodeConfigId: item.nodeConfigId ? item.nodeConfigId : 0
        };
      });

      const deleteList = this.deleteList.map(item => ({
        eventId: item.eventId,
        eventRelatedStatus: 2,
        route:item.route,
        nodeConfigId: item.nodeConfigId ? item.nodeConfigId : 0
      }))

      let { d: d } = await saveNodeEvent({
        mallId: this.mallId,
        eventRelates: [...arr, ...deleteList],
        nodeId: this.$route.query.id
      });

      this.saveLoading = false;
      this.getList();
      this.$message.success("保存成功");
      this.$router.replace({
        name: "CdpSubscribeList",
        query: {
          mallID: this.mallId
        }
      });
    },
    async getPopList() {
      this.tablepop.listLoading = true;
      let notEventIds = this.eventObj.events.map(item => {
        return item.eventId;
      });
      let { d } = await getEventsByModuleId({
        moduleIds: this.moduleIds,
        notEventIds,
        mallId: this.mallId,
        pageIndex: this.tablepop.pageIndex,
        pageSize: this.tablepop.pageSize
      });
      this.tablepop.listLoading = false;
      // this.tableData = d.events
      this.tableDataPop = d.list;
      this.tablepop.total = d.totalCount;
    },
    async getList() {
      this.table.listLoading = true;
      let { d } = await getNodeConfig({
        nodeId: this.$route.query.id,
        mallId: this.mallId
      });
      this.table.listLoading = false;
      // this.tableData = d.events
      this.eventObj = d;
      this.allTableData = JSON.parse(JSON.stringify(this.eventObj.events));
    },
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
    resetPopData() {
      this.moduleIds = [];
    },
    //选择变化
    handleSelectionChange(row) {
      this.popSelectArr = row;
      this.popNum = row.length;
    },
    //保存选择的事件
    saveEvent() {
      this.dialogTableVisible = false;
      this.popSelectArr = this.popSelectArr.map(res => {
        res.eventStatus = 1;
        return res;
      });
      this.eventObj.events = [...this.eventObj.events, ...this.popSelectArr];
    },
    searchFuc() {
      this.table.pageIndex = 1;
      this.table.listLoading = true;
      this.getList();
    },
    paginationFunc(e) {
      this.tablepop.pageIndex = e.page;
      this.tablepop.pageSize = e.limit;
      this.tablepop.listLoading = true;
      this.getPopList();
    }
  }
};
</script>
<style lang='scss'>
.el-table__header-wrapper {
  .el-checkbox__inner {
    display: none;
  }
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
.btn-list {
  width: 100%;
  display: flex;
  /* justify-content: center; */
  justify-content: flex-start;
  margin-top: 30px;
}
.btn-offset {
  display: flex;
  align-items: flex-end;
  flex-direction: column;
  padding-right: 20px;
  margin-bottom: 20px;
}
.offset-f1 {
  margin-top: 5px;
  color: #606266;
}
.text-font {
  margin-top: 5px;
  font-size: 12px;
  color: #7f7f7f;
  line-height: 22px;
}
.pop-btn {
  display: flex;
  justify-content: flex-start;
  margin-top: 20px;
  padding-top: 20px;
  border-top: 1px solid #e4e7ed;
}
.pop-list {
  display: flex;
  justify-content: space-between;
  margin-bottom: 20px;
}
</style>