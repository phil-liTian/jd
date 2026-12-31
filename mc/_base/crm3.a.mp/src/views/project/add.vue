<template>
  <div class="app-container">
    <div class="pg-box">
      <page-head :name="$route.meta.title" :link="-1"></page-head>
      <div class="pg-con-box">
        <div class="pg-edit-box wd-1050">
          <el-form ref="form" :model="form" :rules="rules" label-width="170px" size="large">
            <el-form-item label="项目名称" prop="pjName">
              <el-input
                v-model.trim="form.pjName"
                placeholder="请输入项目名称"
                class="wd-500 mg-b-5"
                maxlength="25"
                clearable
                @input="pjNameHandle"
              ></el-input>
            </el-form-item>
            <el-form-item label="正式or测试" prop="isTest">
              <el-radio-group v-model.number="form.isTest">
                <el-radio :label="0">正式</el-radio>
                <el-radio :label="1" class="radio-item">测试</el-radio>
              </el-radio-group>
            </el-form-item>

            <el-form-item label="所在城市" prop="cityareaaddress">
              <CityArea ref="cityarea" :city="{}" @clear="clear" />
            </el-form-item>
            <!-- <el-form-item label="所在城市" prop="province">
              <el-cascader
                ref="cascader"
                :props="props"
                v-model="cityaddress"
                class="wd-500"
                @change="cityChangeHandle"
              ></el-cascader>
            </el-form-item>-->
            <el-form-item label="项目地址" prop="address">
              <el-input
                v-model.trim="form.address"
                placeholder="请输入项目地址"
                class="wd-500 mg-b-5"
                maxlength="50"
                clearable
              ></el-input>
            </el-form-item>
            <el-form-item label="项目类型" prop="projectType">
              <el-radio-group v-model.number="form.projectType">
                <el-radio :label="1">购物中心</el-radio>
                <el-radio :label="2" class="radio-item">写字楼</el-radio>
                <el-radio :label="3" class="radio-item">住宅</el-radio>
                <el-radio :label="4" class="radio-item">酒店</el-radio>
                <el-radio :label="5" class="radio-item">其他</el-radio>
              </el-radio-group>
            </el-form-item>
            <el-form-item label="简介">
              <el-input
                type="textarea"
                v-model.trim="form.pjDesc"
                placeholder="请输入备注"
                maxlength="150"
                rows="5"
                class="wd-500"
              ></el-input>
            </el-form-item>
            <el-form-item label="是否支持国际手机号" prop="supportInterMobile">
                  <div class="" style="width:1200px">
                    <el-switch
                      v-model="form.supportInterMobile"
                      
                      :inactive-value="0"
                      :active-value="1"
                    />
                  <template v-if="form.supportInterMobile">
                    <el-transfer
                      v-model="selectedInterCodeValueList"
                      filterable
                     
                      :titles="['可选国际区号', '支持的国际区号']"
                      filter-placeholder=""
                      :data="canSelectInterMobileCodeList"
                    />
                  </template>
                  
                  </div>
            </el-form-item>

            <el-form-item label="是否集团项目" prop="isGroup">
              <el-radio-group v-model.number="form.isGroup" @change="isGroupHandle">
                <el-radio :label="0">非集团项目</el-radio>
                <el-radio :label="1" class="radio-item">集团项目</el-radio>
              </el-radio-group>
            </el-form-item>

            <el-form-item label="选择集团" prop="groupId" v-if="isShow" class="mg-b-10">
              <el-select
                v-model="groupValue"
                clearable
                filterable
                class="wd-500"
                placeholder="请选择集团"
                @change="groupChangeHandle"
              >
                <el-option
                  v-for="item in groupList"
                  :key="item.id"
                  :value="item"
                  value-key="id"
                  :label="item.name"
                ></el-option>
              </el-select>
            </el-form-item>
            <el-form-item v-if="isShow" class="mg-b-0">
              没有对应的集团？
              <el-link type="primary" @click="createGroup">去创建一个</el-link>
            </el-form-item>

            <template v-if="businessPoolType == 1">
              <el-form-item label="会员积分池:" v-if="memberbonusPool.length">
                {{
                memberbonusPool[0].name
                }}
              </el-form-item>
              <el-form-item class="mg-b-0" v-if="!memberbonusPool.length">
                没有对应的会员积分池？
                <el-link type="primary" @click="createPool">去创建一个</el-link>
              </el-form-item>
            </template>
            <template v-if="businessPoolType == 2">
              <el-form-item label="会员池" prop="memberPoolId" class="mg-b-10">
                <el-select
                  v-model="memberPoolValue"
                  clearable
                  filterable
                  class="wd-500"
                  placeholder="请选择"
                  @change="memberPoolHandle"
                >
                  <el-option
                    v-for="item in memberPool"
                    :key="item.id"
                    :value="item"
                    :label="item.name"
                  ></el-option>
                </el-select>
              </el-form-item>
              <el-form-item class="mg-b-0">
                没有对应的会员池？
                <el-link type="primary" @click="createPool">去创建一个</el-link>
              </el-form-item>
              <el-form-item
                label="积分池:"
                class="mg-b-10"
                v-if="memberPoolType == 3"
              >{{ memberPoolValue }}</el-form-item>
              <template v-else>
                <el-form-item label="积分池" prop="bonusPoolId" class="mg-b-10">
                  <el-select
                    v-model="form.bonusPoolId"
                    clearable
                    filterable
                    class="wd-500"
                    placeholder="请选择"
                  >
                    <el-option
                      v-for="item in bonusPool"
                      :key="item.id"
                      :value="item.id"
                      :label="item.name"
                    ></el-option>
                  </el-select>
                </el-form-item>
                <el-form-item v-if="isShow">
                  没有对应的积分池？
                  <el-link type="primary" @click="createPool">去创建一个</el-link>
                </el-form-item>
              </template>
            </template>

            <el-form-item label="会员积分池名称" prop="businessPoolName" v-if="businessPoolType == 3">
              <el-input
                v-model="form.businessPoolName"
                placeholder="请输入会员积分池名称"
                maxlength="25"
                class="wd-500 mg-b-5"
                clearable
              ></el-input>
            </el-form-item>
            <el-form-item class="mg-t-25">
              <el-button type="primary" @click="onSubmit" size="large">提交</el-button>
              <el-button size="large" @click="goBack">取消</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
  </div>
</template>
<script>
import {
  addProject,
  getGroupList,
  getCity,
  getGroupPool,
  getAllInterMobileCodeList,
} from "@/api/project/index";
import CityArea from "@/components/user/city";
import storage from "@/utils/storage";

export default {
  components: {
    CityArea,
  },
  data() {
    return {
      form: {
        pjName: "",
        province: "",
        provinceId: "",
        city: "",
        cityId: "",
        districts: "",
        districtsId: "",
        address: "",
        projectType: 1,
        pjDesc: "",
        isGroup: "",
        groupId: "",
        memberPoolId: "",
        bonusPoolId: "",
        businessPoolName: "",
        cityareaaddress: "",
        isTest: 0,
        supportInterMobile:0,
        interMobileList:"",
      },
      cityaddress: "",
      canSelectInterMobileCodeList: [],
      selectedInterCodeValueList:[],
      rules: {
        cityareaaddress: [
          { required: true, message: "请选择城市", trigger: "foucus" },
        ],
        province: [
          { required: true, message: "请选择城市", trigger: "foucus" },
        ],
        pjName: [
          { required: true, message: "请输入项目名称", trigger: "foucus" },
        ],
        address: [
          { required: true, message: "请输入项目地址", trigger: "foucus" },
        ],
        isTest: [
          { required: true, message: "请选择正式or测试", trigger: "foucus" },
        ],
        projectType: [
          { required: true, message: "请选择项目类型", trigger: "foucus" },
        ],
        isGroup: [
          { required: true, message: "请选择是否集团项目", trigger: "blur" },
        ],
        groupId: [{ required: true, message: "请选择集团", trigger: "foucus" }],
        memberPoolId: [
          { required: true, message: "请选择会员池", trigger: "foucus" },
        ],
        bonusPoolId: [
          { required: true, message: "请选择积分池", trigger: "foucus" },
        ],
        businessPoolName: [
          {
            required: true,
            message: "请输入会员积分池名称",
            trigger: "foucus",
          },
        ],
      },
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
      isShow: false,
      //集团所属类型
      businessPoolType: "",
      //会员池类型  "1": "会员池","2": "积分池","3": "会员积分池",
      memberPoolType: "",
      groupValue: "",
      memberPoolValue: "",
      groupList: [],
      memberbonusPool: [{}],
      memberPool: [],
      bonusPool: [],
    };
  },
  mounted() {
    this.getGroupList();
    this.getAllInterMobileCodeList();
  },
  methods: {
    //去创建集团
    createGroup() {
      this.$router.push({
        name: "addGroup",
      });
    },
    //去创建业务池
    createPool() {
      this.$router.push({
        name: "addPool",
      });
    },
    //项目名称输入的时候，如果选择集团是单独会员积分，就把项目名称赋值会员积分池名称
    pjNameHandle() {
      let { businessPoolType } = this;
      if (businessPoolType == 3) {
        this.pjNameInput();
      }
    },
    pjNameInput() {
      let { pjName } = this.form;
      this.form.businessPoolName = pjName;
    },
    getGroupList() {
      getGroupList({}).then((result) => {
        this.groupList = result.data || [];
      });
    },
    cityChangeHandle(result) {
      let node = this.$refs.cascader.getCheckedNodes(),
        { path, pathLabels } = node[0],
        cityaddress = {
          provinceId: path[0],
          cityId: path[1],
          districtsId: path[2],
          province: pathLabels[0],
          city: pathLabels[1],
          districts: pathLabels[2],
        };
      this.form = { ...this.form, ...cityaddress };
    },
    isGroupHandle(value) {
      this.isShow = value == 1 ? true : false;
      this.form.groupId = "";
      this.groupValue = "";
      this.businessPoolType = "";
    },
    memberPoolHandle(item) {
      let { id, name, businessType } = item;
      this.memberPoolValue = name;
      this.memberPoolType = businessType;
      this.form.memberPoolId = id;
      if (businessType == 3) {
        this.form.bonusPoolId = id;
      } else {
        this.form.bonusPoolId = "";
      }
    },
    groupChangeHandle(item) {
      let { id: groupId = "", businessPoolType, name } = item;

      this.groupValue = name;
      this.businessPoolType = businessPoolType;
      this.form.groupId = groupId;
      this.$refs.form.clearValidate([
        "memberPoolId",
        "bonusPoolId",
        "businessPoolName",
      ]);

      getGroupPool({
        groupId,
      }).then((res) => {
        let businessPoolText = {
            1: "会员池",
            2: "积分池",
            3: "会员积分池",
          },
          { data } = res;

        this.form.bonusPoolId = "";
        this.form.memberPoolId = "";
        //businessPoolType 集团所属类型1-会员积分池统一,2-会员积分池分开,3-每个项目独享会员积分体系
        if (businessPoolType == 1) {
          this.memberbonusPool = data.length ? data : [{}];
          this.form.bonusPoolId = data[0] && data[0].id;
          this.form.memberPoolId = data[0] && data[0].id;
        }
        if (businessPoolType == 2) {
          this.memberPool = data.filter((item) => {
            return item.businessType == 1 || item.businessType == 3;
          });

          this.bonusPool = data.filter((item) => {
            return item.businessType == 2;
          });
        }
        if (businessPoolType == 3) {
          this.pjNameInput();
        }
      });
    },
    clear(val) {
      let arr = [];

      for (let key in val) {
        let value = val[key];
        if (value) {
          arr.push(value);
        }
      }

      if (arr.length == 6) {
        this.form.cityareaaddress = val;
        this.$refs.form.clearValidate("cityareaaddress");
      } else {
        this.form.cityareaaddress = "";
        this.$refs.form.validateField("cityareaaddress");
      }

      this.form = { ...this.form, ...val };
    },
    onSubmit() {
      let { cityareaaddress, ...data } = this.form;
      const interMobileList= this.selectedInterCodeValueList.length? this.selectedInterCodeValueList.join(","):"";
      data.interMobileList=interMobileList;
      this.$refs.form.validate((valid) => {
        if (!valid) {
          return false;
        }
        addProject(data).then((res) => {
          let { bizCode, msg } = res;
          if (bizCode == 1) {
            this.$message({
              message: "提交成功",
              duration: 2000,
              type: "success",
              onClose: () => {
                storage.remove("groupsLength");
                storage.remove("groupsData");
                this.goBack();
              },
            });
          } else {
            this.$message({
              message: msg,
              type: "warning",
            });
          }
        });
      });
    },
    goBack() {
      this.$router.push({
        name: "projectList",
      });
    },
     //获取所有的国际手机号code
    getAllInterMobileCodeList() {
      getAllInterMobileCodeList({}).then((res) => {
        
        let { data } = res || {};
        let allInterMobileCodeList = data;
        let isSelectedInterMobileCodeIDList = [];
        if(this.form.interMobileList!=null && this.form.interMobileList!==""){
           isSelectedInterMobileCodeIDList =this.form.interMobileList.split(',');
        }
       
        allInterMobileCodeList.forEach(top => {
          if(isSelectedInterMobileCodeIDList.includes(top.id)){
            this.selectedInterCodeValueList.push({
                key: top.id,
                label: '+'+top.code+'('+top.name+')',
                });
          }else{
            this.canSelectInterMobileCodeList.push({
                key: top.id,
                label: '+'+top.code+'('+top.name+')',
                });
          }
        });

      });
    },
  },
};
</script>
<style scoped>
.radio-tip {
  font-size: 14px;
  color: #ccc;
}
.hide {
  display: none;
}
</style>
