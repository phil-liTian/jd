<template>
  <div>
    <Info
      @infoCurHandle="infoCurHandle"
      :stepnum="3"
      :isEdit="isEdit"
      v-show="isShowResult"
      :result="result"
      :isSecondEdit="isSecondEdit"
      ref="childForm"
    ></Info>
    <!-- <ProdDetail v-show="showProd" @handleMethod="handleProdEnable"></ProdDetail> -->
    <ProdDetail
      v-show="!isShowResult && showProd"
      @handleMethod="handleShowProd"
      :stepnum="2"
    ></ProdDetail>
    <el-form
      style="width: 1200px; margin: 0 auto"
      label-width="230px"
      size="large"
      v-show="isShowButton"
    >
      <el-form-item>
        <el-button type="primary" @click.prevent="editHandle">编辑</el-button>
        <el-button type="primary" @click.prevent="nextHandle">审核</el-button>
      </el-form-item>
    </el-form>
    <el-form
      style="width: 1200px; margin: 0 auto"
      ref="form"
      :model="form"
      :rules="rules"
      label-width="230px"
      size="large"
      v-show="!isShowResult"
    >
      <el-form-item label="项目经理 :" prop="projectManagerVal">
        <el-select v-model="form.projectManagerVal" placeholder="请输入项目经理" clearable filterable class="wd-500" @change="handleCus">
          <el-option v-for="item in custManagerOptions"
            :key="item.id"
            :label="`[${item.name}]${item.realName|| item.nickName}`"
            :value="`${item.id}__${item.name}__${item.realName|| item.nickName}`">
          </el-option>
        </el-select>
      </el-form-item>
      <el-form-item label="项目类型 :" prop="projectGroupType">
        <el-radio-group v-model="form.projectGroupType" @change="chooseGroupType">
          <el-radio :label="1">单项目</el-radio>
          <el-radio :label="2">集团项目</el-radio>
        </el-radio-group>
      </el-form-item>
      <el-form-item label="所属集团 :" prop="groupId" v-show="form.projectGroupType == 2">
        <el-select
          v-model="form.groupId"
          class="wd-500"
          clearable
          placeholder="请选择所属集团"
          filterable
          @visible-change="$forceUpdate()"
        >
          <el-option
            v-for="item in groupList"
            :key="item.id"
            :label="'[' + item.id + ']' + item.name"
            :value="item.id"
          />
        </el-select>
      </el-form-item>
      <el-form-item label="CRM类型 :" prop="crmType" v-show="form.projectGroupType == 1">
        <el-radio-group v-model="form.crmType">
          <!-- <el-radio :label="1">云CRM1.0</el-radio> -->
          <el-radio :label="3">云CRM2.0</el-radio>
          <el-radio :label="6">云CRM3.0</el-radio>
          <el-radio :label="4">私有化CRM2.0</el-radio>
          <el-radio :label="5">私有化CRM3.0</el-radio>
          <el-radio :label="2">第三方CRM</el-radio>
        </el-radio-group>
      </el-form-item>
      <el-form-item label="审核意见 :" prop="approveRemark">
        <el-input
          type="textarea"
          v-model="form.approveRemark"
          clearable
          placeholder="请输入审核意见"
          class="wd-500"
        ></el-input>
      </el-form-item>
      <el-form-item>
        <el-button type="primary" @click.prevent="viewHandle">查看详情</el-button>
        <el-button type="primary" @click.prevent="rejectHandle">驳回</el-button>
        <el-button type="primary" @click.prevent="adoptHandle">通过</el-button>
      </el-form-item>
    </el-form>
  </div>
</template>
<script>
import Info from "./info";
import ProdDetail from "./prodDetail";
import { approveMallApply } from "@/api/mallapply";
import { getGroupBriList, getCmsUserList } from "@/api/service";
export default {
  components: {
    Info,
    ProdDetail
  },
  props: {
    curactive: {
      type: Number | String,
      default: ""
    },
    result: {
      type: Object,
      default: () => ({})
    }
  },
  data() {
    let checkGroupType = (rule, value, callback) => {
      if (this.form.projectGroupType == 2) {
        if (!value) {
          callback(new Error("请选择所属集团"));
        }
      }
      callback();
    };
    let checkCrmType = (rule, value, callback) => {
      if (this.form.projectGroupType == 1) {
        if (!value) {
          callback(new Error("请选择CRM类型"));
        }
      }
      callback();
    };
    return {
      groupList: [],
      form: {
        projectManagerVal: '',
        projectManager: "",
        projectManagerId: "",
        projectManagerName: "",
        projectGroupType: "",
        groupId: "",
        groupName: "",
        crmType: "",
        approveRemark: ""
      },
      isShowResult: true,
      isShowButton: true,
      isEdit: false,
      isSecondEdit: false,
      showProd: false,
      prodEnable: false,
      rules: {
        projectManagerVal: [{ required: true, message: "请输入项目经理", trigger: "blur" }],
        projectGroupType: [{ required: true, message: "请选择项目类型", trigger: "change" }],
        crmType: [
          { required: true, message: "请选择CRM类型", trigger: "change", validator: checkCrmType }
        ],
        groupId: [
          {
            required: true,
            message: "请选择所属集团",
            trigger: "change",
            validator: checkGroupType
          }
        ]
      },
      custManagerOptions: []
    };
  },
  mounted() {
    this.getGroupList();
    this.getCmsUserList()
  },
  methods: {
    async getCmsUserList() {
      const res = await getCmsUserList({})
      if(res.m === 1 && res.d?.data) {
        this.custManagerOptions = res.d.data
      }
    },
    handleCus(val) {
      if(val) {
        if(val.split('__').length > 2) {
          this.form.projectManager = val.split('__')[1]
          this.form.projectManagerId = val.split('__')[0]
          this.form.projectManagerName = val.split('__')[2]
        }else {
          this.form.projectManager = val
        }
      }
    },
    async getGroupList() {
      let submitdata = {};
      let res = await getGroupBriList(submitdata);
      this.groupList = res.d.data || {};
    },
    chooseGroupType(value) {
      if (value == 1) {
        this.form.groupId = null;
        this.form.groupName = null;
      } else if (value == 2) {
        this.form.crmType = null;
      }
    },
    handleProdEnable(val) {
      this.prodEnable = val;
    },
    handleShowProd(val) {      
      this.showProd = val;
    },
    adoptHandle() {
      this.$refs.form.validate(async valid => {
        if (!valid) {
          return;
        }

        this.form = Object.assign(this.$refs.childForm.form, this.form);
        this.form.auditStatus = "1";

        var groupItem = this.groupList.find(item => item.id == this.form.groupId);
        if (groupItem != null) {
          this.form.groupName = groupItem.name;
        }

        let res = await approveMallApply(this.form);
        if (res.m == 1 && res.d.bizCode == 1 && this.prodEnable) {
          this.showProd = true;
        } else {
          this.resultCallback(res);
        }
      });
    },
    async rejectHandle() {
      this.form = Object.assign(this.$refs.childForm.form, this.form);
      this.form.auditStatus = "2";
      let res = await approveMallApply(this.form);
      this.resultCallback(res);
    },
    resultCallback(res, info) {
      let { bizCode, msg } = res.d || {};
      if (bizCode == 1) {
        this.$message.success(info == null ? "成功" : info);
        this.$router.push({
          name: "mallApplyList",
          query: { a: "1" }
        });
      } else {
        this.$message.error(msg);
      }
    },
    nextHandle() {
      this.isShowResult = false;
      this.isShowButton = false;
      this.isEdit = false;
      this.isSecondEdit = false;
    },
    viewHandle() {
      this.isShowResult = true;
      this.isShowButton = true;
      this.isSecondEdit = false;
    },
    editHandle() {
      this.isEdit = true;
      this.isShowButton = false;
      this.isSecondEdit = true;
    },
    infoCurHandle() {
      this.isEdit = false;
      this.isSecondEdit = false;
      this.isShowButton = true;
      this.$emit("curHandle", 3);
    }
  }
};
</script>