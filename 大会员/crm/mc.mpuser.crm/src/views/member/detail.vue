<template>
  <div class="app-container">
    <el-row>
      <el-col :span="5">
        <div class="pg-con-box mg-l-auto">
          <div class="pg-in-box">
            <div class="user-top mg-b-10">
              <div class="top-left">
                <el-avatar
                  :size="60"
                  class="user-avatar"
                  src="data:image/png;base64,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"
                />
                <span class="user-name mg-l-10">
                  {{ userProfile.nickName }}
                </span>
              </div>
              <div class="top-right">
                <span
                  :class="{
                    'user-success': memberInfo.bizStatus == 1,
                    'user-fail': memberInfo.bizStatus == 2
                  }"
                  >{{ bizStatus[memberInfo.bizStatus] }}</span
                >
              </div>
            </div>
            <el-form ref="form" label-width="130px" class="user-form">
              <el-row class="mg-b-10">
                <el-col :span="12" class="el-coltitle">手机号：</el-col>
                <el-col :span="12" class="el-coltext">
                  {{ memberInfo.mobile }}
                </el-col>
              </el-row>
              <el-row class="mg-b-10">
                <el-col :span="12" class="el-coltitle">卡号：</el-col>
                <el-col :span="12" class="el-coltext">
                  {{ memberInfo.cardNo }}
                </el-col>
              </el-row>
              <el-row class="mg-b-10">
                <el-col :span="12" class="el-coltitle">卡等级：</el-col>
                <el-col :span="12" class="el-coltext">
                  {{ memberInfo.title }}
                </el-col>
              </el-row>
              <el-row v-if="memberInfo.bonus != null" class="mg-b-10">
                <el-col :span="12" class="el-coltitle">积分值：</el-col>
                <el-col :span="12" class="el-coltext">
                  {{ memberInfo.bonus }}
                </el-col>
              </el-row>
              <el-row class="mg-b-10">
                <el-col :span="12" class="el-coltitle">开卡时间：</el-col>
                <el-col :span="12" class="el-coltext">
                  {{ memberInfo.createTime }}
                </el-col>
              </el-row>
              <el-row class="mg-b-10">
                <el-col :span="12" class="el-coltitle">开卡来源项目：</el-col>
                <el-col :span="12" class="el-coltext">
                  {{ memberInfo.projectName }}
                </el-col>
              </el-row>
            </el-form>
          </div>
        </div>
        <div v-if="userActiveProjects.length" class="pg-con-box mg-r-auto mg-l-auto">
          <div class="pg-in-box">
            <div class="pg-title-box mg-b-10">
              <span class="title-txt">激活项目</span>
            </div>
            <div
              ref="userActive"
              :class="{
                'form-auto': isViewOne,
                'form-activecon': !isViewOne
              }"
            >
              <span
                v-for="(item, index) in userActiveProjects"
                :key="item.projectId"
                class="active-item mg-b-3"
              >
                {{ item.projectName }}{{ index !== userActiveProjects.length - 1 ? "、" : "" }}
              </span>
            </div>
            <a v-if="isShowOne" class="view-all mg-t-10">
              <span @click="viewHandle('One')">
                <span class="view-alltxt">{{ isTextOne }}</span>
                <i :class="isViewOne ? 'el-icon-arrow-up' : 'el-icon-arrow-down'" />
              </span>
            </a>
          </div>
        </div>
        <div class="pg-con-box mg-l-auto">
          <div class="pg-in-box">
            <div class="pg-title-box mg-b-10">
              <span class="title-txt">用户资料</span>
              <el-link v-if="checkPermission('MemberEdit')" type="primary" @click="editUserAction">
                编辑
              </el-link>
            </div>
            <el-form ref="form" label-width="130px" class="user-profile">
              <div ref="userProfile" :class="{ 'form-auto': isView, 'form-con': !isView }">
                <el-row class="mg-b-10">
                  <el-col :span="12" class="el-coltitle">姓名：</el-col>
                  <el-col :span="12" class="el-coltext">
                    {{ userProfile.userName }}
                  </el-col>
                </el-row>
                <el-row class="mg-b-10">
                  <el-col :span="12" class="el-coltitle">性别：</el-col>
                  <el-col :span="12" class="el-coltext">
                    {{ gender[userProfile.gender] }}
                  </el-col>
                </el-row>
                <el-row class="mg-b-10">
                  <el-col :span="12" class="el-coltitle">年龄：</el-col>
                  <el-col :span="12" class="el-coltext">
                    {{ userProfile.age }}
                  </el-col>
                </el-row>
                <el-row class="mg-b-10">
                  <el-col :span="12" class="el-coltitle">出生日期：</el-col>
                  <el-col :span="12" class="el-coltext">
                    {{ userProfile.birthday }}
                  </el-col>
                </el-row>

                <el-row class="mg-b-10">
                  <el-col :span="12" class="el-coltitle">邮箱：</el-col>
                  <el-col :span="12" class="el-coltext">
                    {{ userProfile.email }}
                  </el-col>
                </el-row>
                <el-row class="mg-b-10">
                  <el-col :span="12" class="el-coltitle">证件类型：</el-col>
                  <el-col :span="12" class="el-coltext">
                    {{ credentialsType[userProfile.credentialsType] }}
                  </el-col>
                </el-row>
                <el-row class="mg-b-10">
                  <el-col :span="12" class="el-coltitle">证件号码：</el-col>
                  <el-col :span="12" class="el-coltext">
                    {{ userProfile.credentials }}
                  </el-col>
                </el-row>
                  <el-row class="mg-b-10">
                  <el-col :span="12" class="el-coltitle">身份证号：</el-col>
                  <el-col :span="12" class="el-coltext">
                    {{ userProfile.idNum }}
                  </el-col>
                </el-row>
                <!-- <el-row class="mg-b-10">
                  <el-col :span="12" class="el-coltitle">身份证号后六位：</el-col>
                  <el-col :span="12" class="el-coltext">
                    {{ userProfile.remark1 }}
                  </el-col>
                </el-row> -->
                <el-row class="mg-b-10">
                  <el-col :span="12" class="el-coltitle">学历：</el-col>
                  <el-col :span="12" class="el-coltext">
                    {{ education[userProfile.education] }}
                  </el-col>
                </el-row>
                <el-row class="mg-b-10">
                  <el-col :span="12" class="el-coltitle">婚姻状况：</el-col>
                  <el-col :span="12" class="el-coltext">
                    {{ marital[userProfile.marital] }}
                  </el-col>
                </el-row>

                <el-row class="mg-b-10">
                  <el-col :span="12" class="el-coltitle">是否有子女：</el-col>
                  <el-col :span="12" class="el-coltext">
                    {{ hasChildren[userProfile.hasChildren] }}
                  </el-col>
                </el-row>
                <el-row class="mg-b-10">
                  <el-col :span="12" class="el-coltitle">子女个数：</el-col>
                  <el-col :span="12" class="el-coltext">
                    {{ userProfile.childrenCount }}
                  </el-col>
                </el-row>
                <el-row class="mg-b-10">
                  <el-col :span="12" class="el-coltitle">省市区：</el-col>
                  <el-col :span="12" class="el-coltext">
                    {{ userProfile.province }}{{ userProfile.city }}{{ userProfile.districts }}
                  </el-col>
                </el-row>
                <el-row class="mg-b-10">
                  <el-col :span="12" class="el-coltitle">详细地址：</el-col>
                  <el-col :span="12" class="el-coltext">
                    {{ userProfile.address }}
                  </el-col>
                </el-row>
                <el-row class="mg-b-10">
                  <el-col :span="12" class="el-coltitle">职业：</el-col>
                  <el-col :span="12" class="el-coltext">
                    {{ userProfile.business }}
                  </el-col>
                </el-row>

                <el-row class="mg-b-10">
                  <el-col :span="12" class="el-coltitle">收入：</el-col>
                  <el-col :span="12" class="el-coltext">
                    {{ incomeType[userProfile.income] }}
                  </el-col>
                </el-row>

                <el-row class="mg-b-10">
                  <el-col :span="12" class="el-coltitle">交通工具：</el-col>
                  <el-col :span="12" class="el-coltext">
                    {{ conveyanceType[userProfile.conveyance] }}
                  </el-col>
                </el-row>

                <el-row class="mg-b-10">
                  <el-col :span="12" class="el-coltitle">微信号：</el-col>
                  <el-col :span="12" class="el-coltext">
                    {{ userProfile.wechat }}
                  </el-col>
                </el-row>

                <el-row class="mg-b-10">
                  <el-col :span="12" class="el-coltitle">推荐人：</el-col>
                  <el-col :span="12" class="el-coltext">
                    {{ userProfile.reference }}
                  </el-col>
                </el-row>

                <el-row class="mg-b-10">
                  <el-col :span="12" class="el-coltitle">邀请码：</el-col>
                  <el-col :span="12" class="el-coltext">
                    {{ userProfile.inviteCode }}
                  </el-col>
                </el-row>

                <el-row class="mg-b-10">
                  <el-col :span="12" class="el-coltitle">业余爱好：</el-col>
                  <el-col :span="12" class="el-coltext">
                    {{ resultHandle(userProfile.hobbyList, hobbyList) }}
                  </el-col>
                </el-row>

                <el-row class="mg-b-10">
                  <el-col :span="12" class="el-coltitle">第三方卡号：</el-col>
                  <el-col :span="12" class="el-coltext">
                    {{ userProfile.thirdCardNo }}
                  </el-col>
                </el-row>

                <el-row class="mg-b-10">
                  <el-col :span="12" class="el-coltitle">是否接受邮递：</el-col>
                  <el-col :span="12" class="el-coltext">
                    {{ isPostalType[userProfile.isPostal] }}
                  </el-col>
                </el-row>

                <el-row class="mg-b-10">
                  <el-col :span="12" class="el-coltitle">关注消息：</el-col>
                  <el-col :span="12" class="el-coltext">
                    {{ resultHandle(userProfile.focusInfoList, focusInfoList) }}
                  </el-col>
                </el-row>

                <el-row class="mg-b-10">
                  <el-col :span="12" class="el-coltitle">接受信息方式：</el-col>
                  <el-col :span="12" class="el-coltext">
                    {{ resultHandle(userProfile.acceptInfoTypeList, acceptInfoTypeList) }}
                  </el-col>
                </el-row>

                <el-row class="mg-b-10">
                  <el-col :span="12" class="el-coltitle">购物喜好：</el-col>
                  <el-col :span="12" class="el-coltext">
                    {{ resultHandle(userProfile.shoppingInterestList, shoppingInterestList) }}
                  </el-col>
                </el-row>
                <el-row class="mg-b-10">
                  <el-col :span="12" class="el-coltitle">活动喜好：</el-col>
                  <el-col :span="12" class="el-coltext">
                    {{ resultHandle(userProfile.activeInterestList, activeInterestList) }}
                  </el-col>
                </el-row>
                <el-row class="mg-b-10">
                  <el-col :span="12" class="el-coltitle">车牌号：</el-col>
                  <el-col :span="12" class="el-coltext">
                    {{ userProfile.carNo }}
                  </el-col>
                </el-row>

                <el-row class="mg-b-10">
                  <el-col :span="12" class="el-coltitle">子女生日1：</el-col>
                  <el-col :span="12" class="el-coltext">
                    {{ userProfile.childBirthday1 }}
                  </el-col>
                </el-row>
                <el-row class="mg-b-10">
                  <el-col :span="12" class="el-coltitle">子女生日2：</el-col>
                  <el-col :span="12" class="el-coltext">
                    {{ userProfile.childBirthday2 }}
                  </el-col>
                </el-row>
                <el-row class="mg-b-10">
                  <el-col :span="12" class="el-coltitle">子女生日3：</el-col>
                  <el-col :span="12" class="el-coltext">
                    {{ userProfile.childBirthday3 }}
                  </el-col>
                </el-row>
                <!-- 备注字段 -->
                <el-row v-for="(item, index) in userRemarkList" :key="index" class="mg-b-10">
                  <el-col :span="12" class="el-coltitle">{{ item.displayName }}：</el-col>
                  <el-col :span="12" class="el-coltext">{{ item.currentDisplayValue }}</el-col>
                </el-row>
              </div>
              <a v-if="isShow" class="view-all">
                <span @click="viewHandle('')">
                  <span class="view-alltxt">{{ isText }}</span>
                  <i :class="isView ? 'el-icon-arrow-up' : 'el-icon-arrow-down'" />
                </span>
              </a>
            </el-form>
          </div>
        </div>
      </el-col>
      <el-col :span="19">
        <div class="right-inner">
          <div class="pg-con-box mg-l-auto">
            <div class="pg-edit-box">
              <el-button
                v-if="memberInfo.bizStatus == 1"
                type="danger"
                :disabled="!checkPermission('MemberEnableDisable')"
                plain
                @click="bizMemberHandle(1)"
                >冻结会员</el-button
              >

              <el-button
                v-if="memberInfo.bizStatus == 2"
                type="primary"
                :disabled="!checkPermission('MemberEnableDisable')"
                plain
                @click="bizMemberHandle(2)"
                >恢复会员</el-button
              >

              <el-button
                type="primary"
                plain
                :disabled="!checkPermission('ChangeMobile')"
                @click="showChangeMobileDialog()"
                >修改手机号</el-button
              >
              <el-button
                type="primary"
                plain
                :disabled="!checkPermission('MemberCardConfigLevelEdit')"
                @click="showChangeCardDialog()"
                >调整会员等级</el-button
              >
              <template v-if="memberInfo.mobile || memberInfo.cardNo">
                <el-button
                  type="primary"
                  plain
                  :disabled="!checkPermission('ConsBonusHistoryInsert')"
                  @click="
                    $router.push(
                      `/point/serviceinput?groupId=${groupId}&projectId=${projectId}&account=${
                        memberInfo.cardNo || memberInfo.mobile
                      }`
                    )
                  "
                  >录入消费积分</el-button
                >
              </template>
              <template v-if="memberInfo.mobile || memberInfo.cardNo">
                <el-button
                  type="primary"
                  plain
                  :disabled="!checkPermission('UserBonusEdit')"
                  @click="
                    $router.push(
                      `/point/changepoint?groupId=${groupId}&projectId=${projectId}&account=${
                        memberInfo.cardNo || memberInfo.mobile
                      }`
                    )
                  "
                  >手动调整积分</el-button
                >
              </template>
            </div>
          </div>
          <div class="pg-con-box mg-l-auto">
            <div class="pg-edit-box">
              <el-tabs v-model="activeName">
                <!-- <el-tab-pane label="会员卡&积分" name="infoone">
                <MemberCardBonus
                  :groupProjects="groupProjects"
                  :memberbonusPools="memberbonusPools"
                />
                </el-tab-pane>-->
                <el-tab-pane label="积分变更记录" name="infotwo">
                  <BonusHistory :group-projects="groupProjects" :bonus-pools="bonusPools" />
                </el-tab-pane>
                <el-tab-pane label="等级变更记录" name="infothree">
                  <GradeRecord v-if="activeName == 'infothree'" :member-pools="memberPools" />
                </el-tab-pane>
                <el-tab-pane label="消费积分记录" name="infofour">
                  <ConsBonusHistory :group-projects="groupProjects" />
                </el-tab-pane>
                <el-tab-pane label="手机号变更记录" name="infofive">
                  <ChangeMobileHistory v-if="activeName == 'infofive'" />
                </el-tab-pane>
                <el-tab-pane label="冻结/恢复记录" name="infosix">
                  <MemberBizRecord v-if="activeName == 'infosix'" />
                </el-tab-pane>
                <el-tab-pane label="用户资料修改记录" name="infoseven">
                  <UserInfoChangeHistory v-if="activeName == 'infoseven'" />
                </el-tab-pane>
              </el-tabs>
            </div>
          </div>
        </div>
      </el-col>
    </el-row>
    <el-dialog :title="bizTitle" :visible.sync="isShowBizDialog" width="700px">
      <el-alert :title="bizTip" type="warning" show-icon :closable="false" class="mg-b-10" />
      <el-form ref="form" label-width="130px">
        <el-form-item label="会员卡号：" class="mg-b-0">
          {{ memberInfo.cardNo }}
        </el-form-item>
        <el-form-item label="用户手机号：" class="mg-b-0">
          {{ memberInfo.mobile }}
        </el-form-item>
        <el-form-item label="会员等级：">{{ memberInfo.title }}</el-form-item>
        <el-form-item :label="bizLabel" class="mg-b-0">
          <el-select
            v-if="bizType == 1 && freezeReasonList && freezeReasonList.length > 0"
            v-model="bizForm.remark"
            placeholder="请选择"
            clearable
          >
            <el-option
              v-for="item in freezeReasonList"
              :key="item.value"
              :label="item.label"
              :value="item.value"
            />
          </el-select>
          <el-input
            v-else
            v-model="bizForm.remark"
            type="textarea"
            :rows="3"
            placeholder="请输入备注"
            class="wd-400"
            maxlength="150"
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
      <el-form ref="changeform" label-width="130px" :model="changeCardForm" :rules="changerules">
        <el-form-item label="会员卡号：" class="mg-b-0">
          {{ memberInfo.cardNo }}
        </el-form-item>
        <el-form-item label="用户手机号：" class="mg-b-0">
          {{ memberInfo.mobile }}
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
        <el-form-item v-if="!isOpenGradeComment"  label="变更备注：" class="mg-b-0">
          <el-input
            v-model="changeCardForm.remark"
            type="textarea"
            :rows="3"
            placeholder="请输入备注"
            maxlength="150"
            class="wd-400"
            clearable
          />
        </el-form-item>
        <el-form-item  v-if="isOpenGradeComment" label="变更备注：" class="mg-b-0">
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
    <el-dialog title="修改手机号" :visible.sync="isShowChangeMobileDialog" width="700px">
      <el-alert
        title="后台修改手机号，请确认用户身份后再操作。"
        type="warning"
        show-icon
        :closable="false"
        class="mg-b-10"
      />
      <el-form
        v-if="isShowChangeMobileDialog"
        ref="mobileform"
        label-width="130px"
        :rules="rules"
        :model="changeMobileForm"
      >
        <el-form-item label="原手机号：">{{ memberInfo.mobile }}</el-form-item>
        <el-form-item label="新手机号：" prop="mobile">
          <el-select
                    v-model="interCode"
                    size="small"
                    clearable
                    filterable
                    v-if="supportInterMobile"
                    class="custom-select"
                     @change="mobileBlurHandle"
                  >
                    <el-option
                      v-for="(item, index) in interMobileCodeOptions"
                      :key="index"
                      :value="item.code"
                      :label="item.name"
                    ></el-option>
           </el-select>
          <el-input
            v-model.number="changeMobileForm.mobile"
            placeholder="请输入手机号"
            class="wd-200"
            :maxlength="20"
            clearable
          />
          <el-button
            type="primary"
            :disabled="wDisabled"
            size="medium"
            class="mg-l-10"
            @click="sendMobileCodeHandle"
            >{{ sendText }}</el-button
          >
        </el-form-item>
        <el-form-item label="验证码：" prop="smsCode">
          <el-input
            v-model="changeMobileForm.smsCode"
            placeholder="请输入验证码"
            class="wd-300"
            maxlength="6"
            clearable
          />
        </el-form-item>
      </el-form>
      <div slot="footer" class="dialog-footer">
        <el-button size="medium" @click="isShowChangeMobileDialog = false">取 消</el-button>
        <el-button type="primary" size="medium" @click="updateMobileHandle">确 定</el-button>
      </div>
    </el-dialog>
    <el-dialog
      title="编辑用户资料"
      :visible.sync="isShowEditUserDialog"
      class="edituser-dialog"
      width="700px"
    >
      <EditUser
        ref="editUser"
        :user-id="userProfile.userId"
        :mobile="memberInfo.mobile"
        :user-remark-list="userRemarkList"
        :formrules="formrules"
        :user-profile="userDialogProfile"
      />
      <div slot="footer" class="dialog-footer">
        <el-button size="medium" @click="isShowEditUserDialog = false">取 消</el-button>
        <el-button type="primary" size="medium" @click="editUserHandle">确 定</el-button>
      </div>
    </el-dialog>
  </div>
</template>
<script>
import { mapGetters } from "vuex";
import {
  getUserActiveProjects,
  getMemberDetail,
  getUserInfo,
  getUserInfoUnDesensitized,
  getMemberGradeRecord,
  getUserBizRecord,
  bizMember,
  getMemberCardConfig,
  changeCardLevel,
  sendSmsCode,
  updateMobile,
  updateUserInfo
} from "@/api/user/index";
import { getGroupProjects, getGroupPool,getProjectDetail,getAllInterMobileCodeList } from "@/api/project/index";
import { getFieldSettingList } from "@/api/userinfo/index";
import {
  validateMobile,
  validateCode,
  validateVehicleNumber,
  validateNumber
} from "@/utils/validate";
import { parseMultiSelect, parseCity, parseCascader, toDisplayValue } from "@/utils/index";
import {
  ChangeMobileHistory,
  MemberBizRecord,
  ConsBonusHistory,
  GradeRecord,
  BonusHistory,
  MemberCardBonus,
  EditUser,
  UserInfoChangeHistory
} from "@/components/user/index";
import {
  resultHandle,
  dataSource,
  originSystem,
  busStatus,
  bizStatus,
  gender,
  marital,
  education,
  hasChildren,
  credentialsType,
  conveyanceType,
  incomeType,
  isPostalType,
  hobbyList,
  focusInfoList,
  acceptInfoTypeList,
  shoppingInterestList,
  activeInterestList
} from "@/utils/enum";
import { getFreezeReasonList,getMemberBasicSet, getGradeCommentConfigList} from "@/api/memberpool";

// 项目层的会员详情页
export default {
  components: {
    ChangeMobileHistory,
    MemberBizRecord,
    ConsBonusHistory,
    GradeRecord,
    BonusHistory,
    MemberCardBonus,
    EditUser,
    UserInfoChangeHistory
  },
  data() {
    const validateMobile = (rule, value, callback) => {
      //支持国际手机号时，必须填写inerCode国际区号
      if(this.supportInterMobile && this.interCode==""){
          callback(new Error("请输入国家区号"));
      }
      if (value == "") {
          callback(new Error("请输入手机号码"));
      }
      //不支持国际手机号 || +86 保留原手机号验证方式
      if(this.supportInterMobile==0 || this.interCode=="86"){
        if (/^1[3456789]\d{9}$/.test(value) == false) {
          callback(new Error("请输入正确的手机号码"));
        } 
      }
      //其它情况，手机号最少输入四位
      if (String(value).length<4) {
          callback(new Error("手机号最少输入四位"));
      }
       callback();

    };
    const validateCode = (rule, value, callback) => {
      if (value == "") {
        callback(new Error("请输入短信验证码"));
      } else if (/^\d{6}$/.test(value) == false) {
        callback(new Error("请输入6位数字验证码"));
      } else {
        callback();
      }
    };

    return {
      activeName: "infotwo",
      memberInfo: {},
      userProfile: {},
      userRemarkSettingList: [],
      userRemarkList: [],
      dataSource,
      originSystem,
      busStatus,
      groupProjects: [],
      memberPools: [],
      bonusPools: [],
      memberbonusPools: [],
      searchData: {
        projectId: "",
        memberPoolId: "",
        gradeChangeType: ""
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
      bizLabel: "冻结备注：",
      // 显示调整会员等级窗口
      changeCardForm: { remark: "", memberCardConfigId: "" },
      isShowChangeCardDialog: false,
      memberCards: [],
      // 修改手机号
      changeMobileForm: {
        mobile: "",
        smsCode: ""
      },
      isShowChangeMobileDialog: false,
      isShowEditUserDialog: false,
      changerules: {
        memberCardConfigId: [{ required: true, message: "请选择调整等级", trigger: "foucus" }]
      },
      rules: {
        smsCode: [{ validator: validateCode, required: true, trigger: "blur" }],
        mobile: [
          {
            validator: validateMobile,
            required: true,
            trigger: "blur"
          }
        ]
      },
      gender,
      marital,
      education,
      bizStatus,
      credentialsType, // 证件
      conveyanceType, // 交通工具
      incomeType, // 收入来源
      isPostalType,
      hobbyList,
      focusInfoList,
      acceptInfoTypeList,
      shoppingInterestList,
      activeInterestList,
      hasChildren,
      userActiveProjects: [],
      isShowOne: false,
      isViewOne: true,
      isTextOne: "查看全部",
      isShow: true,
      isView: true,
      isText: "查看全部",
      // bizTitle: "冻结用户",
      // bizTip: "冻结用户后，用户会员卡不可使用，并且用户也无法重新开卡！",
      wDisabled: false,
      sendText: "发送验证码",
      sendTimer: null,
      sendtime: 60,
      formrules: {},
      userDialogProfile: {},
      // 冻结备注下拉列表
      freezeReasonList: [],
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
      interMobileCodeOptions: [],
      supportInterMobile:0,
      interCode:"",
    };
  },
  mounted() {
    this.getMemberDetail();
    this.getUserProfile();
    this.getGroupProjects();
    this.getGroupPool();
    // 等级变更记录
    // this.getMemberGradeRecord();
    // this.getUserBizRecord();
  },
  computed: { ...mapGetters(["groupId", "projectId", "userId"]) },
  methods: {
    editUserAction() {
      // this.isShowEditUserDialog = true;
      // this.getUserProfile();
      const { userId } = this;
      this.getUserProfileUnDesensitized({ userId });
    },
    // 获取用户资料，不脱敏
    getUserProfileUnDesensitized({ userId }) {
      getUserInfoUnDesensitized({ userId }).then(res => {
        let { bizCode, data, msg } = res || {};
        data = data || {};
        if (bizCode != 1) {
          this.$message({
            message: msg,
            type: "warning"
          });
          return;
        }

        this.userDialogProfile = data;
        this.userDialogProfile.cityarea = [
          String(data.provinceId),
          String(data.cityId),
          String(data.districtsId)
        ];

        this.isShowEditUserDialog = true;
      });
    },
    // 获取会员详情
    getMemberDetail() {
      const { memberId: id } = this.$route.query,
        { projectId } = this;

      getMemberDetail({ id, projectId }).then(res => {
        const { bizCode, data, msg } = res || {};
        if (bizCode != 1) {
          this.$message({
            message: msg,
            type: "warning"
          });
        }
        const { cardNo, mobile, bonus, createTime, bizStatus, title, memberPoolId, projectName } =
          data || {};
        this.memberInfo = {
          cardNo,
          mobile,
          bonus,
          createTime,
          bizStatus,
          title,
          memberPoolId,
          projectName
        };

        this.$nextTick(() => {
          this.showHandle();
        });
        this.getMemberCardConfig();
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
        let { data } = res,
          memberdata = data.filter(item => {
            return item.businessType == 1 || item.businessType == 3;
          }),
          bonusdata = data.filter(item => {
            return item.businessType == 2 || item.businessType == 3;
          });
        this.memberPools = memberdata;
        this.bonusPools = bonusdata;
        this.memberbonusPools = data;
      });
    },
    // 获取等级变更记录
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
    getUserBizRecord() {
      let { userId } = this,
        { pageIndex, pageSize, prePageIndex } = this.biz,
        data = {
          pageIndex,
          pageSize,
          prePageIndex,
          userId
        };
      getUserBizRecord(data).then(res => {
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
        this.bizLabel = "恢复备注：";
      } else {
        this.bizTitle = "冻结会员卡";
        this.bizTip = "会员卡冻结后，用户会员卡不可使用！";
        this.bizLabel = "冻结备注：";
        this.getFreezeReasonList();
      }
    },
    // 冻结和恢复会员
    bizMemberConfirm() {
      let { bizType } = this,
        { memberId: id } = this.$route.query,
        { memberPoolId } = this.memberInfo,
        { userId } = this,
        url = "/member/disable",
        message = "冻结成功",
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
    showChangeCardDialog()
    {
      this.isShowChangeCardDialog=true;

      //获取升降级备注配置
      this.getGradeCommentConfig();
    },
    //获取升降级备注配置
    getGradeCommentConfig() {
      getMemberBasicSet({ memberPoolId:  this.memberInfo.memberPoolId }).then(res => {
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
        memberPoolId:  this.memberInfo.memberPoolId,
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

    // 调整会员卡等级
    changeCardConfirm() {
      const { memberId: id } = this.$route.query,
        { memberCardConfigId } = this.changeCardForm,
        data = {
          ...this.changeCardForm,
          projectId: this.projectId,
          memberCardConfigId: Number(memberCardConfigId),
          id: Number(id)
        };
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
                const { memberCards } = this,
                  arr = memberCards.filter(item => {
                    return item.id == memberCardConfigId;
                  });
                this.isShowChangeCardDialog = false;
                this.memberInfo.title = arr[0].title;
                this.changeCardForm = {};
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
    // 获取用户备注字段
    getRemarkList() {
      const { groupId } = this;
      getFieldSettingList({ groupId: groupId }).then(res => {
        const { data } = res || {};
        this.userRemarkSettingList = data;
        this.userRemarkList = [];

        for (let index = 0; index < 20; index++) {
          const codeName = "remark" + (index + 1);
          const displayName = "备注" + (index + 1);
          const item = data.find(t => t.codeName === codeName);
          if (item) {
            const temp = {
              codeName: item.codeName,
              displayName: item.displayName,
              displayValue: this.userProfile[codeName],
              placeholder: item.placeHolder,
              isDisplay: item.isDisplay,
              isRequired: item.isRequired,
              isModified: item.isModified,
              maxLength: item.maxLength,
              minLength: item.minLength,
              hasDefaultValue: item.hasDefaultValue,
              defaultValue: item.defaultValue,
              fieldType: item.fieldType,
              fieldContent: item.fieldContent,
              currentDisplayValue: toDisplayValue(this.userProfile[codeName], item.fieldType)
            };

            /*
              temp[item.codeName] 是在编辑页面需要绑定的字段
              temp[displayName] 是需要显示在左侧的字段中文名称
              temp[displayValue] 是编辑页面要显示的内容
              temp[currentDisplayValue] 是当前详情页要显示的内容
              */

            // let val =
            //   (temp.displayValue == "" || temp.displayValue == null) && item.hasDefaultValue
            //     ? temp.defaultValue
            //     : temp.displayValue;
            // temp.displayValue = val;
            const val = temp.displayValue;
            if (item.fieldType == 5) {
              temp[item.codeName] = val;
            } else if (item.fieldType == 6) {
              temp[item.codeName] = parseMultiSelect(val);
            } else if (item.fieldType == 9) {
              temp[item.codeName] = this.parseCity(val);
            } else if (item.fieldType == 10) {
              temp[item.codeName] = this.parseCascader(val);
            } else {
              temp[item.codeName] = val;
            }
            this.userRemarkList.push(temp);

            // 生成表单校验规则
            const rules = [
              {
                required: Boolean(Number(item.isRequired)),
                trigger: "blur",
                message: item.placeHolder
              }
            ];

            const lengthArray = [1, 2, 3, 4];

            if (lengthArray.includes(item.fieldType)) {
              let msg = "";
              if (item.minLength != null && item.maxLength != null) {
                msg = `${temp.displayName}长度必须在${item.minLength}到${item.maxLength}之间`;
              } else if (item.maxLength != null) {
                msg = `${temp.displayName}长度必须小于${item.maxLength}`;
              } else if (item.minLength != null) {
                msg = `${temp.displayName}长度必须大于${item.minLength}`;
              }
              if (msg != "") {
                rules.push({
                  max: item.maxLength,
                  min: item.minLength,
                  trigger: "blur",
                  message: msg
                });
              }
              if (item.fieldType == 3) {
                rules.push({
                  validator: validateNumber,
                  trigger: "blur"
                });
              }
              if (item.fieldType == 4) {
                rules.push({
                  validator: validateVehicleNumber,
                  trigger: "blur"
                });
              }
            }

            this.formrules[item.codeName] = rules;
          } else {
            // let temp = {
            //   codeName: codeName,
            //   displayName: displayName,
            //   displayValue: this.userProfile[codeName],
            //   isRequired: 0,
            //   isModified: 1,
            //   fieldType: 1,
            //   currentDisplayValue: toDisplayValue(this.userProfile[codeName], 1)
            // };
            // temp[codeName] = temp.displayValue;
            // this.userRemarkList.push(temp);
          }
        }
      });
    },
    // 发送验证码
    sendMobileCodeHandle() {
      this.$refs.mobileform.validateField("mobile", valid => {
        if (valid) {
          return false;
        }
        const { groupId, projectId } = this,
          { mobile } = this.changeMobileForm,
          data = { groupId, projectId, smsType: 7, mobile };

        //如果开启了国际手机号，那么就需要处理国际区号-手机号
        if(this.supportInterMobile===1 && this.interCode!="" && this.interCode!=="86"){
            data.mobile=this.interCode+"-"+data.mobile;
        }

        sendSmsCode(data).then(res => {
          const { bizCode, msg } = res;
          if (bizCode == 1) {
            this.wDisabled = true;
            this.sendTimer = setInterval(() => {
              this.countDown();
            }, 1000);
            this.$message({
              message: "发送成功",
              type: "success",
              onClose: () => {}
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
    // 发送验证码按钮倒计时
    countDown() {
      let { sendTimer, sendtime } = this;
      this.sendText = sendtime;

      if (!sendtime) {
        sendTimer && clearInterval(sendTimer);
        this.sendtime = 60;
        this.wDisabled = false;
        this.sendText = "发送验证码";
        return;
      }
      this.sendtime = --sendtime;
    },
    // 修改手机号
    updateMobileHandle() {
      const { userId } = this,
        data = { ...this.changeMobileForm, userId };
      this.$refs.mobileform.validate((valid, error) => {
        if (!valid) {
          return false;
        }
        //如果开启了国际手机号，那么就需要处理国际区号-手机号
        if(this.supportInterMobile===1 && this.interCode!="" && this.interCode!=="86"){
            data.mobile=this.interCode+"-"+data.mobile;
        }
        updateMobile(data).then(res => {
          const { bizCode, msg } = res;
          if (bizCode == 1) {
            this.$message({
              message: "修改成功",
              duration: 2000,
              type: "success",
              onClose: () => {
                const { mobile } = this.changeMobileForm;
                this.memberInfo.mobile = data.mobile;
                this.isShowChangeMobileDialog = false;
                this.changeMobileForm = {};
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
    editUserHandle() {
      let formdata = this.$refs.editUser.getData(),
        { groupId, projectId, userId } = this,
        data = { ...formdata, groupId, projectId, userId };
      this.$refs.editUser.getRefForm().validate((valid, error) => {
        console.log(valid, "yan");
        if (!valid) {
          return false;
        }
        updateUserInfo(data).then(res => {
          const { bizCode, msg } = res;
          if (bizCode == 1) {
            this.$message({
              message: "修改成功",
              duration: 2000,
              type: "success",
              onClose: () => {
                this.isShowEditUserDialog = false;
                // this.userProfile = { ...formdata };
                // 更新后重新调用脱敏查看接口
                this.getUserProfile({ userId });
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
    // 冻结解冻记录
    bizhandleCurrentChange(currentpage) {
      this.biz.pageIndex = currentpage;
      this.biz.searchData.prePageIndex = currentpage;
      this.getUserBizRecord();
    },
    // 等级变更记录
    handleCurrentChange(currentpage) {
      this.pageIndex = currentpage;
      this.searchData.prePageIndex = currentpage;
      this.getMemberGradeRecord();
    },
    // 获取用户激活项目
    getUserActiveProjects({ userId }) {
      getUserActiveProjects({ userId }).then(res => {
        const { data = [] } = res || [];
        this.userActiveProjects = data;
        this.$nextTick(() => {
          this.showHandle();
        });
      });
    },
    // 获取用户资料
    getUserProfile() {
      const { userId } = this;
      getUserInfo({ userId }).then(res => {
        let { bizCode, data, msg } = res || {};
        data = data || {};
        this.userProfile = data;
        this.userProfile.cityarea = [
          String(data.provinceId),
          String(data.cityId),
          String(data.districtsId)
        ];
        this.getRemarkList();
        // this.$nextTick(() => {
        //   this.showHandle();
        // });
      });
    },
    // 激活项目和用户资料的查看全部
    showHandle() {
      const { userActive, userProfile } = this.$refs;
      const heightOne = (userActive && userActive.offsetHeight) || 0,
        height = userProfile.offsetHeight,
        isShow = height > 160,
        isShowOne = heightOne > 160;
      this.isShowOne = isShowOne;
      this.isViewOne = !isShowOne;

      this.isShow = isShow;
      this.isView = !isShow;
    },
    viewHandle(value) {
      const bool = !this[`isView${value}`];
      this[`isView${value}`] = bool;
      const isText = bool ? "收起" : "查看全部";
      this[`isText${value}`] = isText;
    },
    // 查询冻结备注列表
    getFreezeReasonList() {
      getFreezeReasonList({ projectId: this.projectId }).then(res => {
        const { bizCode, data, msg } = res || {};
        if (bizCode === 1) {
          // 过滤掉冻结状态的数据
          this.freezeReasonList = data
            .filter(item => item.bizStatus === 1)
            .map(item => {
              return { label: item.reason, value: item.reason };
            });
        } else {
          this.$message({
            type: "warning",
            message: msg
          });
        }
      });
    },
    
    mobileBlurHandle() {
      this.$refs.mobileform.validateField("mobile", valid => {
        if (valid) {
          return false;
        }
      });
    },
    showChangeMobileDialog()
    {
      this.isShowChangeMobileDialog=true;

      //获取升降级备注配置
      this.getProjectDetail();
    },
    //获取项目详情
    getProjectDetail() {
      this.interMobileCodeOptions=[];
      getProjectDetail({ id:this.projectId }).then((result) => {
        let {
          supportInterMobile,
          interMobileList
        } = result.data;
        
        this.supportInterMobile=supportInterMobile && interMobileList && interMobileList!==""?1:0;
        //如果项目配置的支持国际手机号
        if(supportInterMobile){
            let selectedInterCodeIDList =interMobileList.split(',');
            getAllInterMobileCodeList({})
            .then((res) => {
              if (res && res.bizCode == 1) {
                res.data.forEach(item => {
                  if(selectedInterCodeIDList.includes(item.id+"")){
                    this.interMobileCodeOptions.push({
                      name: '+'+item.code+'('+item.name+')',
                      code: item.code,
                    });
                  }
                });
                if (this.interMobileCodeOptions && this.interMobileCodeOptions.length > 0) {
                  // 设置第一个选项为默认选中
                  this.interCode = this.interMobileCodeOptions[0].code;
                }
              }
            })
            .catch((err) => {});
        }
      });
    },
    resultHandle,
    parseCity,
    parseCascader,
    toDisplayValue
  }
};
</script>
<style scoped lang="scss">
.user-inner,
.right-inner {
  // background: #fff;
}

::v-deep.detail-tipbox {
  display: flex;
  text-align: center;
  justify-content: space-between;
  .titbox-title {
    font-size: 14px;
    margin-bottom: 15px;
  }
  .titbox-number {
    color: #409eff;
    font-size: 20px;
  }
}
.user-avatar {
  background: #fff;
}
.user-top {
  display: flex;
  justify-content: space-between;
  align-items: center;
  .top-left {
    display: flex;
    align-items: center;
  }
  .user-name {
    font-size: 18px;
  }
  .user-success {
    position: relative;
    color: #67c239;
    &::before {
      position: absolute;
      top: 50%;
      left: -12px;
      margin-top: -4px;
      display: block;
      content: "";
      width: 8px;
      height: 8px;
      border-radius: 50%;
      background: #67c239;
    }
  }
  .user-fail {
    position: relative;
    color: #f56c6c;
    &::before {
      position: absolute;
      top: 50%;
      left: -12px;
      margin-top: -4px;
      display: block;
      content: "";
      width: 8px;
      height: 8px;
      border-radius: 50%;
      background: #f56c6c;
    }
  }
}
.form-con {
  height: 160px;
  overflow: hidden;
}
.form-activecon {
  height: 150px;
  overflow: hidden;
}
.form-auto {
  height: auto;
}
.view-all {
  display: block;
  text-align: center;
  .view-alltxt {
    display: block;
  }
}
.active-item {
  display: inline-block;
}
.pg-title-box {
  .title-txt {
    font-size: 18px;
    color: #303133;
  }
}
.el-link.is-disabled {
  cursor: default;
}
::v-deep.user-form {
  .el-form-item__label {
    text-align: left;
    color: #666;
  }
  .el-form-item__content {
    text-align: right;
    color: #333;
  }
}

.el-coltitle {
  color: #666;
  font-size: 14px;
  font-weight: 700;
  text-align: left;
  line-height: 20px;
}
.el-coltext {
  color: #333;
  text-align: right;
  line-height: 20px;
  word-break: break-all;
}
::v-deep.edituser-dialog {
  .el-dialog__body {
    height: 600px;
    overflow-y: scroll;
  }
}
.flex-box {
  display: flex;
  justify-content: space-between;
}
::v-deep.custom-select {
  .el-input--small,
  .el-input__inner,
  .el-select--small{
     width: 150px !important; /* 例如，设置为150像素 */
  }
}

</style>
