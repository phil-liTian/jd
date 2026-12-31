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
                <el-form-item label="创建人" >
                  <el-input
                    v-model="searchData.creater"
                    maxlength="30"
                    placeholder="请输入创建人"
                    clearable
                  />
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="20">
              <el-col :span="8">
                <el-form-item label="创建项目">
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
                <el-form-item label="审批人">
                  <el-input
                    v-model="searchData.auditPerson"
                    maxlength="30"
                    placeholder="请输入审批人"
                    clearable
                  />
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
          v-if="checkPermission('InvitationExport') || checkPermission('InvitationListEdit') || checkPermission('InvitationList') || checkPermission('InvitationListBatchAudit')"
          class="btns-box"
        >
          <el-button
            v-if="checkPermission('InvitationExport') && total"
            icon="el-icon-download"
            plain
            size="small"
            type="primary"
            @click="exportHandle"
          >
            导出
          </el-button>
          <el-button
            v-if="checkPermission('InvitationListEdit')"
            size="small"
            type="primary"
            plain
            @click="cardLevelManage"
          >
            卡级管理
          </el-button>
          <el-button
            v-if="checkPermission('InvitationListBatchAudit')"
            plain
            size="small"
            type="primary"
            @click="batchAudit"
            :disabled="multipleSelection.length == 0"
          >
            批量审批
          </el-button>
          <el-button
            v-if="checkPermission('InvitationList')"
            plain
            size="small"
            type="primary"
            @click="historyRecords"
          >
            邀约审批记录
          </el-button>
        </div>
        <div class="pg-result-box hasloading">
          <LoadingArea v-show="loading" />
          <transition name="fade">
            <el-table v-if="tableData.length" ref="multipleTable"  @selection-change="handleSelectionChange" :data="tableData" stripe>
              <el-table-column type="selection" :selectable="row => [1, 2, 4, 5].includes(row.auditStatus)" width="55" />
              <el-table-column prop="mobile" label="手机号" min-width="140" />
              <el-table-column prop="cardNo" label="会员卡号" min-width="160" />
              <el-table-column prop="cardTypeTitle" label="会员等级" min-width="140"  >
                <template slot-scope="scope">
                  {{ scope.row.cardNo != null ? scope.row.cardTypeTitle : '非会员'}}
                </template>
              </el-table-column>
              <el-table-column prop="businessPoolName" label="会员池" min-width="160" />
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
              <el-table-column label="操作" min-width="180" fixed="right">
                <template slot-scope="scope">
                  <el-button v-if="checkPermission('InvitationList')" type="text" size="small" @click="historyRecords(scope.row)">历史记录</el-button>
                  <el-button v-if="checkPermission('InvitationList')" type="text" size="small" @click="find(scope.row)">查看</el-button>
                  <el-button v-if="checkPermission('InvitationListAudit')" type="text" size="small" v-show="scope.row.auditStatus == 1 || scope.row.auditStatus == 2|| scope.row.auditStatus == 4|| scope.row.auditStatus == 5" @click="audit(scope.row)">审批</el-button>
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

        <!-- 卡级管理弹框 -->
        <el-dialog title="卡级管理" :visible.sync="cardLevelManageDialog.visible" width="600px">
          <el-form ref="manageDialog" :model="cardLevelManageDialog" label-width="140px">
            <el-col style="text-align: left;padding-left: 70px;padding-bottom: 20px;color: red;">
              <!-- <span>会员接受邀约并激活时，将调整至特邀卡级并加入降级白名单。</span><br /> -->
              <span>建议选择无成长路径的会员卡等级作为特邀卡级</span>
            </el-col>
            <el-form-item :label="item.memberPoolName" :key="index" v-for="(item, index) in memberPools">
              <el-select
                v-model="cardLevelManageDialog.cardLevelMemberPools[item.memberPoolId]"
                @change="cardLevelManageHandleChange(item.prop, $event)"
                style="width: 100%"
                clearable
                placeholder="请选择"
              >
                <el-option
                  v-for="option in item.memberCardConfigs"
                  :key="option.id"
                  :label="option.title"
                  :value="option.id"
                />
              </el-select>
            </el-form-item>
          </el-form>
          <div slot="footer" class="dialog-footer">
            <el-button type="primary" @click="cardLevelClick()">确 定</el-button>
            <el-button @click="cardLevelManageDialog.visible = false">关 闭</el-button>
          </div>
        </el-dialog>

        <!-- 批量审核弹框 -->
        <el-dialog title="批量审批" :visible.sync="batchAuditDialog.visible" width="500px">
          <el-form ref="batchAuditDialog" :model="batchAuditDialog" :rules="auditRules" label-position="left"  label-width="80px">
            <el-col style="padding: 0 0 30px 0;">
              <span>本次预计为{{batchAuditDialog.auditNumber}}位特邀执行批量操作。</span>
            </el-col>
            <el-form-item label="审批备注" prop="auditReason"   >
              <el-input
                type="textarea"
                v-model="batchAuditDialog.auditReason"
                autocomplete="off"
                placeholder="请输入审批备注"
                maxlength="1024"
                clearable
              />
            </el-form-item>
          </el-form>
          <div slot="footer" class="dialog-footer">
            <el-button type="primary" @click="batchAuditCore(1)" >通 过</el-button>
            <el-button type="danger" @click="batchAuditCore(2)" >驳 回</el-button>
            <el-button @click="batchAuditDialog.visible = false">关 闭</el-button>
          </div>
        </el-dialog>

        <!-- 审批弹框 -->
        <el-dialog title="审批" :visible.sync="auditDialog.visible" width="600px">
          <el-form ref="auditDialog" :model="auditDialog" :rules="auditRules" label-width="140px">
            <el-row>
              <el-col :span="24" >
                <el-form-item label="创建项目：" >
                  <span>{{ auditDialog.projectName }}</span>
                </el-form-item>
                <el-form-item label="邀约创建时间：" >
                  <span>{{ auditDialog.createTime }}</span>
                </el-form-item>
                <el-form-item label="首次创建时间：" >
                  <span>{{ auditDialog.invitationTime }}</span>
                </el-form-item>
                <el-form-item label="邀约手机号：" >
                  <span>{{ auditDialog.mobile }}</span>
                  <span v-if="auditDialog.userId == 0 && auditDialog.invitationStatus == 1" style="color: red;">(非会员)</span>
                  <span v-if="auditDialog.userId == 0 && auditDialog.invitationStatus == 2" style="color: red;">(邀约时非会员)</span>
                </el-form-item>
                <el-form-item label="会员卡级：" v-show="auditDialog.userId > 0">
                  <span>{{ auditDialog.cardTypeTitle }}</span>
                </el-form-item>
                <el-form-item label="会员卡号：" v-show="auditDialog.userId > 0">
                  <span>{{ auditDialog.cardNo }}</span>
                </el-form-item>
                <el-form-item label="开卡项目：" v-show="auditDialog.userId > 0">
                  <span>{{ auditDialog.kProjectName }}</span>
                </el-form-item>
                <el-form-item label="姓名：">
                  <span>{{ auditDialog.userName }}</span>
                </el-form-item>
                <el-form-item label="性别：" >
                  <span class="val" v-if="auditDialog.gender == 1">男</span>
                  <span class="val" v-if="auditDialog.gender == 2">女</span>
                </el-form-item>
                <el-form-item label="身份证号：">
                  <span>{{ auditDialog.idNum }}</span>
                </el-form-item>
                <el-form-item label="出生日期：">
                  <span>{{ auditDialog.birthday }}</span>
                </el-form-item>
                <el-form-item label="职业：">
                  <span>{{ auditDialog.business }}</span>
                </el-form-item>
                <el-form-item label="邀约责任人：">
                  <span>{{ auditDialog.dutyPerson }}</span>
                </el-form-item>
                <el-form-item label="责任人手机号：">
                  <span>{{ auditDialog.dutyMobile }}</span>
                </el-form-item>
                <el-form-item label="受邀状态：">
                  <span class="val" v-if="auditDialog.invitationStatus == 1">待激活</span>
                  <span class="val" v-if="auditDialog.invitationStatus == 2">激活</span>
                  <span class="val" v-if="auditDialog.invitationStatus == 3">取消</span>
                </el-form-item>
                <el-form-item label="邀约原因：">
                  <span>{{ auditDialog.invitationReason }}</span>
                </el-form-item>
                <el-form-item label="历史审批：" v-if="auditDialog.auditNumber > 0">
                  <div>
                    <span v-show="auditDialog.rejectedAuditNumber == 0">无历史驳回，</span>
                    <span v-show="auditDialog.rejectedAuditNumber > 0" style="color: red;">存在历史驳回，</span>
                    <a @click.prevent="historyRecords(auditDialog)"><span style="color: #1890FF;">查看历史审批记录>></span></a>
                  </div>
                </el-form-item>
                <el-form-item label="历史审批：" v-else>
                    <span v-show="auditDialog.rejectedAuditNumber == 0">首次</span>
                </el-form-item>
                <el-form-item label="审批状态：">
                  <span class="val" v-if="auditDialog.auditStatus == 0">未设置</span>
                  <span class="val" v-if="auditDialog.auditStatus == 1">待审批</span>
                  <span class="val" v-if="auditDialog.auditStatus == 2">审批通过</span>
                  <span class="val" v-if="auditDialog.auditStatus == 3">审批驳回</span>
                  <span class="val" v-if="auditDialog.auditStatus == 4">待复审</span>
                  <span class="val" v-if="auditDialog.auditStatus == 5">复审通过</span>
                  <span class="val" v-if="auditDialog.auditStatus == 6">复审驳回</span>
                </el-form-item>
                <el-form-item label="审批备注：" prop="auditReason">
                  <el-input
                    type="textarea"
                    v-model="auditDialog.auditReason"
                    autocomplete="off"
                    placeholder="请输入审批备注"
                    maxlength="1024"
                    clearable
                  />
                </el-form-item>
              </el-col>
            </el-row>
          </el-form>
          <div slot="footer" class="dialog-footer">
            <el-button type="primary" @click="auditCore(1)" >通 过</el-button>
            <el-button type="danger" @click="auditCore(2)" >驳 回</el-button>
            <el-button @click="auditDialog.visible = false">关 闭</el-button>
          </div>
        </el-dialog>

        <!-- 查看 -->
        <el-dialog title="查看" :visible.sync="addDialog.visible" width="600px">
          <el-form ref="addDialog" :model="addDialog" label-width="140px">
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
                      <el-col v-show="(addDialog.data.auditStatus == 1 || addDialog.data.auditStatus == 4) && addDialog.edit">
                        <span style="color: red;">该会员已是邀约会员，无需重复邀约</span>
                      </el-col>
                      <div class="items"  v-show="addDialog.data.auditStatus == 3 || addDialog.data.auditStatus == 6">
                        <span class="lab">审批完成时间：</span>
                        <span class="val">{{ addDialog.data.auditTime }}</span>
                      </div>
                    </div>
                  </div>
                  
                  <el-col v-show="addDialog.mobile && !addDialog.showMsg" :readonly="!addDialog.edit" class="info">
                    <span style="color: red;">会员不存在</span>
                  </el-col>
                </el-form-item>
                <el-col v-show="(addDialog.mobile && !addDialog.isApplyButtonDisabled) || !addDialog.edit">
                  <el-form-item label="姓名" prop="userName">
                    <span>{{ addDialog.userName }}</span>
                  </el-form-item>
                  <el-form-item label="性别" prop="gender">
                    <span class="val" v-if="addDialog.gender == 1">男</span>
                    <span class="val" v-if="addDialog.gender == 2">女</span>
                  </el-form-item>
                  <el-form-item label="身份证号" prop="idNum">
                    <span>{{ addDialog.idNum }}</span>
                  </el-form-item>
                  <el-form-item label="出生日期" prop="birthday">
                    <span>{{ addDialog.birthday }}</span>
                  </el-form-item>
                  <el-form-item label="职业" prop="business">
                    <span>{{ addDialog.business }}</span>
                  </el-form-item>
                  <el-form-item label="是否发送通知" prop="isNotice">
                    <span class="val" v-if="addDialog.isNotice == 1">是</span>
                    <span class="val" v-if="addDialog.isNotice == 0">否</span>
                  </el-form-item>
                  <el-form-item label="邀约原因" prop="invitationReason">
                    <span>{{ addDialog.invitationReason }}</span>
                  </el-form-item>
                  <el-form-item label="邀约人" prop="creater">
                    <span >{{ addDialog.creater }}</span>
                  </el-form-item>
                  <el-form-item label="邀约责任人" prop="dutyPerson">
                    <span>{{ addDialog.dutyPerson }}</span>
                  </el-form-item>
                  <el-form-item label="责任人手机号" prop="dutyMobile">
                    <span>{{ addDialog.dutyMobile }}</span>
                  </el-form-item>
                </el-col>
                <el-col v-show="(addDialog.data.auditStatus == 3 || addDialog.data.auditStatus == 6) && addDialog.edit" style="text-align: center;">
                  <span style="color: red;">该会员存在复审驳回被取消邀约的记录</span></br>
                  <span style="color: red;">请参考审批备注确认该会员当前是否满足邀约制度再发起申请</span>
                </el-col>
                <el-col v-show="!addDialog.mobile">
                  <el-form-item label="创建人" prop="creater">
                    <span >{{ addDialog.creater }}</span>
                  </el-form-item>
                </el-col>
              </el-col>
            </el-row>
          </el-form>
        </el-dialog>
      </div>
    </div>
  </div>
</template>

<script>
import { mapGetters } from "vuex";
import { getGroupProjects } from "@/api/project/index";
import { getGroupBusinessPool } from "@/api/group";
import { getCardListByGroup } from "@/api/logs";
import stateTag from "@/components/statetag"
import {
  getInvitationList,
  saveOrUpdateInvitationList,
  getMemberInvitation,
  configSetting,
  getSetting,
  invitationAudit,
  invitationHistoryAudit,
  memberInvitationExport
} from "@/api/invitation";
import { bizStatus, statusClass, originSystem, dataSource } from "@/utils/enum";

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
    return {
      cardLevelManageDialog: {
        visible: false,
        cardLevelMemberPools:{},
      },
      batchAuditDialog: {
        visible: false,
        auditReason: "",
        auditNumber: 0,
      },
      addDialog: {
        invitationName: this.userInfo?.NickName,
        isApplyButtonDisabled: true,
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
      auditDialog: {

      },
      searchData: {
        invitationStatus: "",
        creater: "",
        auditStatus: "",
        auditPerson: "",
        projectName: "",
        mobile: ""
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
      memberPools: [],
      bizStatus,
      originSystem,
      dataSource,
      statusClass,
      dataSourceFilter: Object.entries(dataSource),
      originSystemFilter: Object.entries(originSystem),
      contentHeight: window.innerHeight - 150,
      projects: [], // 集团下的项目集合
      auditRules: {
        auditReason: {
          required: true,
          message: "请输入审核原因",
          trigger: "blur"
        },
      },
      addRules: {
        mobile: {
          required: true,
          message: "请输入手机号",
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
        dutyPerson: {
          required: true,
          message: "请输入邀约责任人手机号",
          trigger: "blur"
        },
      },
      multipleSelection: []
      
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
    },
    seniorHandle() {
      this.form = { ...this.form, ...this.searchData };
    },
    searchHandle() {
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
    },
    getList() {
      const searchData = this.searchNumber > 0 ? { ...this.form } : { ...this.searchData };
      let { pageIndex, pageSize, currentPage, prePageIndex, groupId, projectId } = this,
        data = {
          ...searchData,
          groupId,
          projectId,
          pageIndex,
          pageSize,
          currentPage,
          prePageIndex,
        };

      getInvitationList(data).then(res => {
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
      if(/^1[3456789]\d{9}$/.test(value) == false){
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
            this.addDialog.showMsg = false;
            this.addDialog.data = {};
              this.addDialog.userName = "";
              this.addDialog.idNum = "";
              this.addDialog.gender = null;
              this.addDialog.birthday = null;
              this.addDialog.business = "";
              this.addDialog.cardNo = "";
              this.addDialog.cardTypeTitle = "";
          }else{
            this.addDialog.isApplyButtonDisabled = false;
            this.addDialog.showMsg = true;
            this.addDialog.userId = res.data.userId;
            this.addDialog.data = {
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
              gender: res.data.gender,
              idNum: res.data.idNum,
              invitationReason: res.data.invitationReason,
              invitationStatus: res.data.invitationStatus,
              invitationTime: res.data.invitationTime,
            };
            this.addDialog.userName = res.data.userName;
            this.addDialog.idNum = res.data.idNum;
            this.addDialog.mobile = res.data.mobile;
            this.addDialog.gender = res.data.gender;
            this.addDialog.birthday = res.data.birthday;
            this.addDialog.business = res.data.business;
            this.addDialog.cardNo = res.data.cardNo;
            this.addDialog.cardTypeTitle = res.data.cardTypeTitle;

            if(res.data.auditStatus == 1 || res.data.auditStatus == 4) {
              this.addDialog.isApplyButtonDisabled = true;
            }
          }
        }else {
          this.$message.error(res.msg);
        }
      });
    },
    //历史记录
    historyRecords(row){
      if(row?.mobile){
        this.$router.push(`/invitation/records?orgId=${this.groupId}&projectId=${this.projectId}&mobile=${row.mobile}`);
      }else {
        this.$router.push(`/invitation/records?orgId=${this.groupId}&projectId=${this.projectId}`);
      }
    },
    // 查看弹框
    find(row) {
      this.addDialog = {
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
        userName: row.userName,
        creater: row.creater,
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
    // 审批弹框
    audit(row) {
      this.auditDialog = {
        visible: true,
        rejectedAuditNumber : 0,
        auditNumber : 0,
        projectName: row.projectName,
        kProjectName: row.kProjectName,
        createTime: row.createTime,
        invitationTime: row.invitationTime,
        mobile: row.mobile,
        cardNo: row.cardNo,
        cardTypeTitle: row.cardTypeTitle,
        userName: row.userName,
        gender: row.gender,
        idNum: row.idNum,
        birthday: row.birthday,
        business: row.business,
        dutyPerson: row.dutyPerson,
        dutyMobile: row.dutyMobile,
        invitationReason: row.invitationReason,
        invitationStatus: row.invitationStatus,
        auditStatus: row.auditStatus,
        userId: row.userId,
        id: row.id
      };
      const data = {
        projectId : row.projectId,
        mobile : row.mobile
      }
      invitationHistoryAudit(data).then(res => {
        if (res && res.bizCode == 1) {
          this.auditDialog.rejectedAuditNumber = res.data.rejectedAuditNumber
          this.auditDialog.auditNumber = res.data.auditNumber
        }
      });
    },
    batchAudit() {
      const auditArray = [...new Set(this.multipleSelection.map(item => item.auditStatus))]
      if(auditArray.length > 1){
        this.$message.error("仅支持对相同审批状态的记录进行批量审批。");
        return false;
      }
      if(this.multipleSelection.length == 0){
        this.$message.error("未选中需要执行批量审批的数据。");
        return false;
      }
      this.batchAuditDialog= {
        visible: true,
        auditReason: "",
        auditNumber: this.multipleSelection.length
      }
    },
    batchAuditCore(status) {
      this.$refs["batchAuditDialog"].validate(valid => {
        if (!valid) {
          return false;
        }
        const data = {
          status: status,
          ids: this.multipleSelection.map(item => item.id),
          auditReason: this.batchAuditDialog.auditReason
        };
        invitationAudit(data).then(res => {
          if (res && res.bizCode == 1) {
            this.batchAuditDialog.visible = false;
            this.getList();
            this.$message({
              message: "审核成功",
              type: "success"
            });
          } else {
            this.$message.error(res.msg);
            this.batchAuditDialog.visible = false;
          }
        });
      });
    },
    handleSelectionChange(value) {
      this.multipleSelection = value.filter(item => [1,2,4,5].includes(item.auditStatus)).map(item => ({
          id : item.id,
          auditStatus : item.auditStatus
      }));
    },
    // 新增弹框
    cardLevelManage() {
      this.cardLevelManageDialog = {
        visible: true,
        cardLevelMemberPools: {}
      };
      getCardListByGroup({groupId:this.groupId}).then(res => {
        if (res && res.bizCode == 1) {
          const { data } = res || {};
          this.memberPools = data;
        }
      });
      getSetting({groupId:this.groupId}).then(res => {
        if (res && res.bizCode == 1) {
          const { data } = res || {};
          this.cardLevelManageDialog.cardLevelMemberPools = data.cardLevelMemberPools;
        }
      });
    },
    cardLevelClick(){
      const data = { groupId : this.groupId, cardLevelMemberPools: this.cardLevelManageDialog.cardLevelMemberPools}
      configSetting(data).then(res => {
        if (res && res.bizCode == 1) {
            this.cardLevelManageDialog.visible = false;
            this.$message({
              message: "修改成功",
              type: "success"
            });
            this.getList();
          } else {
            this.$message.error(res.msg);
          }
      });
    },
    /**
     * 卡等级下拉框/单选框值变更统一入口
     * @param {string} prop  字段名（如 level、status）
     * @param {any}    value 新值
     */
    cardLevelManageHandleChange(prop, value) {
      // 预留：后续可在此统一做校验、埋点、联动等逻辑
      console.log(`选项 ${prop} 的值变更为: ${value}`);
    },
    auditCore(status) {
      this.$refs["auditDialog"].validate(valid => {
        if (!valid) {
          return false;
        }
        const data = {
          status: status,
          ids: [this.auditDialog.id],
          auditReason: this.auditDialog.auditReason
        };
        invitationAudit(data).then(res => {
          if (res && res.bizCode == 1) {
            this.auditDialog.visible = false;
            this.getList();
            this.$message({
              message: "审核成功",
              type: "success"
            });
          } else {
            this.$message.error(res.msg);
            this.auditDialog.visible = false;
          }
        });
      });
    },
    // 新增弹框
    addCore() {
      this.$refs["addDialog"].validate(valid => {
        if (!valid) {
          return false;
        }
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
          if (res && res.bizCode == 1) {
            this.addDialog.visible = false;
            this.$message({
              message: "添加成功",
              type: "success"
            });
            this.getList();
          } else {
            this.$message.error(res.msg);
          }
        });
      });
    },
    exportHandle()
    {
      this.$showExport
        .show({
          totalNum: this.total
        })
        .then(res => {
          if (res.type) {
            this.gradewhiteExport(res.type);
          }
        });
    },
    async gradewhiteExport(exportCount) {
      const searchData = this.searchNumber > 0 ? { ...this.form } : { ...this.searchData };
      let { pageIndex, pageSize, currentPage, prePageIndex, groupId, projectId } = this,
        submitData = {
          ...searchData,
          groupId,
          projectId,
          pageIndex,
          pageSize,
          currentPage,
          prePageIndex,
        };

     
      
      let res = await memberInvitationExport(submitData),
        { bizCode, data, msg } = res || {};
      if (bizCode == 1) {
        if (data) {
          const that = this,
            { groupId } = this;
          this.$confirm("任务生成成功, 是否前往下载中心?", "提示", {
            confirmButtonText: "确定",
            cancelButtonText: "取消",
            type: "success"
          })
            .then(() => {
              if (this.$store.getters.projectId) {
                let projectId = this.$store.getters.projectId;
                // that.$router.push({
                //   name: "exportList",
                //   query: { groupId, projectId }
                // });
                that.$router.push({
                  name: "exportProjectList",
                  query: { orgId: groupId, projectId, appId: 5 }
                });
              }
              else {
                that.$router.push({
                name: "exportList",
                query: { orgId:groupId }
              });
              }
              
            })
            .catch(() => {});
        } else {
          this.$message({
            message: msg,
            type: "warning",
            onClose: () => {}
          });
        }
      }
    }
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
