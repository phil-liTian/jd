<template>
  <div class="app-container">
    <div class="pg-box">
      <!-- <div class="pg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>-->
      <page-head :name="this.$route.meta.title" :link="-1" />
      <div class="pg-con-box">
        <div class="pg-edit-box">
          <el-form ref="form" label-width="170px">
            <el-form-item label="会员卡号：" class="mg-b-0">
              {{ memberInfo.cardNo }}
            </el-form-item>
            <el-form-item label="所属会员池：" class="mg-b-0">
              {{ memberInfo.memberPoolName }}({{ memberInfo.memberPoolId }})
            </el-form-item>
            <el-form-item label="会员卡等级：" class="mg-b-0">
              {{ memberInfo.title }}
            </el-form-item>
            <el-form-item v-if="memberInfo.bonus != null" label="剩余可用积分：" class="mg-b-0">{{
              memberInfo.bonus
            }}</el-form-item>
            <el-form-item label="开卡时间：" class="mg-b-0">
              {{ memberInfo.createTime }}
            </el-form-item>
            <el-form-item label="开卡来源项目：">
              {{ memberInfo.projectName }}
            </el-form-item>
            <el-form-item class="mg-b-0">
              <template v-if="checkPermission('MemberEnableDisable')">
                <el-button
                  v-if="memberInfo.bizStatus == 1"
                  type="danger"
                  plain
                  @click="bizMemberHandle(1)"
                  >冻结会员卡</el-button
                >
              </template>
              <template v-if="checkPermission('MemberEnableDisable')">
                <el-button
                  v-if="memberInfo.bizStatus == 2"
                  type="primary"
                  plain
                  @click="bizMemberHandle(2)"
                  >恢复会员卡</el-button
                >
              </template>
              <el-button
                v-if="checkPermission('MemberCardConfigLevelEdit')"
                type="primary"
                plain
                @click="showChangeCardDialog()"
                >调整会员等级</el-button
              >
            </el-form-item>
          </el-form>
        </div>
        <div class="pg-edit-box">
          <el-tabs v-model="activeName">
            <el-tab-pane label="用户信息" name="infoone">
              <el-form ref="form" label-width="170px">
                <!-- <el-form-item label="用户id：" class="mg-b-0">
                  {{ userInfo.id }}
                </el-form-item> -->
                <el-form-item label="手机号：" class="mg-b-0">
                  {{ userInfo.mobile }}
                </el-form-item>
                <el-form-item label="注册来源平台：" class="mg-b-0">
                  {{ dataSource[userInfo.dataSource] }}
                </el-form-item>
                <el-form-item label="注册来源系统：" class="mg-b-0">
                  {{ originSystem[userInfo.originSystem] }}
                </el-form-item>
                <el-form-item label="来源业务id：" class="mg-b-0">
                  {{ userInfo.businessSourceId }}
                </el-form-item>
                <el-form-item label="来源业务source：" class="mg-b-0">
                  {{ userInfo.businessSourceData }}
                </el-form-item>
                <el-form-item label="注册来源项目：">
                  {{ userInfo.projectName }}
                </el-form-item>
                <el-form-item v-if="checkPermission('UserDetail')" class="mg-b-0">
                  <el-button type="primary" round @click="viewUserDetail">查看用户详情页</el-button>
                </el-form-item>
              </el-form>
            </el-tab-pane>
            <el-tab-pane label="等级变更记录" name="infotwo">
              <el-form
                v-if="activeName == 'infotwo'"
                ref="form"
                label-width="140px"
                class="mg-b-20"
              >
                <el-row :gutter="20">
                  <!-- <el-col :span="6">
                    <el-form-item label="请选择项目">
                      <el-select
                        style="width: 100%"
                        v-model="searchData.projectId"
                        clearable
                        filterable
                        placeholder="请选择项目"
                      >
                        <el-option
                          :value="item.id"
                          :label="item.name"
                          v-for="item in groupProjects"
                          :key="item.id"
                        ></el-option>
                      </el-select>
                    </el-form-item>
                  </el-col>
                  <el-col :span="6">
                    <el-form-item label="会员池">
                      <el-select
                        style="width: 100%"
                        v-model="searchData.memberPoolId"
                        clearable
                        placeholder="请选择会员池"
                      >
                        <el-option
                          :value="item.id"
                          :label="item.name"
                          v-for="item in memberPools"
                          :key="item.id"
                        ></el-option>
                      </el-select>
                    </el-form-item>
                  </el-col>-->
                  <el-col :span="16">
                    <el-form-item label="等级变更类型">
                      <el-select
                        v-model="searchData.gradeChangeType"
                        class="wd-200"
                        clearable
                        placeholder="请选择状态"
                      >
                        <el-option :value="1" label="自动升降级" />
                        <el-option :value="2" label="手动调整" />
                      </el-select>
                      <el-button icon="el-icon-search" round class="mg-l-40" @click="searchHandle"
                        >搜索</el-button
                      >
                    </el-form-item>
                  </el-col>
                </el-row>
              </el-form>
              <div class="pg-result-box">
                <el-table ref="multipleTable" v-loading="loading" :data="tableData" stripe>
                  <el-table-column prop="memberPoolName" label="会员池" />
                  <el-table-column prop="cardNo" label="会员卡号" />
                  <el-table-column prop="mobile" label="手机号" />
                  <el-table-column label="等级变更类型">
                    <template slot-scope="scope">
                      {{ gradeChangeType[scope.row.gradeChangeType] }}
                    </template>
                  </el-table-column>
                  <el-table-column label="变更前等级" prop="titleBefore" />
                  <el-table-column label="变更后等级" prop="titleAfter" />
                  <el-table-column label="等级变更时间" prop="createTime" />
                  <el-table-column label="等级变更备注" prop="remark" />
                </el-table>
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
            </el-tab-pane>
            <el-tab-pane label="冻结解冻记录" name="infothree">
              <MemberBizRecord v-if="activeName == 'infothree'" />
              <!-- <div v-if="activeName == 'infothree'">
                <div class="pg-result-box">
                  <el-table
                    v-loading="biz.loading"
                    :data="biz.tableData"
                    ref="multipleTable"
                    stripe
                  >
                    <el-table-column
                      prop="memberPoolName"
                      label="会员池"
                    ></el-table-column>
                    <el-table-column
                      prop="cardNo"
                      label="会员卡号"
                    ></el-table-column>
                    <el-table-column
                      prop="mobile"
                      label="手机号"
                    ></el-table-column>
                    <el-table-column label="操作类型">
                      <template slot-scope="scope">{{
                        busStatus[scope.row.busStatus]
                      }}</template>
                    </el-table-column>
                    <el-table-column
                      label="操作人"
                      prop="creater"
                    ></el-table-column>
                    <el-table-column
                      label="操作时间"
                      prop="createTime"
                    ></el-table-column>
                    <el-table-column
                      label="操作备注"
                      prop="remark"
                    ></el-table-column>
                  </el-table>
                </div>
                <div class="pg-pagination-box" v-if="biz.total">
                  <el-pagination
                    @current-change="bizhandleCurrentChange"
                    :current-page.sync="biz.currentPage"
                    :page-size="biz.pageSize"
                    layout="total, prev, pager, next"
                    :total="biz.total"
                  ></el-pagination>
                </div>
              </div>-->
            </el-tab-pane>
          </el-tabs>
        </div>
      </div>
    </div>
    <el-dialog :title="bizTitle" :visible.sync="isShowBizDialog" width="700px">
      <el-alert :title="bizTip" type="warning" show-icon :closable="false" class="mg-b-10" />
      <el-form ref="form" label-width="130px">
        <el-form-item label="会员卡号：" class="mg-b-0">
          {{ memberInfo.cardNo }}
        </el-form-item>
        <el-form-item label="用户手机号：" class="mg-b-0">
          {{ userInfo.mobile }}
        </el-form-item>
        <el-form-item label="会员等级：">{{ memberInfo.title }}</el-form-item>
        <el-form-item :label="bizLabel" class="mg-b-0">
          <el-input
            v-model="bizForm.remark"
            type="textarea"
            :rows="3"
            placeholder="请输入备注"
            maxlength="150"
            class="wd-400"
            clearable
          />
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button size="medium" @click="isShowBizDialog = false">取 消</el-button>
        <el-button type="primary" size="medium" @click="bizMemberConfirm">确 定</el-button>
      </div>
    </el-dialog>
    <el-dialog title="调整会员等级" :visible.sync="isShowChangeCardDialog" width="700px">
      <el-form ref="changeform" label-width="130px" :model="changeCardForm" :rules="rules">
        <el-form-item label="会员卡号：" class="mg-b-0">
          {{ memberInfo.cardNo }}
        </el-form-item>
        <el-form-item label="用户手机号：" class="mg-b-0">
          {{ userInfo.mobile }}
        </el-form-item>
        <el-form-item label="当前会员等级：">
          {{ memberInfo.title }}
        </el-form-item>
        <el-form-item label="调整为：" prop="memberCardConfigId">
          <el-select
            v-model="changeCardForm.memberCardConfigId"
            class="wd-400"
            clearable
            filterable
            placeholder="请选择"
          >
            <el-option
              v-for="item in memberCards"
              :key="item.id"
              :value="item.id"
              :label="item.title"
            />
          </el-select>
        </el-form-item>
        <el-form-item v-if="!isOpenGradeComment" label="变更备注：" class="mg-b-0">
          <el-input
            v-model="changeCardForm.remark"
            type="textarea"
            :rows="3"
            placeholder="请输入备注"
            class="wd-400"
            maxlength="150"
            clearable
          />
        </el-form-item>
        <el-form-item  v-if="isOpenGradeComment" label="变更备注："  class="mg-b-0">
          <el-select
            class="wd-400"
            v-model="changeCardForm.remark"
            clearable
            filterable
            placeholder="请选择"
          >
            <el-option
              :value="item.comment"
              :label="item.comment"
              v-for="item in gradeCommentConfigTable.commentData"
              :key="item.id"
            ></el-option>
          </el-select>
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button size="medium" @click="isShowChangeCardDialog = false">取 消</el-button>
        <el-button type="primary" size="medium" @click="changeCardConfirm">确 定</el-button>
      </div>
    </el-dialog>
  </div>
</template>
<script>
import { mapGetters } from "vuex";
import {
  getMemberDetail,
  getUserDetail,
  getMemberGradeRecord,
  getMemberBizRecord,
  bizMember,
  getMemberCardConfig,
  changeCardLevel
} from "@/api/user/index";
import { MemberBizRecord, GradeRecord } from "@/components/user/index";
import { getGroupProjects, getGroupPool } from "@/api/project/index";
import { dataSource, originSystem, busStatus, gradeChangeType } from "@/utils/enum";
import { getGradeCommentConfigList,getMemberBasicSet } from "@/api/memberpool";
export default {
  components: {
    MemberBizRecord,
    GradeRecord
  },
  data() {
    return {
      rules: {
        memberCardConfigId: [{ required: true, message: "请选择调整等级", trigger: "foucus" }]
      },
      activeName: "infoone",
      memberInfo: {},
      userInfo: {},
      dataSource,
      originSystem,
      busStatus,
      gradeChangeType,
      groupProjects: [],
      memberPools: [],
      searchData: {
        projectId: "",
        memberPoolId: ""
      },
      pageIndex: 1,
      pageSize: 10,
      currentPage: 1,
      prePageIndex: 1,
      total: 0,
      loading: true,
      tableData: [],
      biz: {
        pageIndex: 1,
        pageSize: 10,
        currentPage: 1,
        prePageIndex: 1,
        total: 0,
        loading: true,
        tableData: []
      },
      // 显示冻结会员窗口
      isShowBizDialog: false,
      bizForm: { remark: "" },
      bizTitle: "冻结会员卡",
      bizTip: "会员卡冻结后，用户会员卡不可使用！",
      bizLabel: "冻结备注:",
      // 显示调整会员等级窗口
      changeCardForm: {
        remark: "",
        memberCardConfigId: ""
      },
      isShowChangeCardDialog: false,
      memberCards: [],
      //升降级自定义备注
      isOpenGradeComment:false,
      gradeCommentConfigTable: {
        pageIndex: 1,
        pageSize: 10,
        currentPage: 1,
        prePageIndex: 1,
        total: 0,
        loading: false,
        commentData: []
      },
      gradeCommentConfigSearchData: {
        pageIndex: 1,
        pageSize: 20
      },
    };
  },
  mounted() {
    this.getMemberDetail();
    this.getUserDetail();
    this.getGroupProjects();
    this.getGroupPool();
    // 等级变更记录
    // this.getMemberGradeRecord();
    // this.getMemberBizRecord();
  },
  computed: {
    ...mapGetters(["memberId", "groupId", "userId", "projectId"])
  },
  methods: {
    // 获取会员详情
    getMemberDetail() {
      const { memberId: id } = this;
      getMemberDetail({ id }).then(res => {
        const { bizCode, data, msg } = res || {};
        if (bizCode != 1) {
          this.$message({
            message: msg,
            type: "warning"
          });
        }
        const {
          cardNo,
          memberPoolName,
          memberPoolId,
          createTime,
          bizStatus,
          title,
          bonus,
          projectName
        } = data || {};
        this.memberInfo = {
          bonus,
          cardNo,
          memberPoolName,
          memberPoolId,
          createTime,
          bizStatus,
          title,
          projectName
        };
        this.searchData.memberPoolId = memberPoolId;
        this.getMemberCardConfig();
        // 等级变更记录;
        this.getMemberGradeRecord();
      });
    },
    // 获取用户详情
    getUserDetail() {
      const { userId: id } = this.$route.query;
      getUserDetail({ id }).then(res => {
        const { data } = res || {};
        const {
          mobile,
          dataSource,
          originSystem,
          businessSourceId,
          businessSourceData,
          projectName
        } = data || {};
        this.userInfo = {
          id,
          mobile,
          dataSource,
          originSystem,
          businessSourceId,
          businessSourceData,
          projectName
        };
      });
    },
    // 获取集团下面的项目列表
    getGroupProjects() {
      const { groupId } = this;
      getGroupProjects({ groupId }).then(res => {
        const { data } = res;
        this.groupProjects = data;
      });
    },
    // 获取集团下面的业务池
    getGroupPool() {
      const { groupId } = this;
      getGroupPool({ groupId }).then(res => {
        let { data } = res;
        data = data.filter(item => {
          return item.businessType == 1 || item.businessType == 3;
        });
        this.memberPools = data;
      });
    },
    searchHandle() {
      this.total = 0;
      this.loading = true;
      this.tableData = [];
      this.prePageIndex = 1;
      this.pageIndex = 1;
      this.getMemberGradeRecord();
    },

    showChangeCardDialog()
    {
      this.isShowChangeCardDialog=true;

      //获取升降级备注配置
      this.getGradeCommentConfig();
    },
    //获取升降级备注配置
    getGradeCommentConfig() {

      getMemberBasicSet({ memberPoolId:  this.searchData.memberPoolId }).then(res => {
        if (res && res.bizCode == 1) {
          this.isOpenGradeComment = res.data.isOpenGradeComment;
        } else {
          this.isOpenGradeComment=false;
          return;
        }
      });
      this.getGradeCommentConfigList();
    },
    // 列表查询
    getGradeCommentConfigList() {
       if (this.gradeCommentConfigTable.loading) {
           return;
       }
      this.gradeCommentConfigTable.loading = true;
      let submitData = {
        memberPoolId:  this.searchData.memberPoolId,
        groupId: this.groupId,
        ...this.gradeCommentConfigSearchData
      };
      getGradeCommentConfigList(submitData).then(res => {
        this.gradeCommentConfigTable.loading = false;
        if (res && res.bizCode == 1) {
          this.gradeCommentConfigTable.commentData = res.data.list || [];
          this.gradeCommentConfigTable.total = res.data.totalCount;
        } else {
          this.isOpenGradeComment=false;
          this.$message.error(res.msg);
        }
      });
    },

    //获取等级变更记录
    getMemberGradeRecord() {
      let { userId, groupId } = this,
        { pageIndex, pageSize, prePageIndex } = this,
        data = {
          ...this.searchData,
          pageIndex,
          pageSize,
          prePageIndex,
          userId,
          groupId
        };
      getMemberGradeRecord(data).then(res => {
        const { bizCode, data, msg } = res,
          { totalCount, list } = data || {};
        if (bizCode == 1) {
          this.tableData = list;
          this.total = totalCount;
        } else {
          this.$message({
            message: msg,
            type: "warning"
          });
        }
        this.loading = false;
      });
    },
    // 获取冻结解冻记录
    getMemberBizRecord() {
      let { memberId } = this,
        { pageIndex, pageSize, prePageIndex } = this.biz,
        data = {
          pageIndex,
          pageSize,
          prePageIndex,
          memberId
        };
      getMemberBizRecord(data).then(res => {
        const { bizCode, data, msg } = res,
          { totalCount, list } = data || {};
        if (bizCode == 1) {
          this.biz.tableData = list;
          this.biz.total = totalCount;
        } else {
          this.$message({
            message: msg,
            type: "warning"
          });
        }
        this.biz.loading = false;
      });
    },
    // 冻结和恢复会员弹框
    bizMemberHandle(bizType) {
      this.isShowBizDialog = true;
      this.bizType = bizType;

      if (bizType == 2) {
        this.bizTitle = "恢复会员卡";
        this.bizTip = "会员卡恢复后，会员卡可继续使用，等级不变。";
        this.bizLabel = "恢复备注:";
      } else {
        this.bizTitle = "冻结会员卡";
        this.bizTip = "会员卡冻结后，用户会员卡不可使用！";
        this.bizLabel = "冻结备注:";
      }
    },
    // 冻结和恢复会员
    bizMemberConfirm() {
      let { bizType } = this,
        { memberId: id, userId } = this,
        url = "/member/disable",
        message = "冻结成功",
        { memberPoolId } = this.memberInfo,
        { remark } = this.bizForm,
        data = { id: Number(id), remark };
      memberPoolId = Number(memberPoolId);

      if (bizType == 2) {
        url = "/member/enable";
        message = "恢复成功";
        data = { id, userId, memberPoolId, remark };
      }
      bizMember(data, url).then(res => {
        const { bizCode, msg } = res;
        if (bizCode == 1) {
          this.$message({
            message,
            duration: 2000,
            type: "success",
            onClose: () => {
              this.isShowBizDialog = false;
              this.bizForm.remark = "";
              this.memberInfo.bizStatus = bizType == 1 ? 2 : 1;
            }
          });
        } else {
          this.$message({
            message: msg,
            type: "warning"
          });
        }
      });
    },
    // 调整会员卡等级
    changeCardConfirm() {
      const { memberId: id } = this,
        data = { ...this.changeCardForm, id };
      this.$refs.changeform.validate(valid => {
        if (!valid) {
          return false;
        }
        changeCardLevel(data).then(res => {
          const { bizCode, msg } = res;
          if (bizCode == 1) {
            this.$message({
              message: "调整成功",
              duration: 2000,
              type: "success",
              onClose: () => {
                const { memberCardConfigId } = this.changeCardForm,
                  { memberCards } = this;
                const arr = memberCards.filter(item => {
                  return item.id == memberCardConfigId;
                });

                this.memberInfo.title = arr[0].title;
                this.isShowChangeCardDialog = false;
                this.changeCardForm = {};
                this.handleCurrentChange(1);
              }
            });
          } else {
            this.$message({
              message: msg,
              type: "warning"
            });
          }
        });
      });
    },
    // 获取会员池下的的会员等级配置
    getMemberCardConfig() {
      const { memberPoolId: businessPoolId } = this.memberInfo;
      getMemberCardConfig({ businessPoolId }).then(res => {
        let { data } = res;
        data = data.filter(item => {
          return item.bizStatus == 1;
        });
        this.memberCards = data;
      });
    },
    // 冻结解冻记录
    bizhandleCurrentChange() {
      this.biz.pageIndex = currentpage;
      this.biz.searchData.prePageIndex = currentpage;
      this.getMemberBizRecord();
    },
    // 等级变更记录
    handleCurrentChange(currentpage) {
      this.pageIndex = currentpage;
      this.searchData.prePageIndex = currentpage;
      this.getMemberGradeRecord();
    },
    // 查看用户详情页
    viewUserDetail() {
      const { userId, groupId, projectId } = this;
      this.$router.push({
        name: "detailUser",
        query: { userId, orgId: groupId, projectId }
      });
    }
  }
};
</script>
<style scoped lang="scss">
.el-tabs {
  ::v-deep.el-tabs__content {
    padding: 10px 0px;
  }
}
</style>
