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
        />
      </el-form-item>
      <el-form-item label="性别：">
        <el-select v-model="form.gender" clearable class="wd-350" placeholder="请选择性别">
          <el-option :value="1" label="男" />
          <el-option :value="2" label="女" />
        </el-select>
      </el-form-item>
      <el-form-item label="年龄：" prop="age">
        <el-input
          v-model="form.age"
          placeholder="请输入年龄"
          class="wd-350 mg-b-5"
          maxlength="3"
          clearable
        />
      </el-form-item>
      <el-form-item label="出生日期：">
        <el-date-picker
          v-model="form.birthday"
          class="wd-350"
          type="date"
          clearable
          placeholder="请选择出生日期"
          value-format="yyyy-MM-dd"
        />
      </el-form-item>
      <el-form-item label="子女1出生日期：">
        <el-date-picker
          v-model="form.childBirthday1"
          class="wd-350"
          type="date"
          clearable
          placeholder="请选择子女1出生日期"
          value-format="yyyy-MM-dd"
        />
      </el-form-item>
      <el-form-item label="子女2出生日期：">
        <el-date-picker
          v-model="form.childBirthday2"
          class="wd-350"
          type="date"
          clearable
          placeholder="请选择子女2出生日期"
          value-format="yyyy-MM-dd"
        />
      </el-form-item>
      <el-form-item label="子女3出生日期：">
        <el-date-picker
          v-model="form.childBirthday3"
          class="wd-350"
          type="date"
          clearable
          placeholder="请选择子女3出生日期"
          value-format="yyyy-MM-dd"
        />
      </el-form-item>

      <el-form-item label="邮箱：" prop="email">
        <el-input
          v-model="form.email"
          placeholder="请输入邮箱"
          class="wd-350 mg-b-5"
          maxlength="100"
          clearable
        />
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
            v-for="item in credentialsTypeFilter"
            :key="item[0]"
            :value="Number(item[0])"
            :label="item[1]"
          />
        </el-select>
      </el-form-item>

      <el-form-item label="证件号：" prop="credentials">
        <el-input
          v-model="form.credentials"
          placeholder="请输入证件号"
          class="wd-350 mg-b-5"
          maxlength="100"
          clearable
          @input="credentialsChange"
        />
      </el-form-item>
       <el-form-item label="身份证号：" prop="idNum">
        <el-input
          v-model="form.idNum"
          placeholder="请输入身份证号"
          class="wd-350 mg-b-5"
          maxlength="100"
          clearable
        />
      </el-form-item>
      <!-- <el-form-item label="身份证号后六位：" prop="remark1">
        <el-input
          v-model="form.remark1"
          placeholder="请输入身份证号后六位"
          class="wd-350 mg-b-5"
          maxlength="6"
          clearable
        ></el-input>
      </el-form-item> -->
      <el-form-item label="学历：">
        <el-select
          v-model.number="form.education"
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
      <el-form-item label="婚姻状况：">
        <el-select
          v-model.number="form.marital"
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
      <el-form-item label="是否有子女：">
        <el-select
          v-model.number="form.hasChildren"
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
      <el-form-item label="子女个数：" prop="childrenCount">
        <el-input
          v-model="form.childrenCount"
          placeholder="请输入子女个数"
          class="wd-350 mg-b-5"
          maxlength="2"
          clearable
        />
      </el-form-item>
      <el-form-item v-if="isCascader" label="所在城市：">
        <el-cascader
          ref="cascader"
          v-model="form.cityarea"
          class="wd-350"
          :props="props"
          clearable
          placeholder="请选择所在城市"
          @change="cityChangeHandle"
        />
      </el-form-item>
      <el-form-item label="详细地址：">
        <el-input
          v-model="form.address"
          placeholder="请输入详细地址"
          class="wd-350 mg-b-5"
          clearable
        />
      </el-form-item>
      <el-form-item label="职业：" prop="business">
        <el-input
          v-model="form.business"
          placeholder="请输入职业"
          class="wd-350 mg-b-5"
          clearable
        />
      </el-form-item>
      <el-form-item label="收入：">
        <el-select v-model.number="form.income" clearable class="wd-350" placeholder="请选择收入">
          <el-option
            v-for="item in incomeTypeFilter"
            :key="item[0]"
            :value="Number(item[0])"
            :label="item[1]"
          />
        </el-select>
      </el-form-item>
      <el-form-item label="交通工具：">
        <el-select
          v-model.number="form.conveyance"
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
      <el-form-item label="微信号：">
        <el-input
          v-model="form.wechat"
          placeholder="请输入微信号"
          class="wd-350 mg-b-5"
          clearable
        />
      </el-form-item>
      <el-form-item label="推荐人：" prop="reference">
        <el-input
          v-model="form.reference"
          placeholder="请输入推荐人"
          class="wd-350 mg-b-5"
          clearable
        />
      </el-form-item>
      <el-form-item label="邀请码：" prop="inviteCode">
        <el-input
          v-model="form.inviteCode"
          placeholder="请输入邀请码"
          class="wd-350 mg-b-5"
          clearable
        />
      </el-form-item>
      <el-form-item label="业余爱好：">
        <el-checkbox-group v-model="form.hobbyList">
          <el-checkbox v-for="item in hobbyListFilter" :key="item[0]" :label="Number(item[0])">{{
            item[1]
          }}</el-checkbox>
        </el-checkbox-group>
      </el-form-item>
      <el-form-item label="第三方卡号：" prop="thirdCardNo">
        <el-input
          v-model="form.thirdCardNo"
          placeholder="请输入第三方卡号"
          class="wd-350 mg-b-5"
          maxlength="20"
          clearable
        />
      </el-form-item>
      <el-form-item label="是否接受邮递：">
        <el-select v-model="form.isPostal" clearable class="wd-350" placeholder="请选择">
          <el-option
            v-for="item in isPostalTypeFilter"
            :key="item[0]"
            :value="Number(item[0])"
            :label="item[1]"
          />
        </el-select>
      </el-form-item>
      <el-form-item label="关注信息：">
        <el-checkbox-group v-model="form.focusInfoList">
          <el-checkbox
            v-for="item in focusInfoListFilter"
            :key="item[0]"
            :label="Number(item[0])"
            >{{ item[1] }}</el-checkbox
          >
        </el-checkbox-group>
      </el-form-item>
      <el-form-item label="接受信息方式：">
        <el-checkbox-group v-model="form.acceptInfoTypeList">
          <el-checkbox
            v-for="item in acceptInfoTypeListFilter"
            :key="item[0]"
            :label="Number(item[0])"
            >{{ item[1] }}</el-checkbox
          >
        </el-checkbox-group>
      </el-form-item>
      <el-form-item label="购物喜好：">
        <el-checkbox-group v-model="form.shoppingInterestList">
          <el-checkbox
            v-for="item in shoppingInterestListFilter"
            :key="item[0]"
            :label="Number(item[0])"
            >{{ item[1] }}</el-checkbox
          >
        </el-checkbox-group>
      </el-form-item>
      <el-form-item label="活动喜好：">
        <el-checkbox-group v-model="form.activeInterestList">
          <el-checkbox
            v-for="item in activeInterestListFilter"
            :key="item[0]"
            :label="Number(item[0])"
            >{{ item[1] }}</el-checkbox
          >
        </el-checkbox-group>
      </el-form-item>
      <el-form-item label="车牌号：">
        <el-input
          v-model="form.carNo"
          placeholder="请输入车牌号"
          maxlength="8"
          class="wd-350 mg-b-5"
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
        <el-input
          v-if="item.fieldType == 11"
          v-model="item[item.codeName]"
          :placeholder="item.placeholder"
          class="input-with-select"
          style="width: 350px"
        >
          <el-select
            slot="prepend"
            v-model="item[`${item.codeName}_${item.fieldType}`]"
            placeholder="请选择"
            style="width: 140px"
          >
            <el-option
              v-for="option in formatSelectContent(item.fieldContent)"
              :key="option.value"
              :label="option.label"
              :value="option.value"
            />
          </el-select>
        </el-input>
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
  isPostalType,
  conveyanceType,
  hobbyList,
  focusInfoList,
  acceptInfoTypeList,
  shoppingInterestList,
  activeInterestList
} from "@/utils/enum.js";

import { getCity } from "@/api/project/index";
import { getIsMember, addMember } from "@/api/user/index";
import {
  validateAge,
  validateidNum,
  validatethirdCardNo,
  validatechildrenCount,
  validateRemark1
} from "@/utils/validate";
import { formatSelectContent, parseCity } from "@/utils/index";
import CityArea from "@/components/user/city";

export default {
  name: "EditUser",
  components: {
    CityArea
  },
  props: {
    userId: {
      type: String | Number,
      default: ""
    },
    mobile: {
      type: String,
      default: ""
    },
    userProfile: {
      type: Object,
      default: {}
    },
    userRemarkList: {
      type: Array,
      default: []
    },
    formrules: {
      type: Object,
      default: () => ({})
    }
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
        isPostal: 0,
        focusInfoList: [],
        acceptInfoTypeList: [],
        shoppingInterestList: [],
        activeInterestList: [],
        checkList: [],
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
        remark20: ""
        // userRemarkList: []
      },
      isCascader: "yes",
      isDisabled: true,
      groupProjects: [],
      myCityAddress: {},
      multipleSelect: {},
      cascaderOptions: {},
      myCascader: {},
      cascaderProps: {
        value: "code",
        label: "name",
        children: "sub"
      },
      rules: {
        age: [
          {
            validator: validateAge,
            required: false,
            trigger: "blur"
          }
        ],
        childrenCount: [
          {
            validator: validatechildrenCount,
            required: false,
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
        thirdCardNo: [
          {
            validator: validatethirdCardNo,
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
      options: [],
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
      activeInterestListFilter: Object.entries(activeInterestList), // 活动喜好
      shoppingInterestListFilter: Object.entries(shoppingInterestList), // 购物喜好
      acceptInfoTypeListFilter: Object.entries(acceptInfoTypeList), // 接受信息方式
      focusInfoListFilter: Object.entries(focusInfoList), // 关注信息
      hobbyListFilter: Object.entries(hobbyList), // 业余爱好
      conveyanceTypeFilter: Object.entries(conveyanceType),
      incomeTypeFilter: Object.entries(incomeType),
      isPostalTypeFilter: Object.entries(isPostalType),
      hasChildrenFilter: Object.entries(hasChildren),
      maritalFilter: Object.entries(marital),
      educationFilter: Object.entries(education),
      credentialsTypeFilter: Object.entries(credentialsType),
      dataSourceFilter: Object.entries(dataSource)
    };
  },
  watch: {
    userProfile(val) {
      this.form = { ...this.form, ...val };
    },
    userRemarkList(val) {
      this.form.userRemarkList = val;
      this.init();
    }
  },
  created() {},
  mounted() {
    this.rules = { ...this.rules, ...this.formrules };
    this.form = { userRemarkList: this.userRemarkList, ...this.form, ...this.userProfile };

    this.init();

    // 初始化不是身份证去掉校验
    const { credentialsType } = this.form;
    if (credentialsType && credentialsType != 1) {
      this.rules.credentials[0].validator = null;
    }

    this.getOptions();
  },
  methods: {
    // 回写省市区
    clear(val) {
      const arr = [];

      for (const key in val) {
        const value = val[key];
        if (value) {
          arr.push(value);
        }
      }
      if (arr.length == 6) {
        this.form.defaultValue = JSON.stringify(val);
        this.$refs.form.clearValidate("cityareaaddress");
      } else {
        this.dialog.form.defaultValue = "";
        this.$refs.form.validateField("cityareaaddress");
      }
    },
    credentialsTypeHandle(val) {
      this.$refs.form.clearValidate("credentials");

      switch (val) {
        case "":
        case 1:
          this.rules.credentials[0].validator = validateidNum(this);
          break;
        default:
          this.rules.credentials[0].validator = null;
          this.form.remark1 = "";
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
      const { path, pathLabels } = node[0];
      cityarea = {
        provinceId: path[0],
        cityId: path[1],
        districtsId: path[2],
        province: pathLabels[0],
        city: pathLabels[1],
        districts: pathLabels[2]
      };
      this.form = { ...this.form, ...cityarea };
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
    getData() {
      const form = { ...this.form };

      // form.userRemarkList = {};
      this.form.userRemarkList.map((item, index) => {
        const val = item[item.codeName];
        if (item.fieldType == 5) {
          form[item.codeName] = item[item.codeName].toString();
        } else if (item.fieldType == 6) {
          form[item.codeName] = item[item.codeName].toString();
        } else if (item.fieldType == 9) {
          form[item.codeName] = this.myCityAddress[item.codeName];
        } else if (item.fieldType == 10) {
          form[item.codeName] = this.myCascader[item.codeName];
        } else if (item.fieldType == 11) {
          const temp = `${item.codeName}_${item.fieldType}`;
          form[item.codeName] = `${item[temp]},${item[item.codeName]}`;
        } else {
          form[item.codeName] = item[item.codeName];
        }
      });

      return form;
    },
    getRefForm() {
      return this.$refs.form;
    },
    formatSelectContent(val) {
      const options = formatSelectContent(val);
      return options;
    },
    parseCity(val) {
      return parseCity(val);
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
      this.userRemarkList.map((item, index) => {
        // if (item.hasDefaultValue) {
        //   this.form.userRemarkList[item.codeName] = String(item.defaultValue);
        // }
        if (item.fieldType == 9) {
          this.myCityAddress[item.codeName] = item.displayValue;
          // this.form.userRemarkList[item.codeName] = this.parseCity(item.defaultValue);
        } else if (item.fieldType == 6) {
          // this.multipleSelect[item.codeName] = [item.defaultValue];
        } else if (item.fieldType == 10) {
          this.cascaderOptions[item.codeName] = JSON.parse(item.fieldContent);
          this.myCascader[item.codeName] = item.displayValue;
          // this.form.userRemarkList[item.codeName] =
          //   item.defaultValue == null ? [] : item.defaultValue.split(",");
        }
      });
    },
    initIsPostal() {
      this.form.isPostal = 0;
    },
    credentialsChange(val) {
      // 当输入的是身份证时
      // if (this.form.credentialsType == 1) {
      //   this.form.remark1 = val.substring(12, 18);
      // }
    },
  }
};
</script>
