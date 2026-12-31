<template>
  <div class="app-container">
    <div class="pg-box">
      <div class="pg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="pg-con-box">
        <div class="pg-edit-box">
          <el-form ref="form" :model="form" size="large" :rules="rules" label-width="170px">
            <el-form-item label="开卡来源项目" prop="projectId">
              <el-select
                v-model="form.projectId"
                clearable
                filterable
                class="wd-350"
                placeholder="请选择"
                @clear="mobileClearHandle"
                @change="changeProject"
              >
                <el-option
                  v-for="item in groupProjects"
                  :key="item.id"
                  :value="item.id"
                  :label="item.name"
                />
              </el-select>
            </el-form-item>
            <el-form-item label="会员手机号" prop="mobile">
              <el-select
                    v-model="form.interCode"
                    size="small"
                    clearable
                    filterable
                    v-if="supportInterMobile"
                    class="custom-select"
                    @change="mobileBlurHandle"
                    @clear="mobileClearHandle"
                  >
                    <el-option
                      v-for="(item, index) in interMobileCodeOptions"
                      :key="index"
                      :value="item.code"
                      :label="item.name"
                    ></el-option>
              </el-select>
              <el-input
                v-model="form.mobile"
                placeholder="请输入手机号"
                class="wd-350 mg-b-5"
                maxlength="30"
                clearable
                @clear="mobileClearHandle"
                @blur="mobileBlurHandle"
              />
            </el-form-item>
            <el-form-item v-if="userState == 2">
              <span class="tip-info">该手机已有会员卡</span>
            </el-form-item>
            <el-form-item v-if="userState == 3">
              <span class="tip-info">该手机号已有会员卡，未在本项目激活</span>
            </el-form-item>

            <template v-if="userState == 1">
              <div v-if="!withCardNo">
                <p class="line-tag">会员卡详细信息</p>
                <el-form-item label="会员卡号" style="margin-bottom: 10px">
                  <p>
                    <el-radio v-model.number="form.cardType" :label="1" @change="cardChangeHandle">
                      按会员卡号规则自动生成
                    </el-radio>
                    <span v-if="checkPermission('MemberInsertWithCardNo')">
                      <el-radio
                        v-model.number="form.cardType"
                        :label="2"
                        @change="cardChangeHandle"
                      >
                        自定义会员卡号
                      </el-radio>
                    </span>
                  </p>
                  <!-- <p v-if="form.cardType==2">
                  <el-input
                    v-model.trim="form.cardNo"
                    placeholder="请输入会员卡号"
                    class="wd-350 mg-b-5"
                    maxlength="20"
                    clearable
                  />
                </p>-->
                </el-form-item>
                <el-form-item v-if="form.cardType == 2" label prop="cardNo">
                  <p>
                    <el-input
                      v-model.trim="form.cardNo"
                      placeholder="请输入会员卡号"
                      class="wd-350 mg-b-5"
                      maxlength="20"
                      clearable
                    />
                  </p>
                </el-form-item>
              </div>
              <div v-else>
                <el-form-item label="会员卡号" prop="cardNo">
                  <el-input
                    v-model.trim="form.cardNo"
                    placeholder="请输入会员卡号"
                    maxlength="20"
                    class="wd-350 mg-b-5"
                    clearable
                  />
                </el-form-item>
              </div>
              <el-form-item label="开卡来源平台" prop="dataSource">
                <el-select
                  v-model="form.dataSource"
                  clearable
                  filterable
                  disabled
                  class="wd-350"
                  placeholder="请选择"
                >
                  <el-option
                    v-for="item in dataSourceFilter"
                    :key="item[0]"
                    :value="item[0]"
                    :label="item[1]"
                  />
                </el-select>
              </el-form-item>
              <p class="line-tag">会员资料</p>
              <el-form-item label="姓名" prop="userName">
                <el-input
                  v-model="form.userName"
                  placeholder="请输入姓名"
                  class="wd-350 mg-b-5"
                  maxlength="20"
                  clearable
                />
              </el-form-item>
              <el-form-item label="性别">
                <el-select v-model="form.gender" clearable class="wd-350" placeholder="请选择性别">
                  <el-option :value="1" label="男" />
                  <el-option :value="2" label="女" />
                </el-select>
              </el-form-item>
              <el-form-item label="年龄" prop="age">
                <el-input
                  v-model="form.age"
                  placeholder="请输入年龄"
                  class="wd-350 mg-b-5"
                  maxlength="3"
                  max="200"
                  clearable
                />
              </el-form-item>
              <el-form-item label="出生日期">
                <el-date-picker
                  v-model="form.birthday"
                  class="wd-350"
                  type="date"
                  clearable
                  placeholder="请选择出生日期"
                  value-format="yyyy-MM-dd"
                />
              </el-form-item>
              <el-form-item label="子女1出生日期">
                <el-date-picker
                  v-model="form.childBirthday1"
                  class="wd-350"
                  type="date"
                  clearable
                  placeholder="请选择子女1出生日期"
                  value-format="yyyy-MM-dd"
                />
              </el-form-item>
              <el-form-item label="子女2出生日期">
                <el-date-picker
                  v-model="form.childBirthday2"
                  class="wd-350"
                  type="date"
                  clearable
                  placeholder="请选择子女2出生日期"
                  value-format="yyyy-MM-dd"
                />
              </el-form-item>
              <el-form-item label="子女3出生日期">
                <el-date-picker
                  v-model="form.childBirthday3"
                  class="wd-350"
                  type="date"
                  clearable
                  placeholder="请选择子女3出生日期"
                  value-format="yyyy-MM-dd"
                />
              </el-form-item>
              <!-- <el-form-item label="身份证：" prop="idNum">
                <el-input
                  v-model="form.idNum"
                  placeholder="请输入身份证"
                  class="wd-500 mg-b-5"
                  maxlength="100"
                  clearable
                ></el-input>
              </el-form-item>-->
              <el-form-item label="邮箱" prop="email">
                <el-input
                  v-model="form.email"
                  placeholder="请输入邮箱"
                  class="wd-350 mg-b-5"
                  maxlength="100"
                  clearable
                />
              </el-form-item>
              <el-form-item label="证件类型">
                <el-select
                  v-model="form.credentialsType"
                  clearable
                  class="wd-350"
                  placeholder="请选择证件类型"
                  @change="credentialsTypeHandle"
                >
                  <el-option
                    v-for="item in credentialsTypeFilter"
                    :key="item[0]"
                    :value="Number(item[0])"
                    :label="item[1]"
                  />
                </el-select>
              </el-form-item>
              <el-form-item label="证件号" prop="credentials">
                <el-input
                  v-model="form.credentials"
                  placeholder="请输入证件号"
                  class="wd-350 mg-b-5"
                  maxlength="100"
                  clearable
                  @input="credentialsChange"
                  @blur="credentialsBlur"
                />
              </el-form-item>
              <el-form-item label="学历">
                <el-select
                  v-model="form.education"
                  clearable
                  class="wd-350"
                  placeholder="请选择学历"
                >
                  <el-option
                    v-for="item in educationFilter"
                    :key="item[0]"
                    :value="Number(item[0])"
                    :label="item[1]"
                  />
                </el-select>
              </el-form-item>
              <el-form-item label="婚姻状况">
                <el-select
                  v-model="form.marital"
                  clearable
                  class="wd-350"
                  placeholder="请选择婚姻状况"
                >
                  <el-option
                    v-for="item in maritalFilter"
                    :key="item[0]"
                    :value="Number(item[0])"
                    :label="item[1]"
                  />
                </el-select>
              </el-form-item>
              <el-form-item label="是否有子女">
                <el-select
                  v-model="form.hasChildren"
                  clearable
                  class="wd-350"
                  placeholder="请选择是否有子女"
                >
                  <el-option
                    v-for="item in hasChildrenFilter"
                    :key="item[0]"
                    :value="Number(item[0])"
                    :label="item[1]"
                  />
                </el-select>
              </el-form-item>
              <el-form-item label="子女个数">
                <el-input
                  v-model="form.childrenCount"
                  placeholder="请输入子女个数"
                  class="wd-350 mg-b-5"
                  maxlength="2"
                  clearable
                />
              </el-form-item>
              <el-form-item label="所在城市">
                <el-cascader
                  :key="cityKey"
                  ref="cascader"
                  v-model="form.cityarea"
                  class="wd-350"
                  :props="props"
                  placeholder="请选择所在城市"
                  @change="cityChangeHandle"
                />
              </el-form-item>
              <el-form-item label="详细地址">
                <el-input
                  v-model="form.address"
                  placeholder="请输入详细地址"
                  class="wd-350 mg-b-5"
                  clearable
                />
              </el-form-item>
              <el-form-item label="职业" prop="business">
                <el-input
                  v-model="form.business"
                  placeholder="请输入职业"
                  class="wd-350 mg-b-5"
                  clearable
                />
              </el-form-item>
              <el-form-item label="收入">
                <el-select v-model="form.income" clearable class="wd-350" placeholder="请选择收入">
                  <el-option
                    v-for="item in incomeTypeFilter"
                    :key="item[0]"
                    :value="Number(item[0])"
                    :label="item[1]"
                  />
                </el-select>
              </el-form-item>
              <el-form-item label="交通工具">
                <el-select
                  v-model="form.conveyance"
                  clearable
                  class="wd-350"
                  placeholder="请选择交通工具"
                >
                  <el-option
                    v-for="item in conveyanceTypeFilter"
                    :key="item[0]"
                    :value="Number(item[0])"
                    :label="item[1]"
                  />
                </el-select>
              </el-form-item>
              <el-form-item label="微信号">
                <el-input
                  v-model="form.wechat"
                  placeholder="请输入微信号"
                  class="wd-350 mg-b-5"
                  clearable
                />
              </el-form-item>
              <el-form-item label="推荐人" prop="reference">
                <el-input
                  v-model="form.reference"
                  placeholder="请输入推荐人"
                  class="wd-350 mg-b-5"
                  clearable
                />
              </el-form-item>
              <el-form-item label="邀请码" prop="inviteCode">
                <el-input
                  v-model="form.inviteCode"
                  placeholder="请输入邀请码"
                  class="wd-350 mg-b-5"
                  clearable
                />
              </el-form-item>
              <el-form-item label="业余爱好">
                <el-checkbox-group v-model="form.hobbyList">
                  <el-checkbox
                    v-for="item in hobbyListFilter"
                    :key="item[0]"
                    :label="Number(item[0])"
                  >
                    {{ item[1] }}
                  </el-checkbox>
                </el-checkbox-group>
              </el-form-item>
              <el-form-item label="第三方卡号" prop="thirdCardNo">
                <el-input
                  v-model="form.thirdCardNo"
                  placeholder="请输入第三方卡号"
                  class="wd-350 mg-b-5"
                  maxlength="20"
                  clearable
                />
              </el-form-item>
              <el-form-item label="是否接受邮递">
                <el-select v-model="form.isPostal" clearable class="wd-350" placeholder="请选择">
                  <el-option :value="1" label="是" />
                  <el-option :value="2" label="否" />
                </el-select>
              </el-form-item>
              <el-form-item label="关注信息">
                <el-checkbox-group v-model="form.focusInfoList">
                  <el-checkbox
                    v-for="item in focusInfoListFilter"
                    :key="item[0]"
                    :label="Number(item[0])"
                  >
                    {{ item[1] }}
                  </el-checkbox>
                </el-checkbox-group>
              </el-form-item>
              <el-form-item label="接受信息方式">
                <el-checkbox-group v-model="form.acceptInfoTypeList">
                  <el-checkbox
                    v-for="item in acceptInfoTypeListFilter"
                    :key="item[0]"
                    :label="Number(item[0])"
                  >
                    {{ item[1] }}
                  </el-checkbox>
                </el-checkbox-group>
              </el-form-item>
              <el-form-item label="购物喜好">
                <el-checkbox-group v-model="form.shoppingInterestList">
                  <el-checkbox
                    v-for="item in shoppingInterestListFilter"
                    :key="item[0]"
                    :label="Number(item[0])"
                  >
                    {{ item[1] }}
                  </el-checkbox>
                </el-checkbox-group>
              </el-form-item>
              <el-form-item label="活动喜好">
                <el-checkbox-group v-model="form.activeInterestList">
                  <el-checkbox
                    v-for="item in activeInterestListFilter"
                    :key="item[0]"
                    :label="Number(item[0])"
                  >
                    {{ item[1] }}
                  </el-checkbox>
                </el-checkbox-group>
              </el-form-item>
              <el-form-item label="车牌号">
                <el-input
                  v-model="form.carNo"
                  placeholder="请输入车牌号"
                  class="wd-350 mg-b-5"
                  maxlength="8"
                  clearable
                />
              </el-form-item>

              <!-- 备注字段 -->
              <el-form-item
                v-for="(item, index) in form.userRemarkList"
                :key="index"
                :label="item.displayName + '：'"
                :prop="'userRemarkList.' + index + '.' + item.codeName"
                :rules="rules[item.codeName]"
              >
                <!-- 文本类 -->
                <el-input
                  v-if="item.fieldType == 1"
                  v-model="item[item.codeName]"
                  :placeholder="item.placeholder"
                  :maxlength="item.maxLength"
                  :minlength="item.minLength"
                  show-word-limit
                  class="wd-350 mg-b-5"
                  clearable
                />
                <!-- 文本类（多行） -->
                <el-input
                  v-if="item.fieldType == 2"
                  v-model="item[item.codeName]"
                  type="textarea"
                  :rows="3"
                  :placeholder="item.placeholder"
                  :maxlength="item.maxLength"
                  :minlength="item.minLength"
                  show-word-limit
                  class="wd-350 mg-b-5"
                  clearable
                />
                <!-- 数字类 -->
                <el-input
                  v-if="item.fieldType == 3"
                  v-model="item[item.codeName]"
                  :placeholder="item.placeholder"
                  :maxlength="item.maxLength"
                  :minlength="item.minLength"
                  show-word-limit
                  class="wd-350 mg-b-5"
                  clearable
                />
                <!-- 车牌号 -->
                <el-input
                  v-if="item.fieldType == 4"
                  v-model="item[item.codeName]"
                  :placeholder="item.placeholder"
                  :maxlength="item.maxLength"
                  :minlength="item.minLength"
                  show-word-limit
                  class="wd-350 mg-b-5"
                  clearable
                />
                <!-- 日期类 -->
                <el-date-picker
                  v-if="item.fieldType == 7"
                  v-model="item[item.codeName]"
                  type="datetime"
                  :placeholder="item.placeholder"
                  value-format="yyyy-MM-dd HH:mm:ss"
                  class="wd-350 mg-b-5"
                  clearable
                />
                <!-- 省市区 -->
                <el-cascader
                  v-if="item.fieldType == 9"
                  :ref="'cascader' + item.codeName"
                  v-model="item[item.codeName]"
                  class="wd-350"
                  :props="props"
                  clearable
                  :placeholder="item.placeholder"
                  @change="value => customCityChangeHandle(item, value)"
                />
                <!-- 单选类 -->
                <el-select
                  v-if="item.fieldType == 5"
                  :ref="'select' + item.codeName"
                  v-model="item[item.codeName]"
                  :placeholder="item.placeholder"
                  clearable
                  style="width: 350px"
                >
                  <el-option
                    v-for="option in formatSelectContent(item.fieldContent)"
                    :key="option.value"
                    :label="option.label"
                    :value="`${option.value}:${option.label}`"
                  />
                </el-select>
                <!-- 多选类 -->
                <el-select
                  v-if="item.fieldType == 6"
                  v-model="item[item.codeName]"
                  :placeholder="item.placeholder"
                  clearable
                  multiple
                  style="width: 350px"
                >
                  <el-option
                    v-for="option in formatSelectContent(item.fieldContent)"
                    :key="option.value"
                    :label="option.label"
                    :value="`${option.value}:${option.label}`"
                  />
                </el-select>
                <!-- 多级下拉 -->
                <el-cascader
                  v-if="item.fieldType == 10"
                  :ref="'cascader' + item.codeName"
                  v-model="item[item.codeName]"
                  :options="cascaderOptions[item.codeName]"
                  :props="cascaderProps"
                  style="width: 350px"
                  @change="value => handleCascaderChange(item, value)"
                />
              </el-form-item>
            </template>
            <el-form-item class="mg-t-30">
              <el-button v-if="userState == 3" type="primary" size="medium" @click="onActive">
                在项目下激活
              </el-button>
              <el-button
                v-else
                type="primary"
                size="medium"
                :disabled="userState == 2 || isBizUser"
                @click="onSubmit"
              >
                提交
              </el-button>
              <el-button v-if="!withCardNo" size="medium" @click="goBack">取消</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
  </div>
</template>
<script>
import { mapGetters } from "vuex";
import {
  dataSource,
  credentialsType,
  education,
  marital,
  hasChildren,
  incomeType,
  conveyanceType,
  hobbyList,
  focusInfoList,
  acceptInfoTypeList,
  shoppingInterestList,
  activeInterestList
} from "@/utils/enum.js";

import { getBaseSettings } from "@/api/memberpool/index";
import { getCity, getGroupProjects,getProjectDetail,getAllInterMobileCodeList } from "@/api/project/index";
import { getIsMember, addMember, activeMember, getUserInfoByMobile } from "@/api/user/index";
import {
  validateidNum,
  validatecardNo,
  validatethirdCardNo,
  validateAge,
  validateRemark1,
  validateVehicleNumber,
  validateNumber
} from "@/utils/validate";
import {
  parseMultiSelect,
  parseCity,
  parseCascader,
  toDisplayValue,
  formatSelectContent
} from "@/utils/index";
import { getFieldSettingList } from "@/api/userinfo/index";

export default {
  data() {
    const validateProject = (rule, value, callback) => {
      if (value == "") {
        callback(new Error("请选择开卡来源项目"));
      } else {
        callback();
      }
    };
    const validateMobile = (rule, value, callback) => {
     //支持国际手机号时，必须填写inerCode国际区号
      if(this.supportInterMobile && this.form.interCode==""){
          callback(new Error("请输入国家区号"));
      }
      if (value == "") {
          callback(new Error("请输入手机号码"));
      }
      //不支持国际手机号 || +86 保留原手机号验证方式
      if(this.supportInterMobile==0 || this.form.interCode=="86"){
        if (/^1[3456789]\d{9}$/.test(value) == false) {
          callback(new Error("请输入正确的手机号码"));
        } 
      }
      //其它情况，手机号最少输入四位
      if (String(value).length<4) {
          callback(new Error("手机号最少输入四位"));
      }
      if (this.form.projectId) {
          callback();
      }

    };

    return {
      form: {
        projectId: "",
        interCode:"",
        mobile: "",
        cardNo: "",
        dataSource: "17",
        userName: "",
        gender: "",
        age: "",
        birthday: "",
        childBirthday1: "",
        childBirthday2: "",
        childBirthday3: "",
        idNum: "",
        email: "",
        credentialsType: "",
        credentials: "",
        education: "",
        marital: "",
        hasChildren: "",
        childrenCount: "",
        cityarea: [],
        province: "",
        provinceId: "",
        city: "",
        cityId: "",
        districts: "",
        districtsId: "",
        address: "",
        business: "",
        income: "",
        conveyance: "",
        wechat: "",
        reference: "",
        inviteCode: "",
        hobbyList: [],
        thirdCardNo: "",
        isPostal: "",
        focusInfoList: [],
        acceptInfoTypeList: [],
        shoppingInterestList: [],
        activeInterestList: [],
        checkList: [],
        cardType: 1,
        remark1: "",
        remark2: "",
        remark3: "",
        remark4: "",
        remark5: "",
        remark6: "",
        remark7: "",
        remark8: "",
        remark9: "",
        remark10: "",
        remark11: "",
        remark12: "",
        remark13: "",
        remark14: "",
        remark15: "",
        remark16: "",
        remark17: "",
        remark18: "",
        remark19: "",
        remark20: "",
        userRemarkList: []
      },
      myCityAddress: {},
      multipleSelect: {},
      cascaderOptions: {},
      myCascader: {},
      isDisabled: true,
      groupProjects: [],
      cityKey: 0,
      cascaderProps: {
        value: "code",
        label: "name",
        children: "sub"
      },
      withCardNo: false,
      rules: {
        projectId: [{ validator: validateProject, required: true, trigger: "blur" }],
        mobile: [
          {
            required: true,
            validator: validateMobile,
            trigger: "blur"
          }
        ],
        credentials: [
          {
            validator: validateidNum(this),
            required: false,
            trigger: "blur"
          }
        ],
        cardNo: [
          {
            validator: validatecardNo,
            required: true,
            trigger: "blur"
          }
        ],
        thirdCardNo: [
          {
            validator: validatethirdCardNo,
            required: false,
            trigger: "blur"
          }
        ],
        age: [
          {
            validator: validateAge,
            required: false,
            trigger: "blur"
          }
        ],
        email: [
          {
            required: false,
            type: "email",
            message: "请输入正确的邮箱格式",
            trigger: "blur"
          }
        ],
        remark1: [
          {
            validator: validateRemark1,
            required: false,
            trigger: "blur"
          }
        ]
      },
      props: {
        value: "id",
        label: "name",
        lazy: true,
        lazyLoad(node, resolve) {
          const { value = 0, level } = node;
          getCity({ parentId: value }).then(result => {
            let data = result.data;
            data = data.map(item => {
              return { ...item, leaf: level >= 2 };
            });
            resolve(data);
          });
        }
      },
      addType: "",
      isBizUser: true,
      userState: "",
      // 集团所属类型
      businessPoolType: "",
      activeInterestListFilter: Object.entries(activeInterestList),
      shoppingInterestListFilter: Object.entries(shoppingInterestList),
      acceptInfoTypeListFilter: Object.entries(acceptInfoTypeList),
      focusInfoListFilter: Object.entries(focusInfoList),
      hobbyListFilter: Object.entries(hobbyList),
      conveyanceTypeFilter: Object.entries(conveyanceType),
      incomeTypeFilter: Object.entries(incomeType),
      hasChildrenFilter: Object.entries(hasChildren),
      maritalFilter: Object.entries(marital),
      educationFilter: Object.entries(education),
      credentialsTypeFilter: Object.entries(credentialsType),
      dataSourceFilter: Object.entries(dataSource),
      interMobileCodeOptions: [],
      supportInterMobile:0
    };
  },
  mounted() {
    this.getGroupProjects();
    // 获取集团基础信息
    this.getGroupProjectInfo();

    this.withCardNo = this.$route.query.withcardno === "true";
    if (this.withCardNo) {
      this.form.cardType = 2;
      if (!this.checkPermission("MemberInsertWithCardNo")) {
        this.$router.push({ path: "/noauth/index" });
      }
    }
  },
  computed: {
    ...mapGetters(["groupId"])
  },
  methods: {
    // 切换会员卡生成类型
    cardChangeHandle(val) {
      if (val == 1) {
        this.form.cardNo = "";
        this.$refs.form.clearValidate("cardNo");
      }
    },
    credentialsTypeHandle(val) {
      this.$refs.form.clearValidate("credentials");

      switch (val) {
        case "":
        case 1:
          this.rules.credentials[0].validator = validateidNum(this);
          this.credentialsChange(this.form.credentials);
          break;
        default:
          this.rules.credentials[0].validator = null;
          this.form.remark1 = "";
      }
    },
    // 证件号输入框失去焦点
    credentialsChange(val) {
      // 当输入的是身份证时
      // if (this.form.credentialsType == 1) {
      //   this.form.remark1 = val.substring(12, 18);
      // }
    },
    credentialsBlur(e) {
      this.credentialsChange(e.target.value);
    },
    cityChangeHandle(result) {
      let node = this.$refs.cascader.getCheckedNodes(),
        { path, pathLabels } = node[0];
      const cityarea = {
        provinceId: path[0],
        cityId: path[1],
        districtsId: path[2],
        province: pathLabels[0],
        city: pathLabels[1],
        districts: pathLabels[2]
      };
      this.form = { ...this.form, ...cityarea };
    },
    // 获取注册来源项目
    getGroupProjects() {
      const groupId = this.groupId,
        { addType } = this.$route.query;
      this.addType = addType; // 新增类型（等于2可以输入卡号）

      getGroupProjects({ groupId }).then(res => {
        const { data } = res;
        this.groupProjects = data;
      });
    },
    // 获取集团基础信息
    getGroupProjectInfo() {
      const groupId = this.groupId;
      getBaseSettings({ groupId }).then(res => {
        let { data } = res,
          { businessPoolType } = data || {};
        this.businessPoolType = businessPoolType;
      });
    },
    mobileClearHandle() {
      debugger
      this.userState = "";
    },
    changeProject() {
      const { projectId, mobile } = this.form;
      this.$refs.form.clearValidate("projectId");
      if(projectId){
        this.getProjectDetail(projectId);
      }

      if (mobile && projectId) {
        this.$refs.form.clearValidate("mobile");
        this.getIsMember({ projectId, mobile });
      }
    },
    // 手机失去焦点
    mobileBlurHandle() {
      const { projectId, mobile } = this.form;

      this.$refs.form.validateField("projectId", valid => {
        if (valid) {
          return false;
        }
      });

      this.$refs.form.validateField("mobile", valid => {
        if (valid) {
          return false;
        }

        this.form = {
          ...this.form,
          mobile: "",
          cardNo: "",
          userName: "",
          gender: "",
          projectId,
          mobile
        };
        this.getIsMember({ projectId, mobile });
      });
    },
    getIsMember({ projectId, mobile }) {
      //如果开启了国际手机号，那么就需要处理国际区号-手机号
      let realMobile=mobile;
      if(this.supportInterMobile===1 && this.form.interCode!="" && this.form.interCode!=="86"){
          realMobile=this.form.interCode+"-"+mobile;
      }
      getIsMember({ projectId, mobile:realMobile }).then(res => {
        const { bizCode, data, msg } = res,
          { state, userId } = data || {};
        this.isBizUser = false;

        if (bizCode != 1) {
          this.isBizUser = true;
          this.$message({
            message: msg,
            type: "warning"
          });
        }

        // 1：不存在，2：在本项目中已激活，3：在本项目中未激活
        this.userState = state;
        this.userId = userId;
        if (state == 1) {
          this.getUserInfoByMobile();
          let { cityKey } = this;
          this.cityKey = cityKey && cityKey < 10 ? cityKey++ : cityKey--;
        }
      });
    },
    // 通过手机号获取用户资料
    getUserInfoByMobile() {
      const { groupId } = this,
        { mobile } = this.form;
      //如果开启了国际手机号，那么就需要处理国际区号-手机号
      let realMobile=mobile;
      if(this.supportInterMobile===1 && this.form.interCode!="" && this.form.interCode!=="86"){
          realMobile=this.form.interCode+"-"+mobile;
      }
      getUserInfoByMobile({ groupId, mobile:realMobile }).then(res => {
        let { data } = res,
          { provinceId, cityId, districtsId, credentialsType } = data || {},
          cityarea = [provinceId, cityId, districtsId];
        this.form = { ...this.form, ...data, cityarea };
        this.credentialsTypeHandle(credentialsType);

        // 查询备注字段配置
        this.getRemarkList();
      });
    },
    // 已是会员卡去激活
    onActive() {
      const { groupId, userId } = this,
        { projectId } = this.form,
        data = { groupId, userId, projectId };

      activeMember(data).then(res => {
        const { bizCode, msg } = res;
        if (bizCode == 1) {
          this.$message({
            message: "激活成功",
            type: "success",
            onClose: () => {
              this.goBack();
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
    onSubmit() {
      let data = this.form;
      const url = data.cardType === 2 ? "/member/insertwithcardno" : "/member/insert";
      data = { ...data, groupId: this.groupId };

      this.$refs.form.validate((valid, error) => {
        if (!valid) {
          return false;
        }

        this.form.userRemarkList.map((item, index) => {
          const val = item[item.codeName];
          if (val != null && val != "") {
            if (item.fieldType == 5) {
              data[item.codeName] = item[item.codeName].toString();
            } else if (item.fieldType == 6) {
              data[item.codeName] = item[item.codeName].toString();
            } else if (item.fieldType == 9) {
              data[item.codeName] = this.myCityAddress[item.codeName];
            } else if (item.fieldType == 10) {
              data[item.codeName] = this.myCascader[item.codeName];
            } else {
              data[item.codeName] = item[item.codeName];
            }
          }
        });

        data.userRemarkList = null;
      //如果开启了国际手机号，那么就需要处理国际区号-手机号
        if(this.supportInterMobile===1 && this.form.interCode!="" && this.form.interCode!=="86"){
            data.mobile=this.form.interCode+"-"+data.mobile;
        }
        addMember({ url, data }).then(res => {
          const { bizCode, msg } = res;
          if (bizCode == 1) {
            this.$message({
              message: "提交成功",
              type: "success",
              onClose: () => {
                this.goBack();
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
    goBack() {
      const groupId = this.groupId;
      this.$router.push({
        name: "memberCardList",
        query: { orgId: groupId }
      });
    },
    // 获取用户备注字段
    getRemarkList() {
      const { groupId } = this;
      getFieldSettingList({ groupId: groupId }).then(res => {
        const { data } = res || {};
        // this.userRemarkSettingList = data;
        this.form.userRemarkList = [];

        for (let index = 0; index < 20; index++) {
          const codeName = "remark" + (index + 1);
          const displayName = "备注" + (index + 1);
          const item = data.find(t => t.codeName === codeName);
          if (item) {
            const temp = {
              codeName: item.codeName,
              displayName: item.displayName,
              displayValue: "",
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
              currentDisplayValue: ""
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
            // if (item.fieldType == 5) {
            //   temp[item.codeName] = val;
            // } else if (item.fieldType == 6) {
            //   temp[item.codeName] = parseMultiSelect(val);
            // } else if (item.fieldType == 9) {
            //   temp[item.codeName] = this.parseCity(val);
            // } else if (item.fieldType == 10) {
            //   temp[item.codeName] = this.parseCascader(val);
            // } else {
            //   temp[item.codeName] = val;
            // }
            this.form.userRemarkList.push(temp);

            if (item.fieldType == 10) {
              this.cascaderOptions[item.codeName] = JSON.parse(item.fieldContent);
            }
            // 生成表单校验规则
            const rules = [
              {
                required: Boolean(Number(item.isRequired)),
                trigger: "blur",
                message:
                  item.placeHolder == null || item.placeHolder == "" ? "请填写" : item.placeHolder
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

            this.rules[item.codeName] = rules;
          } else {
            // let temp = {
            //   codeName: codeName,
            //   displayName: displayName,
            //   displayValue: "",
            //   isRequired: 0,
            //   isModified: 1,
            //   fieldType: 1,
            //   currentDisplayValue: ""
            // };
            // temp[codeName] = temp.displayValue;
            // this.form.userRemarkList.push(temp);
          }
        }

        this.init();
      });
    },
    customCityChangeHandle(item, value) {
      let node = this.$refs["cascader" + item.codeName][0].getCheckedNodes(),
        timer = null,
        cityarea = {};
      if (!node.length) {
        this.isCascader = "";
        clearTimeout(timer);
        timer = setTimeout(() => {
          this.isCascader = "yes";
        });
        return;
      }
      const { path, pathLabels } = node[0];
      cityarea = {
        ProvinceID: path[0],
        CityID: path[1],
        DistrictsID: path[2],
        Province: pathLabels[0],
        City: pathLabels[1],
        Districts: pathLabels[2]
      };
      // let remark = this.form.userRemarkList.find(t => t.codeName == item.codeName);
      // remark[item.codeName] = JSON.stringify(cityarea);
      this.myCityAddress[item.codeName] = JSON.stringify(cityarea);
    },
    handleCascaderChange(item, val) {
      this.form[item.codeName] = val.toString();

      const node = this.$refs["cascader" + item.codeName][0].getCheckedNodes();
      if (!node.length) {
        return;
      }
      // let { path, pathLabels } = node[0];
      // let array = [];
      // for (let index = 0; index < path.length; index++) {
      //   array.push(`${path[index]}:${pathLabels[index]}`);
      // }

      const { path, pathLabels } = node[0];
      const cityarea = {
        ProvinceID: path[0],
        CityID: path[1],
        DistrictsID: path[2],
        Province: pathLabels[0],
        City: pathLabels[1],
        Districts: pathLabels[2]
      };

      this.myCascader[item.codeName] = JSON.stringify(cityarea);
    },
    init() {
      this.form.userRemarkList.map((item, index) => {
        if (item.fieldType == 9) {
          this.myCityAddress[item.codeName] = item.displayValue;
        } else if (item.fieldType == 6) {
        } else if (item.fieldType == 10) {
          this.cascaderOptions[item.codeName] = JSON.parse(item.fieldContent);
          this.myCascader[item.codeName] = item.displayValue;
        }
      });
    },
     //获取项目详情
    getProjectDetail(projectId) {
      this.interMobileCodeOptions=[];    
      getProjectDetail({ id:projectId }).then((result) => {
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
                  this.form.interCode = this.interMobileCodeOptions[0].code;
                }
              }
            })
            .catch((err) => {});
        }
      });
    },
    parseCity,
    parseCascader,
    toDisplayValue,
    formatSelectContent
  }
};
</script>
<style  lang='scss' scoped>

::v-deep.custom-select {
  .el-input--small,
  .el-input__inner,
  .el-select--small{
     height: 40px !important; /* 例如，设置为150像素 */
  }
}

.radio-tip {
  font-size: 14px;
  color: #ccc;
}
.tip-info {
  color: #f56c6c;
}
.hide {
  display: none;
}
</style>
