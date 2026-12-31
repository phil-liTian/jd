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
            :rules="rules"
            :model="searchData"
          >
            <el-row :gutter="20">
              <el-col :span="8">
                <el-form-item label="手机号">
                  <el-input
                    v-model="searchData.mobile"
                    maxlength="11"
                    placeholder="请输入手机号"
                    clearable
                    :controls="false"
                    :precision="0"
                    style="width: 100%"
                    @input="inputHandle"
                  />
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="受邀状态">
                  <el-select
                    v-model="searchData.invitationStatus"
                    style="width: 100%"
                    clearable
                    filterable
                    placeholder="请选择"
                  >
                    <el-option :value="1" label="待激活" />
                    <el-option :value="2" label="激活" />
                    <el-option :value="3" label="取消" />
                  </el-select>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="审批状态">
                  <el-select
                    v-model="searchData.auditStatus"
                    style="width: 100%"
                    clearable
                    filterable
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
            </el-row>
            <el-row>
              <el-col :span="8">
                <el-form-item>
                  <el-button size="small" icon="el-icon-search" round @click="searchHandle()">
                    搜索
                  </el-button>
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
        </div>
        <div
          v-if="checkPermission('InvitationListAdd')"
          class="btns-box"
        >
          <el-button
            v-if="checkPermission('InvitationListAdd')"
            size="small"
            type="primary"
            plain
            v-show="this.projectId"
            @click="add()"
          >
            新增申请
          </el-button>
        </div>
        <div class="pg-result-box hasloading">
          <LoadingArea v-show="loading" />
          <transition name="fade">
            <el-table v-if="tableData.length" ref="multipleTable" :data="tableData" stripe>
              <el-table-column prop="mobile" label="手机号" min-width="140" />
              <el-table-column prop="cardNo" label="会员卡号" min-width="160" />
              <el-table-column prop="cardTypeTitle" label="会员等级" min-width="140" >
                <template slot-scope="scope">
                  {{ scope.row.cardNo != null ? scope.row.cardTypeTitle : '非会员'}}
                </template>
              </el-table-column>
              <el-table-column prop="invitationReason" label="邀约原因" min-width="160" />
              <el-table-column prop="createTime" label="首次邀约时间" min-width="160" />
              <el-table-column prop="invitationTime" label="邀约创建时间" min-width="160" />
              <el-table-column prop="creater" label="创建人" min-width="140" />
              <el-table-column prop="projectName" label="创建项目" min-width="140" />
              <el-table-column prop="dutyPerson" label="邀约责任人" min-width="140" />
              <el-table-column prop="auditTime" label="审批完成时间" min-width="160" />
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
              <el-table-column prop="auditPerson" label="审批人" min-width="140" />
              <el-table-column label="最后更新时间" prop="updateTime" min-width="160" />
              <el-table-column label="操作" min-width="140" fixed="right">
                <template slot-scope="scope">
                  <el-button v-if="checkPermission('InvitationList')" type="text" size="small" @click="find(scope.row)">查看</el-button>
                  <el-button v-if="checkPermission('InvitationList')" type="text" size="small" @click="historyRecords(scope.row)">历史记录</el-button>
                </template>
              </el-table-column>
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

        
        <!-- 新增申请弹框 -->
        <el-dialog :title="addDialog.title" :visible.sync="addDialog.visible" width="600px">
          <el-form ref="addDialog" :model="addDialog" :rules="addRules" label-width="140px">
            <el-row>
              <el-col :span="24" >
                <el-form-item label="邀约手机号" prop="mobile" >
                  <el-input v-model="addDialog.mobile" placeholder="" :maxLength="11" @input="handleKeywordChange" :readonly="!addDialog.edit"/>
                  <div v-show="addDialog.showMsg" class="info">
                    <div v-show="!addDialog.data.auditStatus">
                      <div class="items">
                        <span class="lab">会员卡级：</span>
                        <span class="val">{{ addDialog.data.cardTypeTitle }}</span>
                      </div>
                      <div class="items">
                        <span class="lab">会员卡号：</span>
                        <span class="val">{{ addDialog.data.cardNo }}</span>
                      </div>
                      <div class="items">
                        <span class="lab">开卡项目：</span>
                        <span class="val">{{ addDialog.data.kProjectName }}</span>
                      </div>
                      <div class="items" v-show="addDialog.data.bizStatus === 2">
                        <span class="lab">会员状态：</span>
                        <span class="val" style="color: red;">冻结</span>
                      </div>
                      <div class="items" v-show="addDialog.data.bizStatus === 2">
                        <span style="color: red;">该会员当前冻结态，不支持发起邀约申请</span>
                      </div>
                    </div>
                    <div v-show="addDialog.data.auditStatus">
                      <div class="items" v-show="addDialog.data.auditStatus == 1 || addDialog.data.auditStatus == 4">
                        <span class="lab">姓名：</span>
                        <span class="val">{{ addDialog.data.userName }}</span>
                      </div>
                      <div class="items">
                        <span class="lab">会员卡级：</span>
                        <span class="val">{{ addDialog.data.cardTypeTitle }}</span>
                      </div>
                      <div class="items">
                        <span class="lab">会员卡号：</span>
                        <span class="val">{{ addDialog.data.cardNo }}</span>
                      </div>
                      <div class="items">
                        <span class="lab">开卡项目：</span>
                        <span class="val">{{ addDialog.data.kProjectName }}</span>
                      </div>
                      <div class="items">
                        <span class="lab">创建项目：</span>
                        <span class="val">{{ addDialog.data.projectName }}</span>
                      </div>
                      <div class="items">
                        <span class="lab">邀约创建时间：</span>
                        <span class="val">{{ addDialog.data.invitationTime }}</span>
                      </div>
                      <div class="items">
                        <span class="lab">受邀状态：</span>
                        <span class="val" v-if="addDialog.data.invitationStatus == 0">未设置</span>
                        <span class="val" v-if="addDialog.data.invitationStatus == 1">待激活</span>
                        <span class="val" v-if="addDialog.data.invitationStatus == 2">激活</span>
                        <span class="val" v-if="addDialog.data.invitationStatus == 3">取消</span>
                      </div>
                      <div class="items">
                        <span class="lab">邀约原因：</span>
                        <span class="val">{{ addDialog.data.invitationReason }}</span>
                      </div>
                      <div class="items">
                        <span class="lab">审批状态：</span>
                        <span class="val" v-if="addDialog.data.auditStatus == 0">未设置</span>
                        <span class="val" v-if="addDialog.data.auditStatus == 1">待审批</span>
                        <span class="val" v-if="addDialog.data.auditStatus == 2">审批通过</span>
                        <span class="val" v-if="addDialog.data.auditStatus == 3">审批驳回</span>
                        <span class="val" v-if="addDialog.data.auditStatus == 4">待复审</span>
                        <span class="val" v-if="addDialog.data.auditStatus == 5">复审通过</span>
                        <span class="val" v-if="addDialog.data.auditStatus == 6">复审驳回</span>
                      </div>
                      <div class="items">
                        <span class="lab">审批备注：</span>
                        <span class="val">{{ addDialog.data.auditRemark }}</span>
                      </div>
                      <div class="items"  v-show="addDialog.data.auditStatus == 3 || addDialog.data.auditStatus == 6">
                        <span class="lab">审批完成时间：</span>
                        <span class="val">{{ addDialog.data.auditTime }}</span>
                      </div>
                      <el-col v-show="!addDialog.rejectedReasonFlag && addDialog.edit">
                        <span style="color: red;">该会员已是邀约会员，无需重复邀约</span>
                      </el-col>
                    </div>
                  </div>
                  <el-col v-show="addDialog.mobile && !addDialog.showMsg && !addDialog.isApplyButtonDisabled" :readonly="!addDialog.edit" class="info">
                    <span style="color: red;">会员不存在</span>
                  </el-col>
                </el-form-item>
                <el-form-item label="创建人" prop="creater" v-show="!addDialog.mobile || addDialog.mobile.length != 11">
                  <span >{{ addDialog.creater }}</span>
                </el-form-item>
                <el-col v-show="(addDialog.mobile && !addDialog.isApplyButtonDisabled) || !addDialog.edit">
                  <el-form-item label="姓名" prop="userName">
                    <el-input v-model="addDialog.userName" :readonly="!addDialog.edit" placeholder="请输入姓名"  />
                  </el-form-item>
                  <el-form-item label="性别" prop="gender">
                    <el-select
                      :disabled="!addDialog.edit"
                      v-model="addDialog.gender"
                      style="width: 100%"
                      clearable
                      filterable
                      placeholder="请选择"
                    >
                      <el-option :value="1" label="男" />
                      <el-option :value="2" label="女" />
                    </el-select>
                  </el-form-item>
                  <el-form-item label="身份证号" prop="idNum">
                    <el-input v-model="addDialog.idNum" :readonly="!addDialog.edit" placeholder="请输入身份证号" />
                  </el-form-item>
                  <el-form-item label="出生日期" prop="birthday">
                    <el-date-picker v-model="addDialog.birthday" :readonly="!addDialog.edit" placeholder="请选择出生日期" />
                  </el-form-item>
                  <el-form-item label="职业" prop="business">
                    <el-input v-model="addDialog.business" :readonly="!addDialog.edit" placeholder="请输入职业" />
                  </el-form-item>
                  <el-form-item label="是否发送通知" prop="isNotice">
                    <el-select
                      :disabled="!addDialog.edit"
                      v-model="addDialog.isNotice"
                      style="width: 100%"
                      clearable
                      filterable
                      placeholder="请选择"
                    >
                      <el-option :value="1" label="是" />
                      <el-option :value="0" label="否" />
                    </el-select>
                  </el-form-item>
                  <el-form-item label="邀约原因" prop="invitationReason">
                    <el-input
                      type="textarea"
                      :readonly="!addDialog.edit"
                      v-model="addDialog.invitationReason"
                      autocomplete="off"
                      placeholder="请输入邀约原因"
                      maxlength="1024"
                      clearable
                    />
                  </el-form-item>
                  <el-form-item label="创建人" prop="creater">
                    <span >{{ addDialog.creater }}</span>
                  </el-form-item>
                  <el-form-item label="邀约责任人" prop="dutyPerson">
                    <el-input v-model="addDialog.dutyPerson" :readonly="!addDialog.edit" placeholder="请输入邀约责任人"  />
                  </el-form-item>
                  <el-form-item label="责任人手机号" prop="dutyMobile">
                    <el-input v-model="addDialog.dutyMobile" :readonly="!addDialog.edit" :maxLength="11" placeholder="请输入邀约责任人手机号"  />
                  </el-form-item>
                </el-col>
                <el-col v-show="addDialog.rejectedReasonFlag" style="text-align: center;">
                  <span style="color: red;">该会员存在复审驳回被取消邀约的记录</span></br>
                  <span style="color: red;">请参考审批备注确认该会员当前是否满足邀约制度再发起申请</span>
                </el-col>
              </el-col>
            </el-row>
          </el-form>
          <div slot="footer" class="dialog-footer" v-show="addDialog.edit">
            <el-button type="primary" @click="addDialog.visible = false" v-if="addDialog.data && addDialog.data.bizStatus && addDialog.data.bizStatus !== 1">知道了</el-button>
            <div v-else>
              <el-button type="primary" @click="addCore()" :disabled="addDialog.isApplyButtonDisabled" >申 请</el-button>
              <el-button @click="addDialog.visible = false" >关 闭</el-button>
            </div>
          </div>
        </el-dialog>
      </div>
    </div>
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import { getGroupProjects } from "@/api/project/index";
import stateTag from "@/components/statetag"
import {
  getInvitationList,
  saveOrUpdateInvitationList,
  getMemberInvitation
} from "@/api/invitation";

import { bizStatus, statusClass, originSystem, dataSource } from "@/utils/enum";
import { GetUserInfo } from "@/api/auth";

const searchDataSource = {
  invitationStatus: "",
  creater: "",
  auditStatus: "",
  auditPerson: "",
  projectId: "",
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
  name: "MemberList",
  components: {
    stateTag
  },
  data() {
    const checkCreateTime = (rule, value, callback) => {
      if (this.searchData.userId || this.searchData.mobile || this.searchData.cardNo) {
        callback();
      } else {
        if (value) {
          callback();
        } else {
          callback(new Error("请输入开卡时间"));
        }
      }
    };
    const checkCreateTimeV2 = (rule, value, callback) => {
      if (this.form.userId || this.form.mobile || this.form.cardNo) {
        callback();
      } else {
        if (value) {
          callback();
        } else {
          callback(new Error("请输入开卡时间"));
        }
      }
    };
    return {
      invitationName: this.userInfo?.NickName,
      addDialog: {
        creater: "",
        isApplyButtonDisabled: true,
        rejectedReasonFlag: false,
        visible: false,
        showMsg: false,
        keyword: "",
        dutyMobile: "",
        dutyPerson: "",
        isNotice: null,
        business: "",
        birthday: null,
        idNum: "",
        gender: null,
        userName: "",
        userId: null,
        edit: false,
        data: {}
      },
      searchData: { ...searchDataSource },
      rules: {
        mobile: [{ required: false, message: "请输入手机号", trigger: "foucus" }],
        createTime: [{ validator: checkCreateTime, trigger: "blur" }]
      },
      rules2: {
        createTime: [{ validator: checkCreateTimeV2, trigger: "blur" }]
      },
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
      memberLevelOpt: [],
      memberLevelOptVal: {},
      projects: [], // 集团下的项目集合
      datePickLimit: true,
      addRules: {
        mobile: {
          required: true,
          message: "请输入邀约手机号",
          trigger: "blur"
        },
        userName: {
          required: true,
          message: "请输入姓名",
          trigger: "blur"
        },
        gender: {
          required: true,
          message: "请选择性别",
          trigger: "change"
        },
        isNotice: {
          required: true,
          message: "请选择是否发送通知",
          trigger: "change"
        },
        invitationReason: {
          required: true,
          message: "请输入邀约原因",
          trigger: "blur"
        },
        dutyPerson: {
          required: true,
          message: "请输入邀约责任人",
          trigger: "blur"
        },
        dutyMobile: {
          required: true,
          message: "请输入邀约责任人手机号",
          trigger: "blur",
          validator: (rule, value, callback) => {
            if (!value || value === '') {
              callback(new Error("邀约责任人手机号不能为空")); // 可以为空
            } else if (!/^1[3-9]\d{9}$/.test(value)) {
              callback(new Error("请输入正确的手机号格式"));
            } else {
              callback();
            }
          }
        },
        idNum: {
          required: false,
          validator: (rule, value, callback) => {
            if (!value || value === '') {
              callback(); // 可以为空
            } else if (!/^[1-9]\d{5}(18|19|20)\d{2}((0[1-9])|(1[0-2]))(([0-2][1-9])|10|20|30|31)\d{3}[0-9Xx]$/.test(value)) {
              callback(new Error("请输入正确的身份证号格式"));
            } else {
              callback();
            }
          },
          trigger: "blur"
        },
      },

    };
  },
  created() {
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

      getInvitationList(data)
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
    handleKeywordChange(value) {
      this.addDialog.mobile = this.addDialog.mobile.replace(/[^\d]/g, '');
      if(/^1[123456789]\d{9}$/.test(value) == false){
        this.addDialog.isApplyButtonDisabled = true;
        this.addDialog.showMsg = false;
        return false;
      };
      const submitData = {
        mobile: this.addDialog.mobile,
        projectId: this.addDialog.projectId
      };
      getMemberInvitation(submitData).then(res => {
        if (res && res.bizCode == 1) {
          if(res.data == null) {
            this.addDialog.isApplyButtonDisabled = false;
            this.addDialog.rejectedReasonFlag = false;
            this.addDialog.showMsg = false;
            this.addDialog.data = {};
            this.addDialog.userName = "";
            this.addDialog.idNum = "";
            this.addDialog.gender = null;
            this.addDialog.birthday = null;
            this.addDialog.business = "";
            this.addDialog.cardNo = "";
            this.addDialog.cardTypeTitle = "";
            this.addDialog.userId = null;
            this.addDialog.userName = null;
            this.addDialog.idNum = null;
            this.addDialog.gender = null;
            this.addDialog.birthday = null;
            this.addDialog.business = null;
            this.addDialog.cardNo = null;
            this.addDialog.cardTypeTitle = null;
          }else{
            this.addDialog.isApplyButtonDisabled = false;
            this.addDialog.showMsg = true;
            this.addDialog.userId = res.data.userId;
            this.addDialog.data =
              {
                memberId: res.data.id,
                userId: res.data.userId,
                cardNo: res.data.cardNo,
                cardTypeTitle: res.data.cardTypeTitle,
                kProjectName: res.data.kProjectName,
                projectName: res.data.projectName,
                userName: res.data.userName,
                mobile: res.data.mobile,
                auditStatus: res.data.auditStatus,
                auditRemark: res.data.auditRemark,
                auditTime: res.data.auditTime,
                birthday: res.data.birthday,
                business: res.data.business,
                gender: res.data.gender == 0 ? null : res.data.gender,
                idNum: res.data.idNum,
                invitationReason: res.data.invitationReason,
                invitationStatus: res.data.invitationStatus,
                invitationTime: res.data.invitationTime,
                rejectedReasonFlag: false,
                bizStatus: res.data.bizStatus,
              };
              this.addDialog.userName = res.data.userName;
              this.addDialog.idNum = res.data.idNum;
              this.addDialog.mobile = res.data.mobile;
              this.addDialog.gender = res.data.gender == 0 ? null : res.data.gender;
              this.addDialog.birthday = res.data.birthday;
              this.addDialog.business = res.data.business;
              this.addDialog.cardNo = res.data.cardNo;
              this.addDialog.cardTypeTitle = res.data.cardTypeTitle;
            if(res.data.invitationStatus && res.data.invitationStatus != 3) {
              this.addDialog.isApplyButtonDisabled = true;
            } else if(res.data.rejectedInvitationCount > 0 && this.addDialog.edit){
              this.addDialog.rejectedReasonFlag = true;
            }else if(res.data.bizStatus && res.data.invitationStatus != 1){
              this.addDialog.isApplyButtonDisabled = true;
            }
          }
        }else if(res && res.bizCode == -1) {
            this.$message.error("当前未配置特邀会员卡级，请联系集团管理员确认。");
        } else {
          this.$message.error(res.msg);
        }
      });
    },
    // 查看弹框
    find(row) {
      this.addDialog = {
        title: "邀约会员信息",
        isApplyButtonDisabled: true,
        projectId: row.projectId,
        visible: true,
        invitationReason: row.invitationReason,
        mobile: row.mobile,
        dutyMobile: row.dutyMobile,
        dutyPerson: row.dutyPerson,
        isNotice: row.isNotice,
        business: row.business,
        birthday: row.birthday,
        idNum: row.idNum,
        gender: row.gender,
        creater: row.creater,
        userName: row.userName,
        userId: row.userId,
        edit: false,
        data: {}
      };
      const submitData = {
        mobile: this.addDialog.mobile,
        projectId: this.addDialog.projectId
      };
      getMemberInvitation(submitData).then(res => {
        if (res && res.bizCode == 1) {
          if(res.data == null) {
            this.addDialog.showMsg = false;
          }else{
            this.addDialog.showMsg = true;
            this.addDialog.data =
              {
                memberId: res.data.id,
                userId: res.data.userId,
                cardNo: res.data.cardNo,
                cardTypeTitle: res.data.cardTypeTitle,
                kProjectName: res.data.kProjectName,
                projectName: res.data.projectName,
                userName: res.data.userName,
                mobile: res.data.mobile,
                auditStatus: res.data.auditStatus,
                auditRemark: res.data.auditRemark,
                auditTime: res.data.auditTime,
                birthday: res.data.birthday,
                business: res.data.business,
                gender: res.data.gender == 0 ? null : res.data.gender,
                idNum: res.data.idNum,
                invitationReason: res.data.invitationReason,
                invitationStatus: res.data.invitationStatus,
                invitationTime: res.data.invitationTime,
              };
            this.addDialog.data.cardTypeTitle = row.cardTypeTitle;
            this.addDialog.data.cardNo = row.cardNo;
          }
        }
      });
    },
    // 新增弹框
    add() {
      this.addDialog = {
        title: "新增申请",
        isApplyButtonDisabled: true,
        projectId: this.projectId,
        creater: this.invitationName,
        visible: true,
        showMsg: false,
        keyword: "",
        dutyMobile: "",
        dutyPerson: "",
        isNotice: null,
        business: "",
        birthday: null,
        idNum: "",
        gender: null,
        userName: "",
        userId: null,
        edit: true,
        data: {}
      };
      GetUserInfo().then(res => {
          if (res && res.m === 1) {
            this.addDialog.dutyMobile = res.d.Mobile;
            this.addDialog.dutyPerson = res.d.NickName;
            this.addDialog.creater = res.d.NickName;
          } else {
            this.$message.error(res.msg);
          }
        });
    },
    // 新增弹框
    addCore() {
      this.$refs["addDialog"].validate(valid => {
        if (!valid) {
          return false;
        }
        this.addDialog.isApplyButtonDisabled = true
        const submitData = {
          invitationReason: this.addDialog.invitationReason,
          dutyMobile: this.addDialog.dutyMobile,
          dutyPerson: this.addDialog.dutyPerson,
          isNotice: this.addDialog.isNotice,
          business: this.addDialog.business,
          birthday: this.addDialog.birthday,
          idNum: this.addDialog.idNum,
          gender: this.addDialog.gender,
          userName: this.addDialog.userName,
          projectId: this.addDialog.projectId,
          groupId: this.addDialog.groupId,
          userId: this.addDialog.userId,
          mobile: this.addDialog.mobile,
          groupId: this.groupId,
          projectId: this.projectId,
        };
        saveOrUpdateInvitationList(submitData).then(res => {
          this.addDialog.isApplyButtonDisabled = false
          if (res && res.bizCode == 1) {
            this.addDialog.visible = false;
            this.$message({
              message: "添加成功",
              type: "success"
            });
            this.searchHandle();
          } else {
            this.$message.error(res.msg);
          }
        });
      });
    },
    //历史记录
    historyRecords(row){
      this.$router.push(`/invitation/projectRecords?orgId=${this.groupId}&projectId=${this.projectId}&mobile=${row.mobile}`);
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
.dialog-footer {
  text-align: center;
}
</style>
