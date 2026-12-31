<template>
  <div class="app-container">
    <div class="pg-box">
      <div class="pg-tit-bar">
        <h1>{{ this.$route.meta.title }}
          <el-button
            v-if="isHasOp && msdConfig.operateList.includes(5)"
            size="small"
            type="primary"
            plain
            @click="$router.push(`/member/add?groupId=${groupId}&projectId=${projectId}`)"
          >
            新增会员
          </el-button>
        </h1>
        
      </div>
      <div class="pg-con-box">
        <div class="pg-search-box set-main">
          <el-form
            ref="form"
            label-width="170px"
            size="large"
            class="search-form"
            :rules="rules"
            :model="searchData"
          >
            <el-row>
              <el-col :span="12">
                <el-form-item label="用户会员查询">
                  <div class="inner-flex-box">
                    <el-select
                      v-model="searchData.memberSearchType"
                      style="width: 30%"
                      placeholder="请选择"
                    >
                      <el-option :value="1" label="手机号" />
                      <el-option :value="2" label="会员卡号" />
                      <el-option :value="3" label="用户ID" />
                    </el-select>
                    <div class="with-after">
                      <el-input
                        v-model="searchData.memberSearchKey"
                        placeholder="请输入"
                        maxlength="20"
                        clearable
                        style="width: 100%"
                      ></el-input>
                    </div>
                    <div class="with-after">
                      <el-button size="small" icon="el-icon-search" round @click="memberSearchHandle"
                        >搜索</el-button
                      >
                    </div>
                  </div>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row>
              <el-col :span="12">
                <el-form-item label="注销日志查询">
                  <div class="inner-flex-box">
                    <el-select
                      v-model="searchData.logoffSearchType"
                      style="width: 30%"
                      placeholder="请选择"
                    >
                      <el-option :value="1" label="用户" />
                      <!-- <el-option :value="2" label="会员" /> -->
                    </el-select>
                    <div class="with-after">
                      <el-input
                        v-model="searchData.logoffSearchKey"
                        placeholder="请输入手机号"
                        maxlength="20"
                        clearable
                        style="width: 100%"
                      ></el-input>
                    </div>
                    <div class="with-after">
                      <el-button size="small" icon="el-icon-search" round @click="logoffSearchHandle"
                        >搜索</el-button
                      >
                    </div>
                  </div>
                </el-form-item>
              </el-col>
              <div class="clear-div" v-if="false">
                <el-button size="large" style="margin-left: 100px;" @click="clearHandle">清除</el-button>
              </div>
            </el-row>
          </el-form>
        </div>
      </div>

      <div class="pg-box">
        <div class="pg-tit-bar" style="height:17px">
          <h4 style="line-height:0px !important" >查询结果</h4>
        </div>
        <div v-if="hasUser && searchType==1"  v-loading="searchLoading" class="pg-con-box pg_result">
          <div class="res_user dis_column">
            <div class="res_user_tp dis_column">
              <div class="res_user_item">
                <el-avatar
                  style="width:55px;height:60px;"
                  class="user-avatar"
                  src="data:image/png;base64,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"
                />
                <span
                  :class="{
                    'user-success': userObj.bizStatus == 1,
                    'user-fail': userObj.bizStatus == 2
                  }"
                  >{{ bizStatus[userObj.bizStatus] }}</span>
              </div>
              <div class="res_user_item">
                <div>用户id：</div> <div>{{ userObj.userId }}</div>
              </div>
               <div class="res_user_item">
                <div>用户昵称：</div> <div>{{ userObj.nickName }}</div>
              </div>
               <div class="res_user_item">
                <div>手机号：</div> <div>{{ userObj.mobile }}</div>
              </div>
               <div class="res_user_item">
                <div>来源平台：</div> <div>{{ dataSource[userObj.dataSource]}}</div>
              </div>
               <div class="res_user_item">
                <div>来源系统：</div> <div>{{ originSystem[userObj.originSystem] }}</div>
              </div>
               <div class="res_user_item">
                <div>注册项目：</div> <div>{{ userObj.projectName }}</div>
              </div>
               <div class="res_user_item">
                <div>注册日期：</div> <div>{{ userObj.createTime }}</div>
              </div>
            </div>
            <div class="res_user_btm dis_column" v-if="userInfoObj.tpArr.length > 0">
              <div class="res_user_btm_tit">用户资料</div>
              <template v-for="(item, index) in userInfoObj.tpArr">
                <div class="res_user_item" v-if="userInfoObj.isShowMore ? true : index <=2">
                  <div>{{ item.key }}</div>
                  <div>{{ item.value }}</div>
                  <!-- <div v-if="item.key==='业余爱好'">{{  resultHandleV2(item.value, hobbyList) }}</div>
                  <div v-else-if="item.key==='关注信息'">{{  resultHandleV2(item.value, focusInfoList) }}</div>
                  <div v-else-if="item.key==='接受信息方式'">{{  resultHandleV2(item.value, acceptInfoTypeList) }}</div>
                  <div v-else-if="item.key==='购物喜好'">{{  resultHandleV2(item.value, shoppingInterestList) }}</div>
                  <div v-else-if="item.key==='活动喜好'">{{  resultHandleV2(item.value, activeInterestList) }}</div>
                  <div v-else>{{  item.value }}</div> -->
                </div>
              </template>
              <div
                class="item_showmore"
                @click="userInfoObj.isShowMore = !userInfoObj.isShowMore"
                v-if="userInfoObj.tpArr.length > 3"
              >
                <el-button type="text" icon="el-icon-caret-bottom">{{
                  !userInfoObj.isShowMore ? "展开更多" : "收起"
                }}</el-button>
              </div>
            </div>
          </div>
          <div class="res_op">
            <div class="res_op_tit">操作台</div>
            <div class="res_op_btns">
              <div class="res_op_btns_item" style="width:40%">
                <el-row :gutter="20">
                  <el-col :span="6" style="margin-bottom: 12px;width:33%" class="">
                    <el-button
                      v-if="userObj.bizStatus == 1"
                      type="danger" style="width:100%" 
                      :disabled="!isHasOp  || !msdConfig.operateList.includes(2)"
                      plain
                      @click="bizUserHandle(1)"
                      >冻结用户</el-button
                    >
                    <el-button
                      v-if="userObj.bizStatus == 2"
                      type="primary" style="width:100%" 
                      :disabled="!isHasOp  || !msdConfig.operateList.includes(2)"
                      plain
                      @click="bizUserHandle(2)"
                      >恢复用户</el-button
                    >
                  </el-col>
                  <el-col :span="6" style="margin-bottom: 12px;width:33%" class="">
                    <el-button
                      type="primary"  style="width:100%"
                      plain
                      :disabled="!isHasOp  || !msdConfig.operateList.includes(3)"
                      @click="showChangeMobileDialog()"
                      >修改手机号</el-button
                    >
                  </el-col>
                  <el-col :span="6" style="margin-bottom: 12px;width:33%" class="">
                    <el-button
                      type="primary"  style="width:100%"
                      plain
                      :disabled="!isHasOp  || !msdConfig.operateList.includes(4)"
                      @click="editUserAction()"
                      >编辑资料</el-button
                    >
                  </el-col>
                </el-row>
                <el-row :gutter="20">
                  <el-col :span="6" style="margin-bottom: 12px;width:33%" class="">
                    <el-button v-if="memberObj.bizStatus == 1"
                      type="danger"  style="width:100%"
                      :disabled="!isHasOp  || !msdConfig.operateList.includes(7)"
                      plain
                      @click="bizMemberHandle(1)"
                      >冻结会员</el-button
                    >
                    <el-button v-if="memberObj.bizStatus == 2"
                      type="primary"  style="width:100%"
                      :disabled="!isHasOp  || !msdConfig.operateList.includes(7)"
                      plain
                      @click="bizMemberHandle(2)"
                      >恢复会员</el-button
                    >
                  </el-col>
                  <el-col :span="6" style="margin-bottom: 12px;width:33%" class="">
                    <el-button
                      type="primary"  style="width:100%"
                      plain 
                      :disabled="!isHasOp || memberObj.bizStatus == 2 || !msdConfig.operateList.includes(8)"
                      @click="showChangeCardDialog()"
                      >调整会员等级</el-button
                    >
                  </el-col>
                  <el-col :span="6" style="margin-bottom: 12px;width:33%" class="">
                    <template v-if="userObj.mobile || memberObj.cardNo">
                      <el-button
                        type="primary"
                        plain  style="width:100%"
                        :disabled="!isHasOp || memberObj.bizStatus == 2  || !msdConfig.operateList.includes(9)"
                        @click="openInNewWindow('',2)"
                        >调整积分</el-button
                      >
                    </template>
                  </el-col>
                </el-row>
              </div>
              <div class="res_op_btns_item"  style="width:60%">
                <el-row :gutter="20">
                  <el-col
                    :span="6"
                    class=""
                    style="margin-bottom: 12px;width:25%"
                    v-for="(button, index) in oprationObj.lfArr"
                    v-if="!oprationObj.isShowMore ? index < 8 : true"
                    :key="index"
                  >
                    <template v-if="true">
                      <el-button
                        type="primary"
                        plain
                        style="width:100%;overflow: hidden;text-overflow: ellipsis;white-space: nowrap;"
                        :disabled="!button.isOpJump"
                        @click="openInNewWindow(button.url,button.towhere)"
                        v-text="button.name"
                        ></el-button
                      >
                    </template>
                  </el-col>
                </el-row>
                <div
                  class="item_showmore"
                  @click="oprationObj.isShowMore = !oprationObj.isShowMore"
                  v-if="oprationObj.lfArr.length > 8"
                >
                  <el-button type="text" icon="el-icon-caret-bottom">{{
                    !oprationObj.isShowMore ? "展开更多" : "收起"
                  }}</el-button>
                </div>
              </div>
            </div>
            <el-tabs ref="leftData" v-if="userObj.userId>0" v-model="firstTableType" @tab-click="secondTableType = 'infoone'">
              <el-tab-pane label="基础信息"  name="infoone" >
                <el-row :gutter="24">
                  <MemberCardBonus
                  :memberbonus-pools="memberbonusPools"
                  :show-search="false"
                  :page-size="2"
                  :key="refreshKey"
                  v-if="firstTableType == 'infoone'" 
                />
               </el-row>
                <el-tabs v-model="secondTableType">
                  <el-tab-pane label="手机号变更记录" name="infoone">
                      <ChangeMobileHistory v-if="firstTableType =='infoone' && secondTableType == 'infoone'" />
                  </el-tab-pane>
                  <el-tab-pane label="用户冻结记录" name="infotwo">
                      <UserBizRecord v-if="firstTableType =='infoone' && secondTableType == 'infotwo'" />
                  </el-tab-pane>
                  <el-tab-pane label="会员冻结记录" name="infothree">
                      <MemberBizRecord v-if="firstTableType =='infoone' && secondTableType == 'infothree'" />
                  </el-tab-pane>
                  <el-tab-pane label="用户资料修改记录" name="infofour">
                      <UserInfoChangeHistory v-if="firstTableType =='infoone' && secondTableType == 'infofour'"  :show-search="false" />
                  </el-tab-pane>
                </el-tabs>
              </el-tab-pane>
              <el-tab-pane label="会员卡信息"   name="infotwo">
                <el-tabs v-model="secondTableType">
                  <el-tab-pane label="等级变更记录" name="infoone">
                      <GradeRecord v-if="firstTableType =='infotwo' && secondTableType == 'infoone'" :member-pools="memberPools" :show-search="false" />
                  </el-tab-pane>
                </el-tabs>
              </el-tab-pane>
              <el-tab-pane label="积分信息"   name="infothree">
                <el-tabs v-model="secondTableType">
                  <el-tab-pane label="积分变更记录" name="infoone">
                      <BonusHistory v-if="firstTableType =='infothree' && secondTableType == 'infoone'"  :bonus-pools="bonusPools" :is-group="false" :show-search="false"/>
                  </el-tab-pane>
                  <el-tab-pane label="预清零积分" name="infotwo">
                      <BonusClear v-if="firstTableType =='infothree' && secondTableType == 'infotwo'" />
                  </el-tab-pane>
                  <el-tab-pane v-if="msdConfig.canViewConsume" label="消费积分记录" name="infothree">
                      <ConsBonusHistory  :is-group="true" :show-search="false" v-if="firstTableType =='infothree' && secondTableType == 'infothree'"   />
                  </el-tab-pane>
                </el-tabs>
              </el-tab-pane>
            </el-tabs>
          </div>
        </div>
        <div v-else-if="searchType==2">
          <UserLogOffHistory v-if="searchType==2" :search-type="searchData.logoffSearchType" :mobile="searchData.logoffSearchKey" :key="refreshKey"/>
        </div>
         <EmptyArea v-else />
      </div>
    </div>
  <!--冻结、恢复用户-->
  <el-dialog :title="bizTitle" :visible.sync="isShowUserBizDialog" width="700px">
      <el-alert :title="bizTip" type="warning" show-icon :closable="false" class="mg-b-10" />
      <el-form label-width="130px">
        <el-form-item label="用户ID：" class="mg-b-0">
          {{ userObj.userId }}
        </el-form-item>
        <el-form-item label="用户手机号：" class="mg-b-0">
          {{ userObj.mobile }}
        </el-form-item>
        <el-form-item :label="bizLabel" class="mg-b-0">
          <el-input
            v-model="bizUserForm.remark"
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
        <el-button size="medium" @click="isShowUserBizDialog = false">取 消</el-button>
        <el-button type="primary" size="medium" @click="bizUserConfirm">确 定</el-button>
      </div>
  </el-dialog>
  <!--冻结、恢复会员-->
  <el-dialog :title="bizTitle" :visible.sync="isShowMemberBizDialog" width="700px">
      <el-alert :title="bizTip" type="warning" show-icon :closable="false" class="mg-b-10" />
      <el-form ref="form" label-width="130px">
        <el-form-item label="会员卡号：" class="mg-b-0">
          {{ memberObj.cardNo }}
        </el-form-item>
        <el-form-item label="用户手机号：" class="mg-b-0">
          {{ userObj.mobile }}
        </el-form-item>
        <el-form-item label="会员等级：">{{ memberObj.title }}</el-form-item>
        <el-form-item :label="bizLabel" class="mg-b-0">
          <el-select
            v-if="member_bizType == 1 && freezeReasonList && freezeReasonList.length > 0"
            v-model="bizMemberForm.remark"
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
            v-model="bizMemberForm.remark"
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
        <el-button size="medium" @click="isShowMemberBizDialog = false">取 消</el-button>
        <el-button type="primary" size="medium" @click="bizMemberConfirm">确 定</el-button>
      </div>
    </el-dialog>
  <!--修改手机号-->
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
        <el-form-item label="原手机号：">{{ userObj.mobile }}</el-form-item>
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
  <!--调整会员等级-->
  <el-dialog title="调整会员等级" :visible.sync="isShowChangeCardDialog" width="700px">
      <el-form ref="changeform" label-width="130px" :model="changeCardForm" :rules="changeCardRules">
        <el-form-item label="会员卡号：" class="mg-b-0">
          {{ memberObj.cardNo }}
        </el-form-item>
        <el-form-item label="用户手机号：" class="mg-b-0">
          {{ userObj.mobile }}
        </el-form-item>
        <el-form-item label="当前会员等级：">
          {{ memberObj.title }}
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
  <!--编辑用户资料-->
  <el-dialog
      title="编辑用户资料"
      :visible.sync="isShowEditUserDialog"
      class="edituser-dialog"
      width="700px"
    >
      <EditUser
        ref="editUser"
        :user-id="userObj.userId"
        :mobile="userObj.mobile"
        :user-remark-list="userRemarkList"
        :formrules="editUserInfoFormrules"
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
  resultHandleV2,
  dataSource,
  originSystem,
  bizStatus,
  hobbyList,
  focusInfoList,
  acceptInfoTypeList,
  shoppingInterestList,
  activeInterestList
} from "@/utils/enum";
import { memberSearchMsd} from "@/api/msd";
import { getProjectDetail,getAllInterMobileCodeList } from "@/api/project/index";
import {
  getUserInfoUnDesensitized,
  bizUser,
  bizMember,
  getMemberCardConfig,
  changeCardLevel,
  sendSmsCode,
  updateMobile,
  updateUserInfo
} from "@/api/user/index";
import { getFreezeReasonList,getMemberBasicSet, getGradeCommentConfigList} from "@/api/memberpool";
import {
  ChangeMobileHistory,
  UserBizRecord,
  ConsBonusHistory,
  GradeRecord,
  BonusHistory,
  MemberCardBonus,
  EditUser,
  UserInfoChangeHistory,
  MemberBizRecord,
  BonusClear,
  UserLogOffHistory
} from "@/components/user/index";
import EmptyArea from "@/components/user/empty";

export default {
  name: "MsdShow",
  props: {},
  components: {
    ChangeMobileHistory,
    UserBizRecord,
    ConsBonusHistory,
    GradeRecord,
    BonusHistory,
    MemberCardBonus,
    EditUser,
    UserInfoChangeHistory,
    MemberBizRecord,
    BonusClear,
    EmptyArea,
    UserLogOffHistory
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
      firstTableType: "",
      secondTableType: "",

      searchLoading:false,
      isHasOp:false,

      //-----冻结恢复会员
      isShowMemberBizDialog: false,   // 显示冻结会员窗口
      member_bizType:0,
      bizTitle:"", //冻结会员还是恢复会员的title
      bizTip : "",
      bizLabel : "",
      freezeReasonList: [],   // 冻结备注下拉列表
      bizMemberForm: { remark: "" },

      //-----冻结恢复用户
      isShowUserBizDialog: false,   // 显示冻结会员窗口
      user_bizType:0,
      bizUserForm: { remark: "" },

      //-----修改手机号
      isShowChangeMobileDialog:false,//控制修改手机号弹窗
      changeMobileForm: {
        mobile: "",
        smsCode: ""
      },
      wDisabled: false,
      sendText: "发送验证码",
      sendTimer: null,
      sendtime: 60,
      interMobileCodeOptions: [],
      supportInterMobile:0,
      interCode:"",

      //-----显示调整会员等级窗口
      changeCardForm: { remark: "", memberCardConfigId: "" },
      isShowChangeCardDialog: false,
      memberCards: [],
      isOpenGradeComment:false,//升降级自定义备注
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

      //-----编辑用户资料
      isShowEditUserDialog: false,
      userDialogProfile: {},
      userRemarkList: [],
      userRemarkSettingList: [],

      memberPools: [],
      bonusPools: [],
      memberbonusPools: [],
      searchType:1, //1会员查询2注销日志查询
      refreshKey:1,
      searchData: {
        memberSearchType: 1,
        memberSearchKey: "",
        logoffSearchType: 1,
        logoffSearchKey: ""
      },
      enums: {},
      form: {},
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
      changeCardRules: {
        memberCardConfigId: [{ required: true, message: "请选择调整等级", trigger: "foucus" }]
      },
      editUserInfoFormrules: {},

      msdConfig:{
          visibleFieldsList:[],
          sensitiveFieldsList:[],
          canViewConsume:false,
          operateList:[],
          jumpList:[],
          customJumpList:[]
      },
      hasUser:false,
      userObj: {
        userId:0,
        nickName:"",
        mobile:"",
        avatar:"",
        dataSource:"",
        originSystem:"",
        projectName:"",
        createTime:"",
        bizStatus:0,
        bonusPoolId:0,
      },
      userInfoObj: {
        isShowMore: false,
        tpArr: []
      },
      memberObj: {
        memberId:0,
        memberPoolId:0,
        cardNo:"",
        bizStatus:0,
        title:"",
      },
      oprationObj: {
        isShowMore: false,
        lfArr: [
          { name: "录入消费积分", value: "", type: "primary",url:"https://baidu.com/",towhere:1,isOpJump:false },
        ]
      },
      clearPointObj:{
        hasValue:false,
        clearBonus:0,
        clearTime:""
      },
      bizStatus,
      dataSource,
      originSystem,
      resultHandleV2,
      hobbyList,
      focusInfoList,
      acceptInfoTypeList,
      shoppingInterestList,
      activeInterestList,
    };
  },
  computed: {
    ...mapGetters(["groupId", "projectId"])
  },
  created() {},
  mounted() {
    this.form.id = this.$route.query.id;

    this.memberSearchHandle();

    this.isHasOp= this.checkPermission('MemberServiceDeskOp');

  },
  methods: {
    clearHandle() {
      this.searchData.memberSearchType = 1;
      this.searchData.memberSearchKey = "";
      this.searchData.logoffSearchType = 1;
      this.searchData.logoffSearchKey = "";
      this.hasUser=false
      this.searchType=0;
    },
   
    memberSearchHandle(){
      if(this.searchLoading){
        return;
      }
      

      this.searchType=1;
      this.searchLoading=true;
      let type=this.searchData.memberSearchType;
      let key=this.searchData.memberSearchKey;

      let { projectId, groupId } = this,
        data = {
          groupId,
          projectId,
          type:type,
          key:key
        };

      memberSearchMsd(data).then(res => {
          this.searchLoading=false;
          if (res && res.bizCode == 1) {
            //配置
            this.msdConfig=res.data.config;
            this.msdConfig.canViewConsume=res.data.config.canViewConsume==1?true:false;

            this.oprationObj.lfArr=[];
            this.oprationObj.lfArr.push({
                  name: "录入消费积分",
                  value: "",
                  type: "",
                  url: "",
                  towhere:1,
                  isOpJump:this.msdConfig.jumpList.includes(1)?true:false
            });
            if (res.data.config != null && res.data.config.customJumpList!=null && res.data.config.customJumpList.length > 0) {
              res.data.config.customJumpList.forEach(item => {
                this.oprationObj.lfArr.push({
                  name: item.name,
                  value: "",
                  type: "",
                  url: item.url,
                  towhere:-1,
                  isOpJump:true
                });
              });
            }

           
            if(res.data.user==null || res.data.member==null){
                 this.hasUser=false;
                 return;
            }
             this.hasUser=true;

            //用户信息
            if(res.data.user!=null){
              this.userObj.userId=res.data.user.id;
              this.userObj.nickName=res.data.user.nickName;
              this.userObj.mobile=res.data.user.mobile;
              this.userObj.avatar=res.data.user.avatar;
              this.userObj.dataSource=res.data.user.dataSource;
              this.userObj.originSystem=res.data.user.originSystem;
              this.userObj.projectName=res.data.user.projectName;
              this.userObj.createTime=res.data.user.createTime;
              this.userObj.bizStatus=res.data.user.bizStatus;
              this.$store.dispatch("user/setUserId", res.data.user.id);
            }

            //用户资料
            this.userInfoObj.tpArr=res.data.userInfoList;

            //会员信息
            if(res.data.member!=null){
              this.memberObj.memberId=res.data.member.id;
              this.memberObj.memberPoolId=res.data.member.memberPoolId;
              this.memberObj.bizStatus=res.data.member.bizStatus;
              this.memberObj.cardNo=res.data.member.cardNo;
              this.memberObj.title=res.data.member.title;
              this.$store.dispatch("user/setMemberId", res.data.member.id);
            }

            //刷新页面
            this.firstTableType="infoone";
            this.secondTableType="infoone";
            this.refreshKey+=1;

          } else {
            this.searchLoading=false;
            this.hasUser=false;
          }
        })
        .catch(err => {
          this.searchLoading=false;
          this.hasUser=false;
        });
    },
    logoffSearchHandle(){
        if (this.searchData.logoffSearchKey=== null || this.searchData.logoffSearchKey.trim()=== '') {
          // do something
          this.searchType=1;
           this.hasUser=false;
            return;
        }
        this.searchType=2;
        this.refreshKey+=1;
    },
    openInNewWindow(url,towhere) {
      //1.消费积分 2. 调整积分 3. 自定义路径url
      if(towhere==1){
         window.open(window.MallcooApi.host + `/point/serviceinput?groupId=${this.groupId}&projectId=${this.projectId}&msd=true&account=${
                        this.memberObj.cardNo || this.userObj.mobile
                      }`, '_blank');
      }
      else if(towhere==2)
      {
        window.open(window.MallcooApi.host +  `/point/changepoint?groupId=${this.groupId}&projectId=${this.projectId}&msd=true&account=${
                        this.memberObj.cardNo || this.userObj.mobile
                      }`, '_blank');
      }
      else if(towhere==-1)
      {
        window.open(url, '_blank');
      }
      
    },
    // 冻结和恢复会员弹框
    bizMemberHandle(member_bizType) {
      this.isShowMemberBizDialog = true;
      this.member_bizType = member_bizType;

      if (member_bizType == 2) {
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
    // 冻结和恢复会员
    bizMemberConfirm() {
      let { member_bizType } = this,
        { memberId: id } =  this.memberObj,
        { memberPoolId } = this.memberObj,
        { userId } = this.userObj,
        url = "/member/disable",
        message = "冻结成功",
        { remark } = this.bizMemberForm,
        data = { id: Number(id), remark };
      memberPoolId = Number(memberPoolId);

      if (member_bizType == 2) {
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
              this.isShowMemberBizDialog = false;
              this.bizMemberForm.remark = "";
              this.memberObj.bizStatus = member_bizType == 1 ? 2 : 1;
              this.refreshKey+=1;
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
    // 冻结和恢复用户弹框
    bizUserHandle(user_bizType) {
      this.isShowUserBizDialog = true;
      this.user_bizType = user_bizType;

      if (user_bizType == 2) {
        this.bizTitle = "恢复用户";
        this.bizTip = "用户恢复后后，用户生效中会员卡可正常使用！";
        this.bizLabel = "恢复备注:";
      } else {
        this.bizTitle = "冻结用户";
        this.bizTip = "冻结用户后，用户会员卡不可使用，并且用户也无法重新开卡！";
        this.bizLabel = "冻结备注:";
      }
    },
    // 冻结和恢复用户
    bizUserConfirm() {
      let { user_bizType } = this,
        { userId } = this.userObj,
        url = "/user/disable",
        message = "冻结成功",
        { remark } = this.bizUserForm;
      if (user_bizType == 2) {
        url = "/user/enable";
        message = "恢复成功";
      }
      bizUser({ userId, remark }, url).then(res => {
        const { bizCode, msg } = res || {};
        if (bizCode == 1) {
          this.$message({
            message,
            duration: 2000,
            type: "success",
            onClose: () => {
              this.isShowUserBizDialog = false;
              this.bizUserForm.remark = "";

              this.userObj.bizStatus = user_bizType == 1 ? 2 : 1;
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
    
  //显示手机号修改弹窗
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
    mobileBlurHandle() {
      this.$refs.mobileform.validateField("mobile", valid => {
        if (valid) {
          return false;
        }
      });
    },
    // 修改手机号
    updateMobileHandle() {
      const { userId } = this.userObj,
        data = { ...this.changeMobileForm, userId };

      //如果开启了国际手机号，那么就需要处理国际区号-手机号
      if(this.supportInterMobile===1 && this.interCode!="" && this.interCode!=="86"){
            data.mobile=this.interCode+"-"+data.mobile;
        }

      this.$refs.mobileform.validate((valid, error) => {
        if (!valid) {
          return false;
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
                this.userObj.mobile = data.mobile;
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

    //显示调整会员等级弹窗
    showChangeCardDialog()
    {
      this.isShowChangeCardDialog=true;

      //获取会员池下的的会员等级配置
      this.getMemberCardConfig();

      //获取升降级备注配置
      this.getGradeCommentConfig();

    },
    //获取升降级备注配置
    getGradeCommentConfig() {
      getMemberBasicSet({ memberPoolId:  this.memberObj.memberPoolId }).then(res => {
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
        memberPoolId:  this.memberObj.memberPoolId,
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
      const { memberId: id } = this.memberObj,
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
                this.memberObj.title = arr[0].title;
                this.changeCardForm = {};
                this.refreshKey+=1;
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
      const { memberPoolId: businessPoolId } = this.memberObj;
      getMemberCardConfig({ businessPoolId }).then(res => {
        let { data } = res;
        data = data.filter(item => {
          return item.bizStatus == 1;
        });
        this.memberCards = data;
      });
    },

    editUserAction() {
      const { userId } = this.userObj;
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

            this.editUserInfoFormrules[item.codeName] = rules;
          } else {
          }
        }
      });
    },
    editUserHandle() {
      let formdata = this.$refs.editUser.getData(),
        { groupId, projectId } = this,
        { userId } = this.userObj,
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
                
                // 更新后重新调用会员查询接口
                this.memberSearchHandle();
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
  credentialsChange(val) {
      // 当输入的是身份证时
      // if (this.form.credentialsType == 1) {
      //   this.form.remark1 = val.substring(12, 18);
      // }
    },

    
  },
};
</script>

<style lang="scss" scoped>
.set-main {
  ::v-deep .el-form-item__content {
    width: 580px !important;
    max-width: 580px;
  }
  ::v-deep .el-button--large {
    width: 100px !important;
    height: 95px;
  }
  .inner-flex-box {
    display: flex;
    width: 100%;
    .em {
      margin: 0 12px;
    }
    .with-after {
      flex: 1;
      margin-left: 10px;
    }
  }
  .clear-div {
    // float: inline-end;
    display: flex;
    //width: 100px;
    margin-top: -50px;
  }
}
.pg_result {
  width: 100%;
  display: flex;
  .res_user {
    width: 25%;
    padding: 0 12px 24px;
    border-right: 1px solid #eee;
    &_tp {
      padding-bottom: 12px;
      border-bottom: 1px solid #eee;
      margin-bottom: 12px;
    }
    &_avator {
      width: 80px;
      height: 80px;
      border-radius: 40px;
    }
    &_btm {
      &_tit {
        padding: 12px 0 6px;
        display: flex;
      }
    }
    &_item {
      padding: 12px 0 6px;
      display: flex;
      justify-content: space-between;
      align-items: center;
    }
  }
  .res_op {
    padding: 1px 1px 1px 12px;
    width: 70%;
    &_tit {
      margin: 6px 0;
    }
    &_btns {
      display: flex;
      justify-content: space-between;
      margin-bottom: 24px;
      &_item {
        padding: 10px 10px 0;
        border: 1px solid #eee;
        &_col {
          margin-bottom: 10px;
        }
        &:first-child {
          margin-right: 12px;
        }
      }
    }
  }
  .res_user_item{
    padding: 6px 0 3px;
  }
}
.item_showmore {
  //background: #eee;
  text-align: center;
}
.dis_column {
  display: flex;
  flex-direction: column;
}
// ::v-deep .el-form-item--mini.el-form-item,
// .el-form-item--small.el-form-item {
//   margin-bottom: 6px;
// }
::v-deep.custom-select {
  .el-input--small,
  .el-input__inner,
  .el-select--small{
     width: 150px !important; /* 例如，设置为150像素 */
  }
}
::v-deep .custom-select.el-form-item--small {
    margin-bottom: 18px !important;
}

.search-form .el-form-item {
  margin-bottom: 6px;
}
.pg-search-box{
  padding-top: 2px !important;
}
.pg-box{
  margin: 0px !important;
}
.pg-con-box{
  margin-bottom: 0px !important;
  margin-top: 8px  !important;
}
.res_op_btns {
  margin-bottom: 5px !important;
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
</style>
