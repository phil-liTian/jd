<template>
  <div>
    <Info
      @infoCurHandle="infoCurHandle"
      :stepnum="4"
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
      <el-form-item label="运营经理 :" prop="custManagerVal">
        <el-select v-model="form.custManagerVal" placeholder="请输入运营经理" clearable filterable class="wd-500" @change="handleCus">
          <el-option v-for="item in custManagerOptions"
            :key="item.id"
            :label="`[${item.name}]${item.realName|| item.nickName}`"
            :value="`${item.id}__${item.name}__${item.realName|| item.nickName}`">
          </el-option>
        </el-select>
        
      </el-form-item>
      <el-form-item label="审核意见 :" prop="approveRemark">
        <el-input
          type="textarea"
          v-model="form.approveRemark"
          clearable
          placeholder="请输入审核意见"
          class="wd-500"
          maxlength="200"
        ></el-input>
      </el-form-item>
      <el-form-item>
        <el-button type="primary" @click.prevent="viewHandle">查看详情</el-button>
        <el-button type="primary" @click.prevent="rejectHandle">驳回</el-button>
        <el-button type="primary" :disabled="preventDuplicate" @click.prevent="adoptHandle"
          >通过</el-button
        >
      </el-form-item>
    </el-form>
  </div>
</template>
<script>
import Info from "./info";
import ProdDetail from "./prodDetail";
import { approveMallApply } from "@/api/mallapply";
import { getCmsUserList } from "@/api/service";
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
    return {
      form: {
        custManager: '',
        custManagerId: '',
        custManagerName: '',
        custManagerVal: '',
      },
      isEdit: false,
      isShowResult: true,
      isShowButton: true,
      isSecondEdit: false,
      rules: {
        custManagerVal: [{ required: true, message: "请输入运营经理", trigger: "change" }]
      },
      showProd: false,
      prodEnable: false,
      // 防止重复提交
      preventDuplicate: false,
      custManagerOptions: []
    };
  },
  mounted() {
    // this.getCmsUserList()
  },
  watch: {
    result(val) {
      if(val.optArea) {
        this.getCmsUserList({areaName: val.optArea})
      }else {
        this.getCmsUserList({})
      }
    }
  },
  methods: {
    async getCmsUserList(areaName) {
      const res = await getCmsUserList(areaName)
      if(res.m === 1 && res.d?.data) {
        this.custManagerOptions = res.d.data
      }
    },
    handleCus(val) {
      if(val) {
        if(val.split('__').length > 2) {
          this.form.custManager = val.split('__')[1]
          this.form.custManagerId = val.split('__')[0]
          this.form.custManagerName = val.split('__')[2]
        }else {
          this.form.custManager = val
        }
      }
    },
    handleShowProd(val) {
      this.showProd = val;
    },
    adoptHandle() {
      this.form = Object.assign(this.$refs.childForm.form, this.form);
      this.form.auditStatus = "1";

      this.$refs.form.validate(async valid => {
        if (!valid) {
          return;
        }

        // 防止重复提交
        this.preventDuplicate = true;

        let res = await approveMallApply(this.form);
        if (res.m == 1 && res.d.bizCode == 1 && this.prodEnable) {
          this.showProd = true;
        } else {
          this.resultCallback(res);
        }
                
        this.preventDuplicate = false;
      });
    },
    handleProdEnable(val) {
      this.prodEnable = val;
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
      this.$emit("curHandle", 4);
    }
  }
};
</script>