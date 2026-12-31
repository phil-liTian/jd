<template>
  <div>
    <Info
      @infoCurHandle="infoCurHandle"
      :stepnum="2"
      :isEdit="isEdit"
      v-show="isShowResult"
      :result="result"
      :isSecondEdit="isSecondEdit"
      ref="childForm"
    ></Info>
    <ProdDetail v-show="!isShowResult && showProd" @handleMethod="handleShowProd" :stepnum="2"></ProdDetail>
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
      ref="form"
      :model="form"
      :rules="rules"
      label-width="230px"
      size="large"
      v-show="!isShowResult"
    >
      <el-form-item label="运营区域 :" prop="optAreaId">
        <el-select
          v-model="form.optAreaId"
          placeholder="请选择运营区域"
          class="wd-500"
          clearable=""
          @change="chooseOptAreaId"
        >
          <el-option
            v-for="item in optAreaIdOptions"
            :key="item.code"
            :label="item.name"
            :value="Number(item.code)"
          />
        </el-select>
      </el-form-item>
      <el-form-item label="运营片区 :" prop="optAreaCityId" v-show="form.optAreaId == 3">
        <el-select
          v-model="form.optAreaCityId"
          placeholder="请选择运营片区"
          class="wd-500"
          @visible-change="$forceUpdate()"
        >
          <el-option
            v-for="item in optAreaCityIdOptions"
            :key="item.code"
            :label="item.name"
            :value="Number(item.code)"
          />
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
        <el-button type="primary" @click.prevent="adoptHandle">通过</el-button>
      </el-form-item>
    </el-form>
  </div>
</template>
<script>
import Info from "./info";
import ProdDetail from "./prodDetail";
import { approveMallApply } from "@/api/mallapply";
import { getMultipleBasicData } from "@/api/service";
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
    let checkOptAreaCityId = (rule, value, callback) => {
      if (this.form.optAreaId == 3) {
        if (!value) {
          callback(new Error("请选择运营片区"));
        }
      }
      callback();
    };
    return {
      isEdit: false,
      form: {},
      showProd:false,
      isShowResult: true,
      isShowButton: true,
      isSecondEdit: false,
      optAreaIdOptions: [],
      optAreaCityIdOptions: [],
      rules: {
        optAreaId: [{ required: true, message: "请选择运营区域", trigger: "blur" }],
        optAreaCityId: [
          {
            required: true,
            message: "请选择运营片区",
            trigger: "blur",
            validator: checkOptAreaCityId
          }
        ]
      }
    };
  },
  mounted() {
    this.getMultipleBasicData();
  },
  methods: {
    async getMultipleBasicData() {
      // 1-运营区域 12-运营片区
      let req = { codeArray: [1, 12] };
      let res = await getMultipleBasicData(req);
      this.optAreaIdOptions = res.d.data["1"] || {};
      this.optAreaCityIdOptions = res.d.data["12"] || {};
    },
    chooseOptAreaId(value) {
      if (value != 3) {
        this.form.optAreaCityId = null;
        this.form.optAreaCity = null;
      }
    },
    handleShowProd(val){
      this.showProd = val;
    },
    adoptHandle() {
      this.form = Object.assign(this.$refs.childForm.form, this.form);
      this.form.auditStatus = "1";

      var optAreaIdItem = this.optAreaIdOptions.find(item => item.code == this.form.optAreaId);
      var optAreaCityIdItem = this.optAreaCityIdOptions.find(
        item => item.code == this.form.optAreaCityId
      );

      if (optAreaIdItem != null) {
        this.form.optArea = optAreaIdItem.name;
      }

      if (optAreaCityIdItem != null) {
        this.form.optAreaCity = optAreaCityIdItem.name;
      }

      this.$refs.form.validate(async valid => {
        if (!valid) {
          return;
        }

        let res = await approveMallApply(this.form);
        this.resultCallback(res);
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
    nextHandle() {
      this.isShowResult = false;
      this.isShowButton = false;
      this.isEdit = false;
      this.isSecondEdit = false;
    },
    infoCurHandle() {
      this.isEdit = false;
      this.isSecondEdit = false;
      this.isShowButton = true;
      this.$emit("curHandle", 2);
    }
  }
};
</script>