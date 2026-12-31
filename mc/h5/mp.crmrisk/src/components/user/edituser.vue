<template>
  <div>
    <el-form ref="form" :model="form" :rules="rules" label-width="230px">
      <el-form-item label="用户ID：" prop="userId">{{ userId }}</el-form-item>
      <el-form-item label="用户手机号：" prop="mobile">{{ mobile }}</el-form-item>

      <el-form-item label="姓名：" prop="userName">
        <el-input
          v-model="form.userName"
          placeholder="请输入姓名"
          class="wd-350 mg-b-5"
          maxlength="20"
          clearable
        ></el-input>
      </el-form-item>
      <el-form-item label="性别：">
        <el-select v-model="form.gender" clearable class="wd-350" placeholder="请选择性别">
          <el-option :value="1" label="男"></el-option>
          <el-option :value="2" label="女"></el-option>
        </el-select>
      </el-form-item>
      <el-form-item label="年龄：" prop="age">
        <el-input
          v-model="form.age"
          placeholder="请输入年龄"
          class="wd-350 mg-b-5"
          maxlength="3"
          clearable
        ></el-input>
      </el-form-item>
      <el-form-item label="出生日期：">
        <el-date-picker
          class="wd-350"
          v-model="form.birthday"
          type="date"
          clearable
          placeholder="请选择出生日期"
          value-format="yyyy-MM-dd"
        ></el-date-picker>
      </el-form-item>
      <el-form-item label="子女1出生日期：">
        <el-date-picker
          class="wd-350"
          v-model="form.childBirthday1"
          type="date"
          clearable
          placeholder="请选择子女1出生日期"
          value-format="yyyy-MM-dd"
        ></el-date-picker>
      </el-form-item>
      <el-form-item label="子女2出生日期：">
        <el-date-picker
          class="wd-350"
          v-model="form.childBirthday2"
          type="date"
          clearable
          placeholder="请选择子女2出生日期"
          value-format="yyyy-MM-dd"
        ></el-date-picker>
      </el-form-item>
      <el-form-item label="子女3出生日期：">
        <el-date-picker
          class="wd-350"
          v-model="form.childBirthday3"
          type="date"
          clearable
          placeholder="请选择子女3出生日期"
          value-format="yyyy-MM-dd"
        ></el-date-picker>
      </el-form-item>

      <el-form-item label="邮箱：" prop="email">
        <el-input
          v-model="form.email"
          placeholder="请输入邮箱"
          class="wd-350 mg-b-5"
          maxlength="100"
          clearable
        ></el-input>
      </el-form-item>
      <el-form-item label="证件类型：">
        <el-select
          v-model="form.credentialsType"
          clearable
          class="wd-350"
          placeholder="请选择证件类型"
          @change="credentialsTypeHandle"
        >
          <el-option
            :value="Number(item[0])"
            :label="item[1]"
            v-for="item in credentialsTypeFilter"
            :key="item[0]"
          ></el-option>
        </el-select>
      </el-form-item>

      <el-form-item label="证件号：" prop="credentials">
        <el-input
          v-model="form.credentials"
          placeholder="请输入证件号"
          class="wd-350 mg-b-5"
          maxlength="100"
          clearable
        ></el-input>
      </el-form-item>
      <el-form-item label="学历：">
        <el-select v-model.number="form.education" clearable class="wd-350" placeholder="请选择学历">
          <el-option
            :value="Number(item[0])"
            :label="item[1]"
            v-for="item in educationFilter"
            :key="item[0]"
          ></el-option>
        </el-select>
      </el-form-item>
      <el-form-item label="婚姻状况：">
        <el-select v-model.number="form.marital" clearable class="wd-350" placeholder="请选择婚姻状况">
          <el-option
            :value="Number(item[0])"
            :label="item[1]"
            v-for="item in maritalFilter"
            :key="item[0]"
          ></el-option>
        </el-select>
      </el-form-item>
      <el-form-item label="是否有子女：">
        <el-select
          v-model.number="form.hasChildren"
          clearable
          class="wd-350"
          placeholder="请选择是否有子女"
        >
          <el-option
            :value="Number(item[0])"
            :label="item[1]"
            v-for="item in hasChildrenFilter"
            :key="item[0]"
          ></el-option>
        </el-select>
      </el-form-item>
      <el-form-item label="子女个数：" prop="childrenCount">
        <el-input
          v-model="form.childrenCount"
          placeholder="请输入子女个数"
          class="wd-350 mg-b-5"
          maxlength="2"
          clearable
        ></el-input>
      </el-form-item>
      <el-form-item label="所在城市：" v-if="isCascader">
        <el-cascader
          class="wd-350"
          ref="cascader"
          :props="props"
          v-model="form.cityarea"
          clearable
          placeholder="请选择所在城市"
          @change="cityChangeHandle"
        ></el-cascader>
      </el-form-item>
      <el-form-item label="详细地址：">
        <el-input v-model="form.address" placeholder="请输入详细地址" class="wd-350 mg-b-5" clearable></el-input>
      </el-form-item>
      <el-form-item label="职业：" prop="business">
        <el-input v-model="form.business" placeholder="请输入职业" class="wd-350 mg-b-5" clearable></el-input>
      </el-form-item>
      <el-form-item label="收入：">
        <el-select v-model.number="form.income" clearable class="wd-350" placeholder="请选择收入">
          <el-option
            :value="Number(item[0])"
            :label="item[1]"
            v-for="item in incomeTypeFilter"
            :key="item[0]"
          ></el-option>
        </el-select>
      </el-form-item>
      <el-form-item label="交通工具：">
        <el-select v-model.number="form.conveyance" clearable class="wd-350" placeholder="请选择交通工具">
          <el-option
            :value="Number(item[0])"
            :label="item[1]"
            v-for="item in conveyanceTypeFilter"
            :key="item[0]"
          ></el-option>
        </el-select>
      </el-form-item>
      <el-form-item label="微信号：">
        <el-input v-model="form.wechat" placeholder="请输入微信号" class="wd-350 mg-b-5" clearable></el-input>
      </el-form-item>
      <el-form-item label="推荐人：" prop="reference">
        <el-input v-model="form.reference" placeholder="请输入推荐人" class="wd-350 mg-b-5" clearable></el-input>
      </el-form-item>
      <el-form-item label="邀请码：" prop="inviteCode">
        <el-input v-model="form.inviteCode" placeholder="请输入邀请码" class="wd-350 mg-b-5" clearable></el-input>
      </el-form-item>
      <el-form-item label="业余爱好：">
        <el-checkbox-group v-model="form.hobbyList">
          <el-checkbox
            :label="Number(item[0])"
            v-for="item in hobbyListFilter"
            :key="item[0]"
          >{{ item[1] }}</el-checkbox>
        </el-checkbox-group>
      </el-form-item>
      <el-form-item label="第三方卡号：" prop="thirdCardNo">
        <el-input
          v-model="form.thirdCardNo"
          placeholder="请输入第三方卡号"
          class="wd-350 mg-b-5"
          maxlength="20"
          clearable
        ></el-input>
      </el-form-item>
      <el-form-item label="是否接受邮递：">
        <el-select v-model="form.isPostal" clearable class="wd-350" placeholder="请选择">
          <el-option :value="1" label="是"></el-option>
          <el-option :value="0" label="否"></el-option>
        </el-select>
      </el-form-item>
      <el-form-item label="关注信息：">
        <el-checkbox-group v-model="form.focusInfoList">
          <el-checkbox
            :label="Number(item[0])"
            v-for="item in focusInfoListFilter"
            :key="item[0]"
          >{{ item[1] }}</el-checkbox>
        </el-checkbox-group>
      </el-form-item>
      <el-form-item label="接受信息方式：">
        <el-checkbox-group v-model="form.acceptInfoTypeList">
          <el-checkbox
            :label="Number(item[0])"
            v-for="item in acceptInfoTypeListFilter"
            :key="item[0]"
          >{{ item[1] }}</el-checkbox>
        </el-checkbox-group>
      </el-form-item>
      <el-form-item label="购物喜好：">
        <el-checkbox-group v-model="form.shoppingInterestList">
          <el-checkbox
            :label="Number(item[0])"
            v-for="item in shoppingInterestListFilter"
            :key="item[0]"
          >{{ item[1] }}</el-checkbox>
        </el-checkbox-group>
      </el-form-item>
      <el-form-item label="活动喜好：">
        <el-checkbox-group v-model="form.activeInterestList">
          <el-checkbox
            :label="Number(item[0])"
            v-for="item in activeInterestListFilter"
            :key="item[0]"
          >{{ item[1] }}</el-checkbox>
        </el-checkbox-group>
      </el-form-item>
      <el-form-item label="车牌号：">
        <el-input
          v-model="form.carNo"
          placeholder="请输入车牌号"
          maxlength="8"
          class="wd-350 mg-b-5"
          clearable
        ></el-input>
      </el-form-item>
    </el-form>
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
  activeInterestList,
} from "@/utils/enum.js";

import { getCity } from "@/api/project/index";
import { getIsMember, addMember } from "@/api/user/index";
import {
  validateAge,
  validateidNum,
  validatethirdCardNo,
  validatechildrenCount,
} from "@/utils/validate";

export default {
  name: "EditUser",
  props: {
    userId: {
      type: String | Number,
      default: "",
    },
    mobile: {
      type: String,
      default: "",
    },
    userProfile: {
      type: Object,
      default: {},
    },
  },
  data() {
    return {
      form: {
        cardNo: "",
        userName: "",
        gender: "",
        age: "",
        birthday: "",
        childBirthday1: "",
        childBirthday2: "",
        childBirthday3: "",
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
      },
      isCascader: "yes",
      isDisabled: true,
      groupProjects: [],
      rules: {
        age: [
          {
            validator: validateAge,
            required: false,
            trigger: "blur",
          },
        ],
        childrenCount: [
          {
            validator: validatechildrenCount,
            required: false,
            trigger: "blur",
          },
        ],
        credentials: [
          {
            validator: validateidNum(this),
            required: false,
            trigger: "blur",
          },
        ],
        thirdCardNo: [
          {
            validator: validatethirdCardNo,
            required: false,
            trigger: "blur",
          },
        ],
        email: [
          {
            required: false,
            type: "email",
            message: "请输入正确的邮箱格式",
            trigger: "blur",
          },
        ],
      },
      options: [],
      props: {
        value: "id",
        label: "name",
        lazy: true,
        lazyLoad(node, resolve) {
          const { value = 0, level } = node;
          getCity({ parentId: value }).then((result) => {
            let data = result.data;
            data = data.map((item) => {
              return { ...item, leaf: level >= 2 };
            });
            resolve(data);
          });
        },
      },
      activeInterestListFilter: Object.entries(activeInterestList), //活动喜好
      shoppingInterestListFilter: Object.entries(shoppingInterestList), //购物喜好
      acceptInfoTypeListFilter: Object.entries(acceptInfoTypeList), //接受信息方式
      focusInfoListFilter: Object.entries(focusInfoList), //关注信息
      hobbyListFilter: Object.entries(hobbyList), //业余爱好
      conveyanceTypeFilter: Object.entries(conveyanceType),
      incomeTypeFilter: Object.entries(incomeType),
      hasChildrenFilter: Object.entries(hasChildren),
      maritalFilter: Object.entries(marital),
      educationFilter: Object.entries(education),
      credentialsTypeFilter: Object.entries(credentialsType),
      dataSourceFilter: Object.entries(dataSource),
    };
  },
  mounted() {
    this.form = { ...this.form, ...this.userProfile };

    //初始化不是身份证去掉校验
    let { credentialsType } = this.form;
    if (credentialsType && credentialsType != 1) {
      this.rules.credentials[0].validator = null;
    }

    this.getOptions();
  },
  methods: {
    credentialsTypeHandle(val) {
      this.$refs.form.clearValidate("credentials");

      switch (val) {
        case "":
        case 1:
          this.rules.credentials[0].validator = validateidNum(this);
          break;
        default:
          this.rules.credentials[0].validator = null;
      }
    },
    getOptions() {
      let { userProfile } = this,
        { provinceId, cityId, districtsId } = userProfile;
      this.form.cityarea = [provinceId, cityId, districtsId];
    },
    cityChangeHandle(result) {
      let node = this.$refs.cascader.getCheckedNodes(),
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
      let { path, pathLabels } = node[0];
      cityarea = {
        provinceId: path[0],
        cityId: path[1],
        districtsId: path[2],
        province: pathLabels[0],
        city: pathLabels[1],
        districts: pathLabels[2],
      };
      this.form = { ...this.form, ...cityarea };
    },
    getData() {
      return this.form;
    },
    getRefForm() {
      return this.$refs.form;
    },
  },
};
</script>
