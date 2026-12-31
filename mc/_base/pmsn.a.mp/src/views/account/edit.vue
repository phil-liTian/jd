<template>
  <div class="app-container">
    <div class="mg-main mg-box">
      <page-head :name="$route.meta.title" :link="-1" />
      <input type="text" name="name" style="position: absolute; z-index: -1" />
      <input
        type="password"
        name="password"
        style="position: absolute; z-index: -1"
      />
      <div class="inner-box">
        <el-form
          ref="formData"
          :model="formData"
          :rules="rules"
          label-width="160px"
          size="large"
        >
          <div class="secondlevel-title mg-b-20">
            <strong>基础信息</strong>
          </div>
          <el-row>
            <el-col :span="12">
              <el-form-item prop="name" label="账号">
                <el-input
                  v-model="formData.name"
                  size="small"
                  :disabled="isedit"
                  placeholder="账号区分大小写"
                  auto-complete="off"
                />
              </el-form-item>
            </el-col>
            <el-col :span="12">
              <el-form-item prop="nickName" label="昵称">
                <el-input
                  v-model="formData.nickName"
                  size="small"
                  placeholder="请输入"
                  auto-complete="off"
                />
              </el-form-item>
            </el-col>
          </el-row>
          <el-row v-if="formData.id > 0">
            <el-form-item label="是否修改密码">
              <el-switch
                v-model="modifyPassword"
                active-color="#13ce66"
                inactive-color="#E4E7ED"
                @change="
                  formData.password = formData.rePassword = '';
                  showPasswordRule = modifyPassword;
                "
              >
              </el-switch>
              <el-button v-if="modifyPassword" type="text" @click="complexPsw"
                >生成随机密码并复制</el-button
              >
            </el-form-item>
          </el-row>

          <el-row v-if="formData.id == 0 || modifyPassword">
            <el-col :span="12">
              <el-form-item prop="password" label="密码">
                <el-input
                  v-model="formData.password"
                  size="small"
                  placeholder="请输入密码"
                  :type="isShowpwd ? 'text' : 'password'"
                  auto-complete="new-password"
                  ><svg-icon
                    slot="suffix"
                    :icon-class="isShowpwd ? 'eye-open' : 'eye'"
                    @click="showpsw(1)"
                /></el-input>
                <el-button
                  v-if="formData.id <= 0"
                  type="text"
                  @click="complexPsw"
                  >生成随机密码并复制</el-button
                >
              </el-form-item>
            </el-col>
            <el-col :span="12">
              <el-form-item prop="rePassword" label="确认密码">
                <el-input
                  v-model="formData.rePassword"
                  size="small"
                  placeholder="请输入密码"
                  :type="isShowRepwd ? 'text' : 'password'"
                  auto-complete="new-password"
                  ><svg-icon
                    slot="suffix"
                    :icon-class="isShowRepwd ? 'eye-open' : 'eye'"
                    @click="showpsw(2)"
                /></el-input>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row v-if="showPasswordRule">
            <el-col :span="24">
              <el-form-item>
                <div
                  style="
                    background-color: #eee;
                    color: #707979;
                    font-size: 13px;
                    line-height: 20px;
                    padding: 10px;
                    margin-top: 10px;
                  "
                >
                  密码规则<br />
                  1、修改密码不能与之前五次密码重复;<br />
                  2、密码长度必须不少于8位，不多于32位，且不能包含空格;<br />
                  3、密码必须是同时包含大写字母(A-Z)、小写字母(a-z)、数字(0-9)和特殊符号(!@#$%^&*()_\-+=<>.?:)等四种字符的组合;<br />
                  4、不能使用您的用户名作为密码的全部或一部分;<br />
                  5、密码中不能包含mallcoo、mall等有特殊意义的字符串;<br />
                  6、密码中不能包含111、123、aaa、abc、qwe等带有明显规律的字符串;
                </div>
              </el-form-item>
            </el-col>
          </el-row>
          <el-row>
            <el-col :span="12">
              <el-form-item prop="realName" label="真实姓名">
                <el-input
                  v-model="formData.realName"
                  size="small"
                  placeholder="请输入"
                  auto-complete="off"
                />
              </el-form-item>
            </el-col>
            <el-col :span="12">
              <el-form-item prop="mobile" label="手机">
                <el-input
                  v-model="formData.mobile"
                  size="small"
                  placeholder="请输入"
                  auto-complete="off"
                />
              </el-form-item>
            </el-col>
          </el-row>
          <el-row>
            <el-col :span="12">
              <el-form-item prop="company" label="公司/单位">
                <el-input
                  v-model="formData.company"
                  size="small"
                  placeholder="请输入"
                  auto-complete="off"
                />
              </el-form-item>
            </el-col>
            <el-col :span="12">
              <el-form-item prop="email" label="邮箱">
                <el-input
                  v-model="formData.email"
                  size="small"
                  placeholder="请输入"
                  auto-complete="off"
                />
              </el-form-item>
            </el-col>
          </el-row>
          <el-row>
            <el-col :span="12">
              <el-form-item prop="userType" label="用户类型">
                <el-select
                  v-model="formData.userType"
                  size="small"
                  placeholder="请选择"
                  style="width: 100%"
                  @change="userTypeChange"
                >
                  <el-option
                    v-for="item in userTypes"
                    :key="item.code"
                    :value="item.code"
                    :label="item.desc"
                    >{{ item.desc }}</el-option
                  >
                </el-select>
              </el-form-item>
            </el-col>
            <el-col :span="12">
              <el-form-item prop="payType" label="用户付费类型">
                <el-select
                  v-model="formData.payType"
                  size="small"
                  placeholder="请选择"
                  style="width: 100%"
                  disabled
                >
                  <el-option :value="0" label="未支付" />
                  <el-option :value="1" label="已支付" />
                  <el-option :value="2" label="免费" />
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>
          <!--内部用户无需选择组织-->
          <div v-if="formData.userType > 1" class="secondlevel-title mg-b-20">
            <strong>所属组织</strong>
          </div>
          <el-row>
            <!--集团云运营用户提供组织选择器-->
            <el-col
              :span="12"
              v-if="formData.userType === 6 || formData.userType === 8"
            >
              <el-form-item prop="organizeIds" label="选择组织：">
                <projectSetting
                  :org-id-list="formData.orgIdList"
                  :mall-id-list="formData.mallIdList"
                  :user-type="formData.userType"
                  @saveOrgSelect="saveOrgSelect"
                />
                <!-- <orgselect
                  :user-org-ids="formData.orgIdList"
                  :user-project-ids="formData.mallIdList"
                  @saveOrgSelect="saveOrgSelect"
                />-->
              </el-form-item>
            </el-col>
            <el-col :span="12" v-if="formData.userType === 2">
              <el-form-item prop="organizeIds" label="CDP组织：">
                <el-select
                  v-model="formData.cdpMallIdList"
                  multiple
                  placeholder="请选择"
                  style="width: 100%;"
                >
                  <el-option
                    v-for="item in mallOption"
                    :key="item.id"
                    :label="item.name"
                    :value="item.id">
                  </el-option>
                </el-select>
              </el-form-item>
            </el-col>
            <!-- cdp -->
            <el-col
              :span="12"
              v-if="formData.userType === 6 || formData.userType === 8"
            >
              <el-form-item prop="organizeIds" label="选择CDP组织：">
                <projectSettingCdp
                  :org-id-list="formData.cdpOrgIdList"
                  :mall-id-list="formData.cdpMallIdList"
                  :user-type="formData.userType"
                  @saveOrgSelect="saveOrgSelectCdp"
                />
              </el-form-item>
            </el-col>
            <!--单项目、多项目用户提供项目选择器-->
            <el-col
              :span="12"
              v-if="
                formData.userType === 2 ||
                  formData.userType === 3 ||
                  formData.userType === 4 ||
                  formData.userType === 5
              "
            >
              <el-form-item prop="mallIdList" label="选择项目：">
                <el-select
                  v-model="formData.mallIdList"
                  multiple
                  size="small"
                  placeholder="请选择"
                  clearable
                  filterable
                  style="width: 100%"
                  @change="mallSelectChange"
                >
                  <el-option
                    v-for="item in malls"
                    :key="item.id"
                    :label="'[' + item.id + ']' + item.name"
                    :value="item.id"
                  />
                </el-select>
              </el-form-item>
            </el-col>
            <!--单商户、多商户用户提供店铺选择框-->
            <el-col
              :span="12"
              v-if="formData.userType === 3 || formData.userType === 5"
            >
              <el-form-item prop="shopIdList" label="选择店铺">
                <el-select
                  v-model="formData.shopIdList"
                  multiple
                  size="small"
                  placeholder="请选择"
                  clearable
                  filterable
                  style="width: 100%"
                  @change="shopSelectChange"
                >
                  <el-option
                    v-for="item in shops"
                    :key="item.id"
                    :label="'[' + item.id + ']' + item.name"
                    :value="item.id"
                  />
                </el-select>
              </el-form-item>
            </el-col>
          </el-row>
          <div v-if="roleList !== null" class="secondlevel-title mg-b-10">
            <strong>权限配置</strong>
          </div>
          <el-form-item prop="roleIdList" />
          <div class="inner-table-box pd-l-80">
            <el-tabs v-model="roleConfig">
              <el-tab-pane label="角色配置" name="first">
                <el-collapse v-model="activeNames">
                  <el-collapse-item
                    v-if="
                      roleList &&
                        roleList.currencyRole &&
                        roleList.currencyRole.length > 0
                    "
                    class="tab-main"
                    title="通用角色"
                    name="通用角色"
                  >
                    <div class="tab-body">
                      <div
                        v-for="role in roleList.currencyRole"
                        :key="role.id"
                        class="tab-item item-tags"
                        :class="{ active: role.check, grey: !role.enable }"
                        @click="clickRole(role)"
                      >
                        <el-tooltip
                          :disabled="role.desc === null || role.desc === ''"
                          class="item"
                          effect="dark"
                          :content="role.desc"
                          placement="top"
                        >
                          <div class="span">
                            <span>{{ role.name }}</span>
                          </div>
                        </el-tooltip>
                      </div>
                    </div>
                  </el-collapse-item>
                </el-collapse>
                <el-collapse v-model="activeNames">
                  <el-collapse-item
                    v-for="(groupRole, key) in roleList.mallGroupRole"
                    :key="key"
                    class="tab-main"
                    :title="'集团角色：' + key"
                    :name="'集团角色：' + key"
                  >
                    <div class="tab-body">
                      <div
                        v-for="role in groupRole"
                        :key="role.id"
                        class="tab-item item-tags"
                        :class="{ active: role.check, grey: !role.enable }"
                        @click="clickRole(role)"
                      >
                        <el-tooltip
                          :disabled="role.desc === null || role.desc === ''"
                          class="item"
                          effect="dark"
                          :content="role.desc"
                          placement="top"
                        >
                          <div class="span">
                            <span>{{ role.name }}</span>
                          </div>
                        </el-tooltip>
                      </div>
                    </div>
                  </el-collapse-item>
                </el-collapse>
                <el-collapse v-model="activeNames">
                  <el-collapse-item
                    v-for="(mallRole, key) in roleList.mallRole"
                    :key="key"
                    class="tab-main"
                    :title="'项目角色：' + key"
                    :name="'项目角色：' + key"
                  >
                    <div class="tab-body">
                      <div
                        v-for="role in mallRole"
                        :key="role.id"
                        class="tab-item item-tags"
                        :class="{ active: role.check, grey: !role.enable }"
                        @click="clickRole(role)"
                      >
                        <el-tooltip
                          :disabled="role.desc === null || role.desc === ''"
                          class="item"
                          effect="dark"
                          :content="role.desc"
                          placement="top"
                        >
                          <div class="span">
                            <span>{{ role.name }}</span>
                          </div>
                        </el-tooltip>
                      </div>
                    </div>
                  </el-collapse-item>
                </el-collapse>
              </el-tab-pane>
              <el-tab-pane label="数据权限配置" name="second">
                <el-form-item label="数据内容控制">
                  <el-switch v-model="formData.isDataControl" />
                </el-form-item>
                <el-form-item
                  v-show="formData.isDataControl"
                  label="数据控制范围"
                  prop="dataControlList"
                >
                  <div class="check-g-box">
                    <div
                      v-for="(item, index) in DataControlList"
                      :key="index"
                      class="check-i"
                    >
                      <el-checkbox
                        v-model="item.checked"
                        @change="handleCheckAllChange($event, index)"
                        >{{ item.name }}</el-checkbox
                      >
                      <el-checkbox-group
                        v-model="item.checkValues"
                        @change="handleChecChildChange($event, index)"
                      >
                        <el-checkbox
                          v-for="(_item, _index) in item.children"
                          :key="_index"
                          :label="_item.code"
                          >{{ _item.name }}</el-checkbox
                        >
                      </el-checkbox-group>
                    </div>
                  </div>
                </el-form-item>
                <el-form-item
                  v-show="formData.isDataControl"
                  label="数据控制方式"
                  prop="isDataControl"
                >
                  <div style="width: 200%">
                    <el-checkbox v-model="formData.isControlQuery"
                      >限制数据查看</el-checkbox
                    >
                    <el-checkbox v-model="formData.isControlExport"
                      >限制数据导出</el-checkbox
                    >
                  </div>
                </el-form-item>
                <el-form-item
                  v-show="formData.isDataControl"
                  label="数据控制时间"
                  prop="dataControlByMonth"
                >
                  <div style="width: 200%">
                    <el-input
                      v-model="formData.dataControlByMonth"
                      type="number"
                      style="width: 100px"
                      size="small"
                      placeholder="请输入"
                      min="1"
                    />
                    月内数据<span style="color: red">可查看或导出</span
                    >，超过时间后限制导出和查看
                  </div>
                </el-form-item>
                <el-divider />
                <el-form-item label="隐私字段控制">
                  <el-switch v-model="formData.isSensitiveFieldControl" />
                </el-form-item>
                <el-form-item
                  v-show="formData.isSensitiveFieldControl"
                  label="隐私字段设置"
                  prop="sensitiveFieldList"
                >
                  <div
                    class="tab-body"
                    style="width: 500%; height: 50px; padding: 5px"
                  >
                    <div
                      v-for="field in SensitiveFieldList"
                      :key="field.code"
                      class="tab-item item-tags"
                      :class="{ active: field.checked }"
                      @click="field.checked = !field.checked"
                    >
                      <div class="span">
                        <span>{{ field.name }}</span>
                      </div>
                    </div>
                  </div>
                </el-form-item>
                <el-form-item
                  v-show="formData.isSensitiveFieldControl"
                  label="字段脱敏范围"
                  prop="isSensitiveFieldControl"
                >
                  <div style="width: 200%">
                    <el-checkbox v-model="formData.isSensitiveFieldQuery"
                      >列表查看脱敏</el-checkbox
                    >
                    <el-checkbox v-model="formData.isSensitiveFieldExport"
                      >数据导出脱敏</el-checkbox
                    >
                  </div>
                </el-form-item>
              </el-tab-pane>
            </el-tabs>

            <div class="btns">
              <el-button
                type="primary"
                size="large"
                :disabled="submit"
                @click="save()"
                >确认</el-button
              >
              <el-button size="large" @click="reset()">重置</el-button>
            </div>
          </div>
        </el-form>
      </div>
    </div>
  </div>
</template>

<script>
import {
  getUserApi,
  getMallApi,
  getShopApi,
  getUserTypesApi,
  loaddingRoleApi,
  addApi,
  updateApi,
} from "@/api/account/edit";
import { getPasswordKey } from "@/api/account/account";
import { activateAccountApi } from "@/api/thirdUser/thirdUser";
import { encryptDes, decryptDes } from "@/utils/des";
import projectSetting from "./components/projectSetting";
import projectSettingCdp from "./components/projectSettingCdp";
const PwdRegex = /^(?=.*[0-9].*)(?=.*[A-Z].*)(?=.*[a-z].*)(?=.*[`~!@#$%^&*()_\-+=<>.?:"{}].*)/;
export default {
  components: { projectSetting,projectSettingCdp },
  data() {
    const validatePass = (rule, value, callback) => {
      if (!value) {
        // Message.closeAll();
        // Message({
        //   message: "新密码不能为空",
        //   type: "error",
        //   duration: 2 * 1000,
        // });
        callback(new Error("新密码不能为空"));
      } else if (value.length < 8) {
        // Message.closeAll();
        // Message({
        //   message: "新密码不能少于8位",
        //   type: "error",
        //   duration: 2 * 1000,
        // });
        callback(new Error("新密码不能少于8位"));
      } else if (value.length > 32) {
        // Message.closeAll();
        // Message({
        //   message: "新密码不能大于32位",
        //   type: "error",
        //   duration: 2 * 1000,
        // });
        callback(new Error("新密码不能大于32位"));
      } else if (this.spacePassword(value)) {
        // Message.closeAll();
        // Message({
        //   message: "密码不能包含空格",
        //   type: "error",
        //   duration: 2 * 1000,
        // });
        callback(new Error("密码不能包含空格"));
      } else if (this.namePassword(value)) {
        // Message.closeAll();
        // Message({
        //   message: "不能使用您的用户名作为密码的全部或一部分",
        //   type: "error",
        //   duration: 2 * 1000,
        // });
        callback(new Error("不能使用您的用户名作为密码的全部或一部分"));
      } else if (!PwdRegex.test(value)) {
        // Message.closeAll();
        // Message({
        //   message:
        //     "密码必须是同时包含大写字母(A-Z)、小写字母(a-z)、数字(0-9)和特殊符号(!@#$%^&*()_-+=<>.?:)等四种字符的组合",
        //   type: "error",
        //   duration: 2 * 1000,
        // });
        callback(
          new Error(
            "密码必须是同时包含大写字母(A-Z)、小写字母(a-z)、数字(0-9)和特殊符号(!@#$%^&*()_-+=<>.?:)等四种字符的组合"
          )
        );
      } else if (this.successivePassword(value)) {
        // Message.closeAll();
        // Message({
        //   message: "密码中不能包含123、qwe等带有明显规律的字符串",
        //   type: "error",
        //   duration: 2 * 1000,
        // });
        callback(
          new Error(
            "密码中不能包含111、123、aaa、abc、qwe等带有明显规律的字符串"
          )
        );
      } else if (this.keyPassword(value)) {
        // Message.closeAll();
        // Message({
        //   message: "密码中不能包含mallcoo、mall等有特殊意义的字符串",
        //   type: "error",
        //   duration: 2 * 1000,
        // });
        callback(new Error("密码中不能包含mallcoo、mall等有特殊意义的字符串"));
      } else if (this.repeatPassword(value)) {
        // Message.closeAll();
        // Message({
        //   message: "修改密码不能与之前五次密码重复",
        //   type: "error",
        //   duration: 2 * 1000,
        // });
        callback(new Error("修改密码不能与之前五次密码重复"));
      } else {
        callback();
      }
    };
    const validatePass2 = (rule, value, callback) => {
      if (!value) {
        // Message.closeAll();
        // Message({
        //   message: "确认密码不能为空",
        //   type: "error",
        //   duration: 2 * 1000,
        // });
        callback(new Error("确认密码不能为空"));
      } else if (value !== this.formData.password) {
        // Message.closeAll();
        // Message({
        //   message: "两次密码必须相同",
        //   type: "error",
        //   duration: 2 * 1000,
        // });
        callback(new Error("两次密码必须相同"));
      } else {
        callback();
      }
    };
    return {
      roleConfig: "first",
      modifyPassword: false,
      formData: {
        id: 0,
        name: "",
        realName: "",
        nickName: "",
        password: "",
        rePassword: "",
        trueName: "",
        mobile: "",
        company: "",
        email: "",
        userType: "",
        payType: 0,
        groupIdList: [],
        orgIdList: [],
        mallIdList: [],
        shopIdList: [],
        roleIdList: [],
        organizeIds: [],
        orgName: "",
        isDataControl: false,
        isControlQuery: false,
        isControlExport: false,
        dataControlList: [],
        dataControlByMonth: null,
        isSensitiveFieldControl: true,
        sensitiveFieldList: [],
        isSensitiveFieldQuery: true,
        isSensitiveFieldExport: true,
        cdpMallIdList: [],
        cdpOrgIdList:[],
        cdpOrganizeIds:[],
        cdpOrgName:'',
        thirdPartyUserId: null,
      },
      rules: {
        name: [{ required: true, trigger: "change", message: "请输入账号" }],
        password: [
          { required: true, trigger: "change", message: "请输入密码" },
          { validator: validatePass, trigger: "change" },
        ],
        rePassword: [
          { required: true, trigger: "change", message: "请输入密码" },
          { validator: validatePass2, trigger: "change" },
        ],
        mobile: [
          { required: true, trigger: "change", message: "请输入手机" },
          {
            pattern: /^[0-9]{11}$/,
            trigger: "change",
            message: "请输入正确的手机",
          },
        ],
        email: [
          { trigger: "change", message: "请输入邮箱" },
          { type: "email", trigger: "change", message: "请输入正确的邮箱" },
        ],
        userType: [
          { required: true, trigger: "change", message: "请选择用户类型" },
        ],
        orgIdList: [
          { required: true, trigger: "change", message: "请选择组织" },
        ],
        organizeIds: [
          {
            validator: (rule, value, callback) => {
              if (
                !this.formData.orgIdList.length &&
                !this.formData.mallIdList
              ) {
                callback(new Error("请选择组织"));
              }
              callback();
            },
          },
        ],
        mallIdList: [
          { required: true, trigger: "change", message: "请选择项目" },
        ],
        shopIdList: [
          { required: true, trigger: "change", message: "请选择店铺" },
        ],
        roleIdList: [
          { required: true, trigger: "change", message: "请选择角色" },
        ],
        dataControlList: [
          {
            required: true,
            trigger: "blur",
            validator: (rule, value, callback) => {
              if (
                this.formData.isDataControl &&
                (this.formData.dataControlList === null ||
                  this.formData.dataControlList.length === 0)
              ) {
                callback(new Error("请选择数据控制范围"));
              }
              callback();
            },
          },
        ],
        isDataControl: [
          {
            required: true,
            trigger: "change",
            validator: (rule, value, callback) => {
              if (
                this.formData.isDataControl &&
                !this.formData.isControlQuery &&
                !this.formData.isControlExport
              ) {
                callback(new Error("请选择数据控制方式"));
              }
              callback();
            },
          },
        ],
        dataControlByMonth: [
          {
            required: true,
            trigger: "change",
            validator: (rule, value, callback) => {
              const p = /^\+?[1-9][0-9]*$/; // 正整数
              if (
                this.formData.isDataControl &&
                (!(value > 0) || !p.test(value))
              ) {
                callback(new Error("请输入大于0的整数"));
              }
              callback();
            },
          },
        ],
        sensitiveFieldList: [
          {
            required: true,
            trigger: "blur",
            validator: (rule, value, callback) => {
              if (
                this.formData.isSensitiveFieldControl &&
                (this.formData.sensitiveFieldList === null ||
                  this.formData.sensitiveFieldList.length === 0)
              ) {
                callback(new Error("请选择隐私字段"));
              }
              callback();
            },
          },
        ],
        isSensitiveFieldControl: [
          {
            required: true,
            trigger: "change",
            validator: (rule, value, callback) => {
              if (
                this.formData.isSensitiveFieldControl &&
                !this.formData.isSensitiveFieldQuery &&
                !this.formData.isSensitiveFieldExport
              ) {
                callback(new Error("请选择字段脱敏范围"));
              }
              callback();
            },
          },
        ],
      },
      userTypes: [],
      malls: [],
      shops: [],
      roleList: { currencyRole: [], mallGroupRole: [], mallRole: [] },
      selectRoles: [],
      activeNames: [],
      title: "新增账号",
      iscopy: false,
      isedit: false,
      thirdActivateId: null,
      oldPassword: "",
      submit: false,
      SensitiveFieldList: [],
      DataControlList: [],
      passwordKeys: ["mall"],
      showPasswordRule: true,
      successiveStr: [
        "qwe",
        "wer",
        "ert",
        "rty",
        "tyu",
        "yui",
        "uio",
        "iop",
        "ewq",
        "rew",
        "tre",
        "ytr",
        "uyt",
        "iuy",
        "oui",
        "poi",
        "asd",
        "sdf",
        "dfg",
        "fgh",
        "ghj",
        "hjk",
        "jkl",
        "dsa",
        "fds",
        "gfd",
        "hgf",
        "jhg",
        "kjh",
        "lkj",
        "zxc",
        "xcv",
        "cvb",
        "vbn",
        "bnm",
        "cxz",
        "vcx",
        "bvc",
        "nbv",
        "mnb",
        "qaz",
        "wsx",
        "edc",
        "rfv",
        "tgb",
        "yhn",
        "ujm",
        "zaq",
        "xsw",
        "cde",
        "vfr",
        "bgt",
        "nhy",
        "mju",
        "zse",
        "xdr",
        "cft",
        "vgy",
        "bhu",
        "nji",
        "mko",
        "esz",
        "rdx",
        "tfc",
        "ygv",
        "uhb",
        "ijn",
        "okm",
      ],
      isShowpwd: false,
      isShowRepwd: false,
      mallOption:[]
    };
  },
  async created() {
    if (this.$store.getters.userType === 3) {
      this.$router.push({
        name: "noauth",
      });
    }
    var userId = window.localStorage.getItem("_user_id");
    if (userId && userId > 0) {
      this.formData.id = userId;
    }
    window.localStorage.removeItem("_user_id");
    var userName = window.localStorage.getItem("_user_name");
    if (userName) {
      this.formData.name = userName;
    }
    window.localStorage.removeItem("_user_name");
    // 第三方账号激活：预填 账号=工号、手机、真实姓名，保持新增模式
    var thirdActivateId = window.localStorage.getItem("_third_activate_id");
    if (thirdActivateId) {
      var thirdAccount = window.localStorage.getItem("_third_account");
      var thirdMobile = window.localStorage.getItem("_third_mobile");
      var thirdRealName = window.localStorage.getItem("_third_realName");
      if (thirdAccount) this.formData.name = thirdAccount;
      if (thirdMobile) this.formData.mobile = thirdMobile;
      if (thirdRealName) this.formData.realName = thirdRealName;
      this.thirdActivateId = thirdActivateId;
      // 由后端在新增账号成功后回写 ThirdPartyUser 已激活状态
      this.formData.thirdPartyUserId = Number(thirdActivateId);
      this.title = "激活账号";
    }
    window.localStorage.removeItem("_third_account");
    window.localStorage.removeItem("_third_mobile");
    window.localStorage.removeItem("_third_realName");
    window.localStorage.removeItem("_third_activate_id");
    await this.getUserTypes();
    await this.loadEditUser();
    await this.getShopList(true);
    await this.getMallList();
    await this.loaddingRole();
    await this.getSensitiveFieldList(this.formData.sensitiveFieldList);
    await this.getDataControlList(this.formData.dataControlList);
    await this.getPasswordKey();
    await this.getMALLCdp();
  },
  methods: {
    //获取项目CDP
    async getMALLCdp() {
      const params = {
        headers: {
          "Project-Type": "cdp",
        }
      }
      const { d } = await getMallApi(params);
      this.mallOption = d;
      console.log(this.mallOption,'mallOption')
    },
    // 重置
    reset() {
      if (this.formData.id > 0) {
        this.formData.userType = 0;
        this.loadEditUser();
      } else {
        Object.assign(this.formData, this.$options.data().formData);
      }
      this.loaddingRole();
    },
    async getPasswordKey() {
      await getPasswordKey().then((res) => {
        if (res.m == 1 && res.d && res.d.length) {
          this.passwordKeys = res.d;
        }
      });
    },
    // 加载编辑用户
    async loadEditUser() {
      if (this.formData.id > 0) {
        var user = {};
        this.iscopy = window.localStorage.getItem("iscopy") === "true";
        this.showPasswordRule = false;
        var req = {
          userId: this.formData.id,
          userName: this.formData.name,
        };
        await getUserApi(req).then((res) => {
          if (res.d) {
            user = res.d;
            if (this.iscopy) {
              this.title = "复制账号";
              window.localStorage.removeItem("iscopy");
            } else {
              this.isedit = true;
              this.title = "修改账号";
            }
          } else {
            return;
          }
        });
        console.log(user,'rrr')
        if (!this.iscopy) {
          this.formData.name = user.name;
          this.formData.realName = user.realName;
          this.formData.nickName = user.nickName;
          this.formData.password = user.password;
          this.formData.rePassword = user.password;
          this.formData.trueName = user.trueName;
          this.formData.mobile = user.mobile;
          this.formData.company = user.company;
          this.formData.email = user.email;
          this.formData.userType = user.userType;
        }
        this.formData.id = user.id;
        this.formData.roleIdList = user.roleIdList;
        this.formData.payType = user.payType;
        this.formData.groupIdList = user.groupIdList;
        this.formData.orgIdList = user.orgIdList;
        this.formData.mallIdList = user.mallIdList;
        this.formData.cdpMallIdList = user.cdpMallIdList; // cdp
        this.formData.cdpOrgIdList = user.cdpOrgIdList
        this.formData.cdpOrganizeIds = user.cdpOrganizeIds,
        this.formData.cdpOrgName = user.cdpOrgName
        this.formData.organizeIds = [
          ...(user.orgIdList || []),
          ...(user.mallIdList || []),
        ];
        this.formData.shopIdList = user.shopIdList;
        this.formData.orgName = user.orgName;
        this.oldPassword = user.password;
        if (user.dataPermission != null) {
          // 数据权限赋值
          this.formData.isDataControl = user.dataPermission.isDataControl;
          this.formData.isControlQuery = user.dataPermission.isControlQuery;
          this.formData.isControlExport = user.dataPermission.isControlExport;
          this.formData.dataControlList =
            user.dataPermission.dataControlList || [];
          this.formData.dataControlByMonth =
            user.dataPermission.dataControlByMonth;
          this.formData.isSensitiveFieldControl =
            user.dataPermission.isSensitiveFieldControl;
          this.formData.sensitiveFieldList =
            user.dataPermission.sensitiveFieldList || [];
          this.formData.isSensitiveFieldQuery =
            user.dataPermission.isSensitiveFieldQuery;
          this.formData.isSensitiveFieldExport =
            user.dataPermission.isSensitiveFieldExport;
        }
      }
    },
    // 加载用户类型
    async getUserTypes() {
      // this.userTypes = [
      //   {
      //     code: 3,
      //     desc: '商户账号',
      //   },
      // ]
      try {
        await getUserTypesApi().then((res) => {
          if (res.d) {
            this.userTypes = res.d;
          }
        });
      } catch (e) {
        this.userTypes = [];
      }
    },
    // 切换用户类型事件触发
    async userTypeChange() {
      this.formData.orgNames = "";
      this.formData.orgIdList = [];
      this.formData.mallIdList = [];
      this.formData.shopIdList = [];
      this.getShopList();
      this.getMallList();
      await this.loaddingRole();
    },
    // 店铺选择事件触发
    shopSelectChange() {
      if (this.formData.userType === 3 && this.formData.shopIdList.length > 1) {
        // 单商户用户 店铺限制单选
        this.formData.shopIdList = [this.formData.shopIdList[1]];
      }
    },
    // 加载商户
    async getShopList(create) {
      // 初始化商户选择组件
      this.shops = [];
      if (!create) {
        this.formData.shopIdList = [];
      }
      if (this.formData.userType !== 3 && this.formData.userType !== 5) {
        return;
      }
      if (this.formData.mallIdList.length === 0) {
        return;
      }
      try {
        await getShopApi({
          mallIds: this.formData.mallIdList,
        }).then((res) => {
          if (res.m === 1) {
            this.shops = res.d;
          }
        });
      } catch (e) {
        this.shops = [];
      }
    },
    // 加载商户
    async getMallList() {
      // 初始化商户选择组件
      this.malls = [];
      if (
        this.formData.userType === 1 ||
        this.formData.userType === 6 ||
        this.formData.userType === 8
      ) {
        return;
      }
      try {
        await getMallApi().then((res) => {
          if (res.m === 1) {
            this.malls = res.d;
          }
        });
      } catch (e) {
        this.malls = [];
      }
    },
    // 项目选择事件触发
    mallSelectChange() {
      if (
        (this.formData.userType === 2 ||
          this.formData.userType === 3 ||
          this.formData.userType === 5) &&
        this.formData.mallIdList.length > 1
      ) {
        // 单商户用户 店铺限制单选
        this.formData.mallIdList = [this.formData.mallIdList[1]];
      }
      this.getShopList();
      this.loaddingRole();
    },
    // 加载角色
    async loaddingRole() {
      try {
        loaddingRoleApi({
          mallIds: this.formData.mallIdList,
          editUserId: this.formData.id,
          copy: this.iscopy,
        }).then((res) => {
          if (res.m === 1) {
            this.roleList = res.d;
            this.activeNames = ["通用角色"];
            for (var key1 in res.d.mallGroupRole) {
              this.activeNames.push("集团角色：" + key1);
            }
            for (var key2 in res.d.mallRole) {
              this.activeNames.push("项目角色：" + key2);
            }
          }
        });
      } catch (e) {
        this.roleList = null;
      }
    },
    // 加载数据控制范围
    async getDataControlList(list) {
      // todo post api
      var data = [
        {
          name: "CRM系统",
          code: 100,
          checked: list.indexOf(100) > -1,
          children: [
            {
              name: "消费记录",
              code: 101,
              checked: list.indexOf(101) > -1,
            },
            {
              name: "积分记录",
              code: 102,
              checked: list.indexOf(102) > -1,
            },
          ],
        },
        {
          name: "停车场",
          code: 200,
          checked: list.indexOf(200) > -1,
          children: [
            {
              name: "车场订单",
              code: 201,
              checked: list.indexOf(201) > -1,
            },
          ],
        },
      ];
      this.DataControlList = data.map((m) => {
        m.checkValues = [];
        if (m.checked) {
          m.checkValues = m.children.map((_m) => _m.code);
        } else {
          m.children.forEach((f) => {
            if (f.checked) {
              m.checkValues.push(f.code);
            }
          });
        }
        return m;
      });
    },
    // 加载隐私字段配置
    async getSensitiveFieldList(list) {
      // todo post api
      const id = this.formData.id
      this.SensitiveFieldList = [
        {
          name: "姓名",
          code: 1,
          desc: "Name",
          checked: id > 0 ? list.indexOf(1) > -1 : true,
        },
        {
          name: "手机号",
          code: 2,
          desc: "Mobile",
          checked: id > 0 ? list.indexOf(2) > -1 : true,
        },
        {
          name: "身份证号码",
          code: 3,
          desc: "IdCardNumber",
          checked: id > 0 ? list.indexOf(3) > -1 : true,
        },
        {
          name: "家庭住址",
          code: 4,
          desc: "HomeAddress",
          checked: id > 0 ? list.indexOf(4) > -1 : true,
        },
        {
          name: "车牌号",
          code: 5,
          desc: "CarNumber",
          checked: id > 0 ? list.indexOf(5) > -1 : true,
        },
        {
          name: "邮箱",
          code: 6,
          desc: "Email",
          checked: id > 0 ? list.indexOf(6) > -1 : true,
        },
        {
          name: "昵称",
          code: 7,
          desc: "NickName",
          checked: id > 0 ? list.indexOf(7) > -1 : true,
        },
      ];
    },
    clickRole(role) {
      if (!role.enable) return;
      role.check = !role.check;
      if (role.check) {
        this.formData.roleIdList.push(role.id);
      } else {
        var index = this.formData.roleIdList.findIndex(function(item) {
          return item === role.id;
        });
        this.formData.roleIdList.splice(index, 1);
      }
    },
    async getRoleCheck() {
      var that = this;
      var checkId = [];
      that.roleList.currencyRole.forEach((role) => {
        if (role.check) {
          checkId.push(role.id);
        }
      });
      for (var key1 in that.roleList.mallGroupRole) {
        that.roleList.mallGroupRole[key1].forEach((role1) => {
          if (role1.check) {
            checkId.push(role1.id);
          }
        });
      }
      for (var key2 in that.roleList.mallRole) {
        that.roleList.mallRole[key2].forEach((role2) => {
          if (role2.check) {
            checkId.push(role2.id);
          }
        });
      }
      that.formData.roleIdList = checkId;
    },
    getDataControlChecked() {
      if (this.formData.isDataControl) {
        let arr = [];
        this.DataControlList.forEach((f) => {
          if (f.checked) {
            arr.push(f.code);
          }
          arr = arr.concat(f.checkValues);
        });
        this.formData.dataControlList = arr;
      } else {
        this.formData.isControlQuery = false;
        this.formData.isControlExport = false;
        this.formData.dataControlByMonth = null;
        this.formData.dataControlList = [];
      }
      if (this.formData.isSensitiveFieldControl) {
        this.formData.sensitiveFieldList = this.SensitiveFieldList.filter(
          (f) => f.checked
        ).map((f) => f.code);
      } else {
        this.formData.isSensitiveFieldQuery = false;
        this.formData.isSensitiveFieldExport = false;
        this.formData.sensitiveFieldList = [];
      }
    },
    async save() {
      this.getDataControlChecked();
      this.getRoleCheck();
      this.$refs.formData.validate(async (valid) => {
        if (valid) {
          try {
            if (this.iscopy) {
              this.formData.id = 0;
            }
            this.submit = true;
            var res = {};
            var password = this.formData.password;
            if (password) {
              var desPassword = encryptDes(this.formData.password);
              this.formData.password = desPassword;
              this.formData.rePassword = desPassword;
            }
            if (this.formData.id > 0) {
              console.log(this.formData)
              res = await updateApi(this.formData);
            } else if (this.thirdActivateId) {
              // 第三方账号激活场景：走独立激活端点（ThirdUserActivate 鉴权），而非通用新增（CMSUserAdd）
              res = await activateAccountApi(this.formData);
            } else {
              res = await addApi(this.formData);
            }
            this.formData.password = password;
            this.formData.rePassword = password;
            if (res.d) {
              // 第三方账号激活回写已由后端在新增账号成功后处理（thirdPartyUserId）
              const isActivate = !!this.thirdActivateId;
              this.$message({
                message: isActivate ? "激活成功" : "保存成功",
                type: "success",
              });
              this.thirdActivateId = null;
              this.formData.thirdPartyUserId = null;
              // 激活场景：保存成功后跳回第三方账号列表，便于查看激活状态更新
              if (isActivate) {
                this.$router.push({ name: "thirdUser" });
                return;
              }
              this.$router.push({
                name: "accountList",
              });
            }
            this.submit = false;
          } catch (e) {
            console.log(e);
          }
        }
      });
    },
    // 保存弹窗选择结果
    saveOrgSelect(result) {
      this.formData.orgIdList = result.orgIds;
      this.formData.mallIdList = result.mallIds;
      this.formData.organizeIds = [...result.orgIds, ...result.mallIds];
      this.formData.orgName = result.orgName;
      this.loaddingRole();
      this.getShopList();
    },
    saveOrgSelectCdp(result) {
      this.formData.cdpOrgIdList = result.orgIds;
      this.formData.cdpMallIdList = result.mallIds;
      this.formData.cdpOrganizeIds = [...result.orgIds, ...result.mallIds];
      this.formData.cdpOrgName = result.orgName;
      this.loaddingRole();
      this.getShopList();
    },
    // 数据控制范围点击
    handleCheckAllChange(val, index) {
      this.DataControlList[index].checkValues = val
        ? this.DataControlList[index].children.map((m) => m.code)
        : [];
    },
    handleChecChildChange(val, index) {
      if (
        this.DataControlList[index].checkValues.length !==
        this.DataControlList[index].children.length
      ) {
        this.DataControlList[index].checked = false;
      }
    },

    spacePassword(password) {
      if (password.indexOf(" ") >= 0) {
        return true;
      }
      return false;
    },
    successivePassword(password) {
      var lowerPassword = password.toLowerCase();
      var arr = lowerPassword.split("");
      var flag = false;
      for (var i = 0; i < this.successiveStr.length; i++) {
        if (lowerPassword.indexOf(this.successiveStr[i]) >= 0) {
          return true;
        }
      }

      for (var i = 1; i < arr.length - 1; i++) {
        var firstIndex = arr[i - 1].charCodeAt();
        var secondIndex = arr[i].charCodeAt();
        var thirdIndex = arr[i + 1].charCodeAt();
        if (firstIndex == secondIndex && firstIndex == thirdIndex) {
          return true;
        }
        if (thirdIndex - secondIndex == 1 && secondIndex - firstIndex == 1) {
          flag = true;
        }
      }
      return flag;
    },
    keyPassword(password) {
      var flag = false;
      password = password.toLowerCase();
      this.passwordKeys.forEach((key) => {
        if (password.indexOf(key.toLowerCase()) >= 0) {
          flag = true;
          return;
        }
      });
      return flag;
    },
    namePassword(password) {
      var name = this.formData.name.toLowerCase();
      if (name && password.toLowerCase().indexOf(name) >= 0) {
        return true;
      } else {
        return false;
      }
    },
    repeatPassword(password) {
      return false;
    },
    complexPsw() {
      var pswLength = 10;
      // 可以生成随机密码的相关数组
      var num = ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9"];
      var english = [
        "a",
        "b",
        "c",
        "d",
        "e",
        "f",
        "g",
        "h",
        "i",
        "j",
        "k",
        "l",
        "m",
        "n",
        "o",
        "p",
        "q",
        "r",
        "s",
        "t",
        "u",
        "v",
        "w",
        "x",
        "y",
        "z",
      ];
      var ENGLISH = [
        "A",
        "B",
        "C",
        "D",
        "E",
        "F",
        "G",
        "H",
        "I",
        "J",
        "K",
        "L",
        "M",
        "N",
        "O",
        "P",
        "Q",
        "R",
        "S",
        "T",
        "U",
        "V",
        "W",
        "X",
        "Y",
        "Z",
      ];
      var special = ["-", "_", "#", "!", "@", "$", "%", "&", "*", "(", ")"];
      var config = num
        .concat(english)
        .concat(ENGLISH)
        .concat(special);
      // 随机从数组中抽出一个数值
      function getOne(arr) {
        return arr[Math.floor(Math.random() * arr.length)];
      }
      // 先放入一个必须存在的
      var arr = [];
      arr.push(getOne(num));
      arr.push(getOne(english));
      arr.push(getOne(ENGLISH));
      arr.push(getOne(special));

      for (var i = 4; i < pswLength; i++) {
        // 从数组里面抽出一个
        arr.push(config[Math.floor(Math.random() * config.length)]);
      }

      // 乱序
      var newArr = [];
      for (var j = 0; j < pswLength; j++) {
        newArr.push(arr.splice(Math.random() * arr.length, 1)[0]);
      }
      var psw = newArr.join("");
      this.formData.password = psw;
      this.formData.rePassword = psw;
      this.copyValue(psw);
      this.$message({ message: "随机密码已生成并复制", type: "success" });
    },
    copyValue(value) {
      const inputDom = document.createElement("input");
      inputDom.setAttribute("value", value);
      document.body.appendChild(inputDom);
      inputDom.select();
      document.execCommand("copy");
      document.body.removeChild(inputDom);
    },
    showpsw(type) {
      if (type == 1) {
        this.isShowpwd = !this.isShowpwd;
      }
      if (type == 2) {
        this.isShowRepwd = !this.isShowRepwd;
      }
    },
  },
};
</script>

<style lang="scss" scoped>
.mg-main {
  .title {
    line-height: 60px;
    padding: 0 20px;
    font-size: 18px;
  }

  .border-bot {
    border-bottom: 1px solid #ccc;
  }

  .inner-box {
    padding: 20px;
    font-size: 14px;

    ::v-deep .el-input--small .el-input__inner {
      height: 40px;
      line-height: 40px;
    }

    .col {
      display: inline-block;
    }
  }

  ::v-deep .el-dialog__header {
    border-bottom: 1px solid #eee;
  }

  ::v-deep .el-dialog__footer {
    border-top: 1px solid #eee;
  }

  ::v-deep .el-select__tags-text {
    white-space: nowrap;
    overflow: hidden;
    text-overflow: ellipsis;
    max-width: 150px;
    display: inline-block;
  }

  ::v-deep .el-select .el-tag__close.el-icon-close {
    top: -6px;
  }

  .inner-table-box {
    margin-top: 20px;

    .tab-main {
      border-left: 1px solid #dcdfe6;
      border-right: 1px solid #dcdfe6;
      border-radius: 2px;
    }

    .btns {
      margin-top: 20px;
    }

    ::v-deep .el-collapse-item__header {
      line-height: 47px;
      padding: 0 15px;
      background: #f5f7fa;
      border-bottom: 1px solid #dcdfe6;
    }

    .tab-body {
      padding: 20px;

      .tab-item {
        display: inline-block;
        margin-right: 10px;
        margin-bottom: 10px;
        cursor: pointer;

        &.item-tags {
          border: 1px solid #e4e7ed;
          border-radius: 4px;
          width: 130px;
          height: 34px;
          text-align: center;
          overflow: hidden;
          font-size: 12px;
        }

        .span {
          display: flex;
          flex-direction: column;
          justify-content: center;
          height: 100%;
          padding: 2px 0;
        }

        span {
          line-height: 1;
        }

        &.active {
          color: #3aa0ff;
          border-color: #3aa0ff;
        }

        &.grey {
          opacity: 0.5;
          background: #f5f5f5;
        }
      }
    }
  }

  .group-dialog {
    ::v-deep .el-dialog__body {
      padding: 0;
    }

    .view-head {
      padding: 20px 40px;
      background: #f5f5f5;
    }

    .view-body {
      padding: 20px 40px;
    }

    ::v-deep .el-tabs__header {
      display: none;
    }
  }
}

.check-i {
  position: relative;

  ::v-deep .el-checkbox-group {
    padding-left: 20px;
  }
}
</style>
