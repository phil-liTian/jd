<template>
  <div class="app-container">
    <div class="pg-box">
      <page-head :name="$route.meta.title" :link="-1"></page-head>
      <div class="pg-con-box">
        <div class="pg-edit-box wd-1050">
          <el-form ref="form" :model="form" :rules="rules" label-width="170px" size="large">
            <el-form-item label="项目id">{{ form.id }}</el-form-item>
            <el-form-item label="项目名称" prop="pjName">
              <el-input
                v-model.trim="form.pjName"
                placeholder="请输入项目名称"
                class="wd-500 mg-b-5"
                maxlength="25"
                @input="inputHandle"
                clearable
              ></el-input>
            </el-form-item>
            <el-form-item label="所在城市" prop="cityareaaddress">
              <CityArea :city="cityAddress" ref="cityarea" @clear="clear" />
            </el-form-item>
            <!-- <el-form-item label="所在城市" prop="citys" v-if="isCascader">
              <el-cascader
                ref="cascader"
                :props="props"
                v-model="form.citys"
                clearable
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
            <el-form-item label="项目归属集团">
              {{ someset.groupName }}（id:{{ someset.groupId }}）
              <span
                class="radio-tip mg-l-10"
              >不可修改，如需调整请联系研发</span>
            </el-form-item>
            <el-form-item label="项目归属会员池">
              {{ someset.memberPoolName }}（id:{{ someset.memberPoolId }}）
              <span
                class="radio-tip mg-l-10"
              >不可修改，如需调整请联系研发</span>
            </el-form-item>
            <el-form-item label="项目归属积分池">
              {{ someset.bonusPoolName }}（id:{{ someset.bonusPoolId }}）
              <span
                class="radio-tip mg-l-10"
              >不可修改，如需调整请联系研发</span>
            </el-form-item>
            <el-form-item>
              <el-button
                type="primary"
                @click="onSubmit"
                size="large"
                :disabled="!checkPermission('ProjectEdit')"
              >提交</el-button>
              <el-button size="large" @click="goBack">取消</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>
    </div>
  </div>
</template>
<script>
import { mapGetters } from "vuex";
import { updateProject, getProjectDetail, getCity,getAllInterMobileCodeList, } from "@/api/project/index";
import CityArea from "@/components/user/city";
export default {
  components: {
    CityArea,
  },
  data() {
    return {
      form: {
        id: "",
        pjName: "",
        province: "",
        provinceId: "",
        city: "",
        cityId: "",
        districts: "",
        districtsId: "",
        address: "",
        projectType: "",
        pjDesc: "", 
        supportInterMobile:0,
        interMobileList:"",
      },
      provinces: [{}],
      addressArr: [],
      isCascader: "",
      citys: [],
      someset: {},
      rules: {
        cityareaaddress: [
          { required: true, message: "请选择城市", trigger: "foucus" },
        ],
        pjName: [
          { required: true, message: "请输入项目名称", trigger: "foucus" },
        ],
        city: [{ required: true, message: "请选择城市", trigger: "foucus" }],
        address: [
          { required: true, message: "请输入项目地址", trigger: "foucus" },
        ],
        projectType: [
          { required: true, message: "请选择项目类型", trigger: "foucus" },
        ],
      },
      isDisabled: false,
      cityAddress: {},
      canSelectInterMobileCodeList: [],
      selectedInterCodeValueList:[],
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
    };
  },
  computed: {
    ...mapGetters(["projectId"]),
  },
  mounted() {
    let { projectId } = this;
    this.form.id = projectId;

    this.getProjectDetail();
    this.getAllInterMobileCodeList();
  },
  methods: {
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
    inputHandle(value) {
      //console.log(value, "fdb");
    },
    cityChangeHandle(result) {
      let node = this.$refs.cascader.getCheckedNodes();
      if (!node.length) {
        this.isCascader = "";
        this.form.citys = [];
        setTimeout(() => {
          this.isCascader = Math.random();
        });
        return;
      }
      let { path, pathLabels } = node[0],
        citys = {
          provinceId: path[0],
          cityId: path[1],
          districtsId: path[2],
          province: pathLabels[0],
          city: pathLabels[1],
          districts: pathLabels[2],
        };
      this.form.citys = [citys.provinceId, citys.cityId, citys.districtsId];
    },
    //获取项目详情
    getProjectDetail() {
      let { id } = this.form;
      getProjectDetail({ id }).then((result) => {
        let {
          address,
          pjName,
          projectType,
          pjDesc,
          province,
          provinceId,
          city,
          cityId,
          districts,
          districtsId,
          supportInterMobile,
          interMobileList,
          ...someset
        } = result.data;
        this.form = {
          ...this.form,
          address,
          pjName,
          city,
          projectType,
          pjDesc,
          interMobileList
        };

        this.cityAddress = {
          province,
          provinceId,
          city,
          cityId,
          districts,
          districtsId,
        };
        this.someset = someset;
        this.form.supportInterMobile=supportInterMobile?1:0;
        this.form.citys = [provinceId, cityId, districtsId];
        this.isCascader = Math.random();
      });
    },
    //修改项目信息
    onSubmit() {
      let { cityareaaddress, ...data } = this.form;
      const interMobileList= this.selectedInterCodeValueList.length? this.selectedInterCodeValueList.join(","):"";
      data.interMobileList=interMobileList;
      this.$refs.form.validate((valid) => {
        if (!valid) {
          return false;
        }
        this.isDisabled = true;

        updateProject(data).then((res) => {
          let { bizCode, msg } = res;
          this.isDisabled = false;

          if (bizCode == 1) {
            this.$message({
              message: "提交成功",
              duration: 2000,
              type: "success",
              onClose: () => {
                // this.$store.dispatch("app/deleteComponent", "projectList");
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
      const keytime = this.$route.query.keytime;
      this.$router.push({
        name: "projectList",
        query: { keytime },
      });
    },
     //获取所有的国际手机号code
    getAllInterMobileCodeList() {
      getAllInterMobileCodeList({}).then((res) => {
        let { data } = res || {};
        let allInterMobileCodeList = data;
        if(this.form.interMobileList!=null && this.form.interMobileList!==""){
           this.selectedInterCodeValueList =this.form.interMobileList.split(',');
        }
       
        allInterMobileCodeList.forEach(top => {
            this.canSelectInterMobileCodeList.push({
                key: top.id+"",
                label: '+'+top.code+'('+top.name+')',
                });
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
</style>
