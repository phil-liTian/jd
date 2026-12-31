<template>
  <div class="app-container" v-loading="loading">
    <div class="mg-box" v-if="!loading">
      <base-head>
        <el-form :inline="true" :model="formSearch" class="demo-form-inline" label-position="right" label-width="100px" >
          <el-form-item label="活动名称">
            <el-input
              v-model="formSearch.activityName"
              placeholder="请输入关键字"
              style="width: 200px;"
            ></el-input>
          </el-form-item>
          <el-form-item label="活动状态">
            <el-select v-model="formSearch.status" style="width: 200px;">
              <el-option label="全部" value=""></el-option>
              <el-option label="已启用" :value="1"></el-option>
              <el-option label="已禁用" :value="0"></el-option>
            </el-select>
          </el-form-item>
          <el-form-item label="适用范围">
            <el-select v-model="formSearch.conciergeId" style="width: 200px;">
              <el-option label="全部" :value="null"></el-option>
              <el-option label="通用" :value="0"></el-option>
              <el-option
                v-for="item in conciergeIdsOptions"
                :label="item.label"
                :value="item.value"
                :key="item.value"
              ></el-option>
            </el-select>
          </el-form-item>
          <el-form-item label="活动分类">
            <el-select v-model="formSearch.classifyId" style="width: 200px;">
              <el-option label="全部" value=""></el-option>
              <el-option
                v-for="(item, index) in activityClassOptions"
                :key="index"
                :label="item.label"
                :value="item.value"
              >
              </el-option>
            </el-select>
          </el-form-item>
          <el-form-item label="申请编号">
            <el-input
              v-model="formSearch.applicationNumber"
              placeholder="请输入关键字"
              style="width: 200px;"
            ></el-input>
          </el-form-item>
          <el-form-item label="有效期">
            <el-date-picker
              style="width: 250px;"
              v-model="effectiveTimes"
              type="daterange"
              range-separator="至"
              start-placeholder="开始日期"
              end-placeholder="结束日期"
              value-format="yyyy-MM-dd"
              format="yyyy-MM-dd"
            >
            </el-date-picker>
          </el-form-item>
          <el-form-item>
            <el-button type="primary" @click="onSearch" round>查询</el-button>
          </el-form-item>
        </el-form>
      </base-head>
      <div class="content">
        <div style="margin-bottom: 20px;">
          <el-button type="primary" plain round @click="handlerActivity(null)">创建活动</el-button>
          <el-button
            v-if="checkPermission('ReceiptGlobalConfigView')"
            type="primary"
            plain
            round
            @click="handleGlobalConfig"
            >店铺全局限制</el-button
          >
        </div>
        <el-table :data="tableData" style="width: 100%">
          <el-table-column prop="id" label="活动ID" width="80"> </el-table-column>
          <el-table-column prop="applicationNumber" label="申请编号" width="80"> </el-table-column>
          <el-table-column prop="activityName" label="活动名称">
            <template slot-scope="scope">
              {{ scope.row.activityName }}
              <el-popover
                v-if="scope.row.desc"
                placement="top-start"
                width="600"
                trigger="hover"
                :content="scope.row.desc"
              >
                <i
                  class="el-icon-question"
                  slot="reference"
                  style="color: #bfbfbf;font-size: 16px;margin-left: 5px;"
                ></i>
              </el-popover>
            </template>
          </el-table-column>
          <el-table-column prop="classifyName" label="活动分类" width="120"> </el-table-column>
          <el-table-column prop="startTime" label="有效期" width="200">
            <template slot-scope="scope">
              {{ scope.row.effectiveStartTime?.split(" ")[0] }} 至
              {{ scope.row.effectiveEndTime?.split(" ")[0] }}
            </template>
          </el-table-column>
          <el-table-column label="适用范围" width="110">
            <template slot-scope="scope">
              <span v-if="scope.row.usageScope === 1">通用</span>
              <span v-if="scope.row.usageScope === 2">部分</span>
            </template>
          </el-table-column>
          <el-table-column prop="receiptCountLimit" label="小票上限" width="120"> </el-table-column>
          <el-table-column prop="deliveryCount" label="投放量" width="120"> </el-table-column>
          <el-table-column prop="remainCount" label="剩余量" width="120">
            <template slot-scope="scope">
              <span style="color:#409eff">
                {{ scope.row.remainCount }}
                <i class="el-icon-edit" @click="showCountModal(scope.row)"></i>
              </span>
            </template>
          </el-table-column>
          <el-table-column prop="updator" label="更新人" width="140"> </el-table-column>
          <el-table-column prop="updateTime" label="更新时间" width="160"> </el-table-column>
          <el-table-column prop="status" label="状态" width="60">
            <template slot-scope="scope">
              <span :style="{ color: scope.row.status === 0 ? 'red' : 'green' }">{{
                scope.row.status === 0 ? "禁用" : "启用"
              }}</span>
            </template>
          </el-table-column>
          <el-table-column label="操作" width="120">
            <template slot-scope="scope">
              <el-button type="text" @click="handlerActivity(scope.row)">编辑</el-button>
              <el-button type="text" @click="handlerStatus(scope.row)">{{
                scope.row.status === 0 ? "启用" : "禁用"
              }}</el-button>
              <el-popconfirm
                confirm-button-text="确定"
                cancel-button-text="取消"
                icon="el-icon-info"
                icon-color="#e6a23e"
                title="确定删除当前小票活动 ？"
                @confirm="handlerStatus(scope.row, 'del')"
              >
                <el-button style="margin-left: 10px;" type="text" slot="reference">删除</el-button>
              </el-popconfirm>
            </template>
          </el-table-column>
        </el-table>
        <el-pagination
          @current-change="handleCurrentChange"
          :current-page.sync="pages.pageIndex"
          :page-size="pages.pageSize"
          layout="total, prev, pager, next, jumper"
          :total="total"
        >
        </el-pagination>
      </div>
    </div>
    <count-modal
      :value.sync="countVisible"
      :currentData="currentData"
      @save="getList"
    ></count-modal>
    <add-activity
      @save="getList"
      :formModel="formModel"
      :title="title"
      :activityClassOptions="activityClassOptions"
      :value.sync="activityVisible"
      @updateList="getList"
    ></add-activity>

    <el-dialog
      title="店铺全局限制"
      :visible.sync="dialogVisible"
      width="600px"
      @close="closeDialog"
    >
      <el-form
        ref="formModelGlobalRef"
        :inline="true"
        :rules="formModelGlobalRules"
        :model="formModelGlobal"
        label-width="0px"
      >
        <div class="dialog_flex_center">
          <span style="margin-right: 10px;">每个店铺</span>
          <el-form-item prop="statisticsType" style="margin-bottom: 0;">
            <el-select
              v-model="formModelGlobal.statisticsType"
              placeholder="请选择"
              style="width: 100px;"
            >
              <el-option
                v-for="(item, index) in statisticsTypeOptions"
                :label="item.label"
                :value="item.value"
                :key="index"
              ></el-option>
            </el-select>
          </el-form-item>
          <span style="margin-right: 10px;">总共可营销</span>
          <el-form-item prop="limitCount" style="margin-bottom: 0;">
            <el-input
              v-model="formModelGlobal.limitCount"
              placeholder="请输入"
              style="width: 100px"
              clearable
            ></el-input>
          </el-form-item>
          <span style="margin-right: 5px;">次</span>
          <el-popover
            placement="bottom"
            title=""
            width="200"
            trigger="hover"
            content="单店铺营销次数限制，0表示不限制"
          >
            <i slot="reference" class="el-icon-question" style="color: #ccc; font-size: 16px;"></i>
          </el-popover>
        </div>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button round @click="closeDialog">取消</el-button>
        <el-button round type="primary" @click="submitForm">保存</el-button>
      </div>
    </el-dialog>
  </div>
</template>
<script>
import baseHead from "../components/baseHead";
import countModal from "../components/countModal";
import addActivity from "../components/addActivity";
import { cloneDeep } from "lodash";
import { mapGetters } from "vuex";
import {
  receiptPage,
  updateStatus,
  getGlobalConfig,
  saveGlobalConfig,
  receiptDetail,
  conciergeList,
  classifyList
} from "@/api/ifsReceipt-api";

const rawForm = {
  id: 0,
  applicationNumber: "", // 申请编号
  activityName: "", //活动名称
  effectiveStartTime: "", //有效开始时间
  effectiveEndTime: "", //有效结束时间
  sendEventConditionGroup: {
    conditions: [],
    operator: "and" // and / or
  }, // 活动条件
  receiptCountLimit: "", //小票数量限制
  marketingAmount: "", // 营销金额
  limitType: 1, //  限制类型: 1：每日 2：每周 3：每月 4：每季度 5: 每年
  limitPerStore: 0, // 单店铺【类型】限制次数
  activityPeriodLimitPerStore: 0, // 单店铺活动期间限制次数
  deliveryCount: "", //投放量
  remainCount: 0, //剩余量 - remainCountChange 剩余量变更数量，正数表示增加，负数表示减少
  usageScope: 1, // 适用范围 1: 所有 2：指定
  conciergeIds: [], // 具体礼宾台（包含礼宾台ID）
  desc: "", //活动描述
  classifyId: "",// 活动分类
  consumptionTimeLimit:1
};
export default {
  components: { baseHead, countModal, addActivity },
  data() {
    return {
      conciergeIdsOptions:[],
      activityClassOptions: [],
      currentData: {},
      formModel: {},
      countVisible: false,
      activityVisible: false,
      loading: false,
      formSearch: {
        activityName: "",
        status: "",
        conciergeId: null,
        classifyId: "",
        applicationNumber: "",
        effectiveEndDate: "",
        effectiveStartDate: ""
      },
      tableData: [],
      pages: {
        pageSize: 10,
        pageIndex: 1
      },
      total: 0,
      title: "",
      formModelGlobal: {
        id: 0,
        statisticsType: "",
        limitCount: ""
      },
      dialogVisible: false,
      statisticsTypeOptions: [
        {
          label: "每日",
          value: 1
        },
        {
          label: "每周",
          value: 2
        },
        {
          label: "每月",
          value: 3
        },
        {
          label: "每季度",
          value: 4
        },
        {
          label: "每年",
          value: 5
        }
      ],
      formModelGlobalRules: {
        limitCount: [
          {
            required: true,
            message: "请输入次数",
            trigger: "blur"
          }
        ]
      }
    };
  },
  computed: {
    ...mapGetters(["mallId"]),
    effectiveTimes: {
      get() {
        if (this.formSearch.effectiveStartDate && this.formSearch.effectiveEndDate) {
          return [this.formSearch.effectiveStartDate, this.formSearch.effectiveEndDate];
        }
        return [];
      },
      set(value) {
        if (value?.length === 2) {
          this.formSearch.effectiveStartDate = value[0];
          this.formSearch.effectiveEndDate = value[1];
        } else {
          this.formSearch.effectiveStartDate = "";
          this.formSearch.effectiveEndDate = "";
        }
      }
    }
  },
  methods: {
    //获取活动分类
    async getActivityClassList() {
      const {
        d: { bizCode, data }
      } = await classifyList({ status: 1 });
      if (bizCode === 1) {
        this.activityClassOptions = data.map(item => ({
          label: item.classifyName,
          value: item.id
        }));
      }
    },
    //更改状态 删除数据
    async handlerStatus(item, type) {
      let status;
      if (type === "del") {
        status = -1;
      } else {
        status = item.status === 0 ? 1 : 0; // 0禁用 1启用 -1 删除
      }
      const params = {
        status,
        id: item.id
      };
      await updateStatus(params);
      this.getList();
    },
    //翻页
    handleCurrentChange(v) {
      this.pages.pageIndex = v;
      this.getList();
    },
    //确认删除
    delConfirm(item) {
      console.log("*", item);
    },
    showCountModal(item) {
      this.countVisible = true;
      this.currentData = item;
    },
    //新增 编辑
    async handlerActivity(e) {
      if (!e) {
        this.formModel = cloneDeep(rawForm);
        this.title = "add";
        this.activityVisible = true;
      } else {
        const res = await receiptDetail({
          Id: e.id,
          MallID: this.mallId
        });
        if (res.m === 1 && res.d) {
          const { bizCode, data } = res.d;
          if (bizCode === 1) {
            const { status, updateTime, updator, ...params } = data;
            // 处理老数据
            if (params.sendEventConditionGroup === null) {
              params.sendEventConditionGroup = {
                conditions: [],
                operator: "and"
              };
            }
            if (params.usageScope === null) {
              params.usageScope = 1;
            }
            if (params.conciergeIds === null) {
              params.conciergeIds = [];
            }
            this.formModel = params;
            this.title = "update";

            this.activityVisible = true;
          }
        }
      }
    },
    //搜索
    onSearch() {
      this.pages.pageIndex = 1;
      this.getList();
    },
    // 获取列表
    async getList() {
      const params = {
        ...this.formSearch,
        ...this.pages,
        effectiveNow: false
      };
      const {
        d: { bizCode, data }
      } = await receiptPage(params);
      if (bizCode === 1) {
        this.tableData = data.data;
        this.total = data.totalCount;
      }
    },
    handleGlobalConfig() {
      this.getGlobalConfigData();
    },
    closeDialog() {
      this.dialogVisible = false;
    },
    async getGlobalConfigData() {
      const res = await getGlobalConfig({
        MallID: this.mallId
      });
      if (res.m === 1 && res.d) {
        const { bizCode, data } = res.d;
        if (bizCode === 1) {
          if (data) {
            this.formModelGlobal = {
              id: data.id,
              statisticsType: data.statisticsType,
              limitCount: data.limitCount
            };
          }
          this.dialogVisible = true;
        }
      }
    },
    async submitForm() {
      try {
        const valid = await this.$refs.formModelGlobalRef?.validate();
        if (valid) {
          const res = await saveGlobalConfig({
            MallID: this.mallId,
            ...this.formModelGlobal
          });
          if (res.m === 1 && res.d) {
            const { bizCode } = res.d;
            if (bizCode === 1) {
              this.dialogVisible = false;
              this.$message.success("保存成功");
            }
          }
        }
      } catch (error) {}
    },
    async getConciergeList() {
      const res = await conciergeList({
        MallID: this.mallId,
        status: 1
      });
      if (res.m === 1 && res.d) {
        const { bizCode, data } = res.d;
        if (bizCode === 1) {
          this.conciergeIdsOptions = data
            ? data.map(item => ({ label: item.conciergeName, value: item.id }))
            : [];
        } else {
          this.conciergeIdsOptions = [];
        }
      }
    }
  },
  mounted() {
    this.getList();
    this.getConciergeList();
    this.getActivityClassList();
  }
};
</script>

<style lang="scss">
.dialog_flex_center {
  display: flex;
  align-items: center;
}
</style>

<style lang="scss" scoped>
.content {
  padding: 20px;
}
.app-container {
  margin-left: 0;
}
</style>
