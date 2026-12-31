<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1 style="font-size: 18px">黑金卡车牌绑定配置</h1>
      </div>
      <div class="mg-search-box">
        <el-form ref="form" :model="form" label-width="170px" :rules="rules">
          <el-form-item label="车牌绑定数" prop="BindCarNumber">
            <el-input
              v-model.number="form.BindCarNumber"
              placeholder="请输入"
              type="number"
              min="1"
              style="width: 200px"
            ></el-input>
            <span>个</span>
            <div style="color: #737373; margin-top: 5px">
              一个黑金卡账号下最多可绑定的车牌数量（与商场自身车牌绑定配置各自独立校验）
            </div>
          </el-form-item>
          <el-form-item label="每年车牌添加次数" prop="YearNumberLimited">
            <el-input
              v-model.number="form.YearNumberLimited"
              placeholder="请输入"
              type="number"
              min="1"
              style="width: 200px"
            ></el-input>
            <span>次</span>
            <div style="color: #737373; margin-top: 5px">
              黑金卡用户每年添加车牌次数限制，达到限制后当年不能再添加车牌（与商场自身车牌绑定配置各自独立校验）
            </div>
          </el-form-item>
          <el-form-item label="每车牌绑定人数" prop="PlateNoBindUserNumberLimited">
            <el-input
              v-model.number="form.PlateNoBindUserNumberLimited"
              placeholder="请输入"
              type="number"
              min="1"
              style="width: 200px"
            ></el-input>
            <span>人</span>
            <div style="color: #737373; margin-top: 5px">
              车牌绑定人数限制，达到限制后该车牌不能绑定新的黑金卡用户（与商场自身车牌绑定配置各自独立校验）
            </div>
          </el-form-item>
        </el-form>
        <el-divider></el-divider>
        <div class="top20">
          <el-button type="primary" @click="saveConfig()" round>完成</el-button>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { updateXtdBindCarSetting, getXtdBindCarSetting } from "@/api/xtd-api";

import { mapGetters } from "vuex";

export default {
  components: {},
  data() {
    return {
      rules: {
        BindCarNumber: [
          { required: true, message: "请输入车牌绑定数", trigger: "blur" },
          { type: "number", min: 1, message: "车牌绑定数不能小于1", trigger: "blur" }
        ],
        YearNumberLimited: [
          { required: true, message: "请输入每年车牌添加次数", trigger: "blur" },
          { type: "number", min: 1, message: "每年车牌添加次数不能小于1", trigger: "blur" }
        ],
        YearPlateNoBindUserNumberLimited: [
          { required: true, message: "请输入每车牌绑定人数", trigger: "blur" },
          { type: "number", min: 1, message: "每车牌绑定人数不能小于1", trigger: "blur" }
        ]
      },
      form: {}
    };
  },
  methods: {
    saveConfig() {
      this.$refs.form.validate(valid => {
        if (valid) {
          //save
          updateXtdBindCarSetting({ ...this.form }).then(res => {
            if (res.m === 1) {
              this.$message.success("操作成功");
            } else {
              this.$message.error(res.e);
            }
          });
        } else {
          return false;
        }
      });
    },
    getConfig() {
      getXtdBindCarSetting({ ...this.form }).then(res => {
        if (res.d && res.d.data) {
          this.form = _.cloneDeep({ ...res.d.data });
        } else {
          this.form = _.cloneDeep({
            ...{ BindCarNumber: 2, YearNumberLimited: 2, YearPlateNoBindUserNumberLimited: 2 },
            ...{ ProjectId: this.$route.query.mgroupID, ProjectType: 1 }
          });
        }
      });
    }
  },
  created() {
    if (this.$route.path.includes("group")) {
      this.form = _.cloneDeep({
        BindCarNumber: null,
        YearNumberLimited: null,
        YearPlateNoBindUserNumberLimited: null,
        ProjectId: this.$route.query.mgroupID,
        ProjectType: 1
      });
    } else {
      this.form = _.cloneDeep({
        BindCarNumber: null,
        YearNumberLimited: null2,
        YearPlateNoBindUserNumberLimited: null,
        ProjectId: this.mallId,
        ProjectType: null
      });
    }
    this.getConfig();
  },
  computed: {
    ...mapGetters(["mallId"])
  }
};
</script>
<style scoped>
.mg-search-box {
  margin-left: 60px;
  width: 67%;
}

.top20 {
  margin-top: 20px;
  margin-left: 170px;
  margin-bottom: 20px;
}

.spanInput {
  font-size: 12.5px;
  color: #606266;
}
</style>