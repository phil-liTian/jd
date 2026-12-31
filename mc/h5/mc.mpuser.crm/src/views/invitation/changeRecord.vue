<template>
  <div class="app-container">
    <div class="pg-box">
      <div class="pg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="pg-con-box">
        <div v-show="!searchNumber" class="pg-search-box">
          <el-form
            ref="form"
            class="search-form"
            size="large"
            label-width="170px"
          >
            <el-row :gutter="20">
              <el-col :span="8">
                <el-form-item label="手机号">
                  <el-input
                    v-model="searchData.mobile"
                    maxlength="11"
                    placeholder="请输入手机号"
                    clearable
                    style="width: 100%"
                  />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="受邀状态">
                  <el-select
                    v-model="searchData.invitationStatus"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                  >
                    <el-option :value="1" label="待激活" />
                    <el-option :value="2" label="激活" />
                    <el-option :value="3" label="取消" />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="操作类型">
                  <el-select
                    v-model="searchData.actionStatus"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                  >
                    <el-option :value="1" label="创建邀约" />
                    <el-option :value="2" label="审批通过" />
                    <el-option :value="3" label="审批驳回" />
                    <el-option :value="4" label="系统创建复审" />
                    <el-option :value="5" label="复审通过" />
                    <el-option :value="6" label="复审驳回" />
                    <el-option :value="7" label="受邀激活" />
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="20">
              <el-col :span="8">
                <el-form-item label="创建项目" >
                  <el-input
                    v-model="searchData.projectName"
                    maxlength="30"
                    placeholder="请输入创建项目"
                    clearable
                  />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="审批状态">
                  <el-select
                    v-model="searchData.auditStatus"
                    style="width: 100%"
                    clearable
                    placeholder="请选择"
                  >
                    <el-option :value="1" label="待审批" />
                    <el-option :value="2" label="审批通过" />
                    <el-option :value="3" label="审批驳回" />
                    <el-option :value="4" label="待复审" />
                    <el-option :value="5" label="复审通过" />
                    <el-option :value="6" label="复审驳回" />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="操作人">
                  <el-input
                    v-model="searchData.updater"
                    maxlength="30"
                    placeholder="请输入操作人"
                    clearable
                  />
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item>
                  <el-button size="small" icon="el-icon-search" round @click="getList()">
                    搜索
                  </el-button>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </div>
        <div class="pg-result-box hasloading">
          <LoadingArea v-show="loading" />
          <transition name="fade">
            <el-table v-if="tableData.length" ref="multipleTable" :data="tableData" stripe>
              <el-table-column prop="mobile" label="手机号" min-width="140" />
              <el-table-column prop="cardNo" label="会员卡号" min-width="160" />
              <el-table-column prop="cardTypeTitle" label="会员等级" :formatter="(row) => row.cardTypeTitle ? row.cardTypeTitle : '非会员'" min-width="140" />
              <el-table-column prop="projectName" label="创建项目" min-width="160" />
              <el-table-column prop="invitationReason" label="邀约原因" min-width="160" />
              <el-table-column prop="createTime" label="记录创建时间" min-width="160" />
              <el-table-column prop="invitationStatus" label="受邀状态" min-width="140">
                <template slot-scope="{ row }">
                  <state-tag v-if="row.invitationStatus == 0" >未设置</state-tag>
                  <state-tag v-if="row.invitationStatus == 1" >待激活</state-tag>
                  <state-tag v-if="row.invitationStatus == 2" >激活</state-tag>
                  <state-tag v-if="row.invitationStatus == 3" >取消</state-tag>
                </template>
              </el-table-column>
              <el-table-column prop="auditStatus" label="审批状态" min-width="140">
                <template slot-scope="{ row }">
                  <state-tag v-if="row.auditStatus == 0" >未设置</state-tag>
                  <state-tag v-if="row.auditStatus == 1" >待审批</state-tag>
                  <state-tag v-if="row.auditStatus == 2" >审批通过</state-tag>
                  <state-tag v-if="row.auditStatus == 3" >审批驳回</state-tag>
                  <state-tag v-if="row.auditStatus == 4" >待复审</state-tag>
                  <state-tag v-if="row.auditStatus == 5" >复审通过</state-tag>
                  <state-tag v-if="row.auditStatus == 6" >复审驳回</state-tag>
                </template>
              </el-table-column>
              <el-table-column prop="auditRemark" label="审批备注" min-width="140" />
              <el-table-column prop="actionStatus" label="操作类型" min-width="140" >
                <template slot-scope="{ row }">
                  <state-tag v-if="row.actionStatus == 1" >创建邀约</state-tag>
                  <state-tag v-if="row.actionStatus == 2" >审批通过</state-tag>
                  <state-tag v-if="row.actionStatus == 3" >审批驳回</state-tag>
                  <state-tag v-if="row.actionStatus == 4" >系统创建复审</state-tag>
                  <state-tag v-if="row.actionStatus == 5" >复审通过</state-tag>
                  <state-tag v-if="row.actionStatus == 6" >复审驳回</state-tag>
                  <state-tag v-if="row.actionStatus == 7" >受邀激活</state-tag>
                </template>
              </el-table-column>
              <el-table-column prop="updater" label="操作人" min-width="140" />
            </el-table>
          </transition>
          <EmptyArea v-show="!loading && !tableData.length" />
        </div>

        <div v-if="total" class="pg-pagination-box">
          <el-pagination
            :current-page.sync="currentPage"
            :page-size="pageSize"
            layout="total, prev, pager, next"
            :total="total"
            @current-change="handleCurrentChange"
          />
        </div>

        
      </div>
    </div>
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import { getGroupProjects } from "@/api/project/index";
import stateTag from "@/components/statetag"
import {
  recordsPage
} from "@/api/invitation";

import { bizStatus, statusClass, originSystem, dataSource } from "@/utils/enum";

const searchDataSource = {
  invitationStatus: "",
  actionStatus: "",
  auditStatus: "",
  updater: "",
  projectName: "",
  mobile: ""
};
const formSource = {
  memberCardConfigId: "",
  bonusStart: undefined,
  bonusEnd: undefined,
  createTimeStart: "",
  createTimeEnd: "",
  sourceProjectId: "",
  originSystem: "",
  dataSource: "",
  updateTimeStart: "",
  updateTimeEnd: "",
  userId: "",
  cardNo: ""
};
// 项目层的会员列表
export default {
  name: "InvitationRecords",
  components: {
    stateTag
  },
  data() {
    return {
      searchData: { ...searchDataSource },
      form: { ...formSource },
      searchNumber: 0,
      prePageIndex: 1,
      pageIndex: 1,
      pageSize: 10,
      currentPage: 1,
      total: 0,
      loading: true,
      tableData: [],
      userActiveProjects: [],
      groupProjects: [],
      bizStatus,
      originSystem,
      dataSource,
      statusClass,
      dataSourceFilter: Object.entries(dataSource),
      originSystemFilter: Object.entries(originSystem),
      contentHeight: window.innerHeight - 150,
      projects: [], // 集团下的项目集合

    };
  },
  created() {
    // 从URL参数获取mobile并赋值给searchData.mobile
    if (this.$route.query.mobile) {
      this.searchData.mobile = this.$route.query.mobile;
    }
  },
  activated() {
    this.getGroupProjects();
    this.getList();
  },
  mounted() {
    this.getGroupProjects();
    this.getList();
  },
  computed: {
    ...mapGetters(["groupId", "projectId", "userInfo"])
  },
  methods: {
    inputHandle(val) {
      if (val && val != "") {
        this.datePickLimit = false;
        this.searchData.createTime = null;
        this.form.createTime = null;
      } else {
        this.datePickLimit = true;
      }
    },
    seniorHandle() {
      this.form = { ...this.form, ...this.searchData };
    },
    searchHandle() {
      this.$refs.form.validate(valid => {
        if (!valid) {
          return false;
        }
        this.total = 0;
        this.loading = true;
        this.tableData = [];
        this.prePageIndex = 1;
        this.pageIndex = 1;
        this.currentPage = 1;

        let { pageIndex, pageSize, currentPage, prePageIndex, groupId, projectId } = this,
          data = {
            ...this.searchData,
            groupId,
            projectId,
            pageIndex,
            pageSize,
            currentPage,
            prePageIndex
          };
        this.form = { ...formSource };
        this.getList(data);
      });
    },
    getList(data) {
      const searchData = this.searchNumber > 0 ? { ...this.form } : { ...this.searchData };
      let { pageIndex, pageSize, currentPage, prePageIndex, groupId, projectId } = this,
        submitdata = {
          ...searchData,
          groupId,
          projectId,
          pageIndex,
          pageSize,
          currentPage,
          prePageIndex,
        };
      data = data || submitdata;

      recordsPage(data)
        .then(res => {
          this.loading = false;
          if (res && res.bizCode == 1) {
            this.tableData = res.data.list;
            this.total = res.data.totalCount;
          }
        })
        .catch(err => {
          this.loading = false;
        });
    },
    getGroupProjects() {
      const groupId = this.groupId;
      getGroupProjects({ groupId }).then(res => {
        const { data } = res || {};
        this.groupProjects = data;
      });
    },
    handleClose() {
    },
    handleCurrentChange(currentpage) {
      this.pageIndex = currentpage;
      this.prePageIndex = currentpage;
      this.loading = true;

      this.getList();
    },
  }
};
</script>

<style lang="scss" scoped>
.demo-drawer__content {
  height: 800px;
  overflow-y: scroll;
  width: 100%;
  // overflow: hidden;
  padding-right: 10px;
}
.demo-drawer__footer {
  text-align: right;
}
.pg-search-num {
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
::v-deep.el-input-number .el-input__inner {
  text-align: left;
}
.wd-180 {
  width: 180px;
}
.flex-box {
  display: flex;
  justify-content: space-between;
}
.btns {
  padding: 20px;
}
.drawer-form {
  ::v-deep .el-form-item__content {
    width: 300px;
  }
}
</style>
