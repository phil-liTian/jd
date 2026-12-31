<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1 style="font-size:18px">基础配置</h1>
      </div>
      <div class="mg-search-box">
        <el-form ref="form" :model="form" label-width="120px">
          <el-form-item label="车牌绑定数：" label-width="170px" prop="BindCarNumber">
            <el-select v-model="form.BindCarNumber" placeholder="请选择">
              <el-option label="1个车牌" :value="1"> </el-option>
              <el-option label="2个车牌" :value="2"> </el-option>
              <el-option label="3个车牌" :value="3"> </el-option>
              <el-option label="4个车牌" :value="4"> </el-option>
              <el-option label="5个车牌" :value="5"> </el-option>
            </el-select>
            <div style="color: #737373;">一个账号下最多可绑定的车牌数量</div>
          </el-form-item>
          <el-form-item label="每月车牌添加次数：" label-width="170px" prop="MonthNumberLimited">
            <el-select v-model="form.MonthNumberLimited" placeholder="请选择">
              <el-option label="不限制" :value="0"> </el-option>
              <el-option label="每月1次" :value="1"> </el-option>
              <el-option label="每月2次" :value="2"> </el-option>
              <el-option label="每月3次" :value="3"> </el-option>
              <el-option label="每月4次" :value="4"> </el-option>
              <el-option label="每月5次" :value="5"> </el-option>
              <el-option label="每月6次" :value="6"> </el-option>
              <el-option label="每月7次" :value="7"> </el-option>
              <el-option label="每月8次" :value="8"> </el-option>
              <el-option label="每月9次" :value="9"> </el-option>
              <el-option label="每月10次" :value="10"> </el-option>
            </el-select>
            <div style="color: #737373;">
              用户每月添加车牌次数限制，达到限制后本月不能再添加车牌(后台绑定的车牌不受限制)
            </div>
          </el-form-item>
          <el-form-item label="车牌每月绑定限制：" label-width="170px" prop="MonthPlateNoNumberLimited">
            <el-select v-model="form.MonthPlateNoNumberLimited" placeholder="请选择">
              <el-option label="不限制" :value="0"> </el-option>
              <el-option label="每月1次" :value="1"> </el-option>
              <el-option label="每月2次" :value="2"> </el-option>
              <el-option label="每月3次" :value="3"> </el-option>
              <el-option label="每月4次" :value="4"> </el-option>
              <el-option label="每月5次" :value="5"> </el-option>
              <el-option label="每月6次" :value="6"> </el-option>
              <el-option label="每月7次" :value="7"> </el-option>
              <el-option label="每月8次" :value="8"> </el-option>
              <el-option label="每月9次" :value="9"> </el-option>
              <el-option label="每月10次" :value="10"> </el-option>
            </el-select>
            <div style="color: #737373;">
              车牌每月绑定限制，达到限制后本月该车牌不能绑定任何用户(后台绑定的车牌不受限制)
            </div>
          </el-form-item>
          <el-form-item label="车牌每月绑定人数：" label-width="170px" prop="MonthPlateNoBindUserNumberLimited">
            <el-select v-model="form.MonthPlateNoBindUserNumberLimited" placeholder="请选择">
              <el-option label="不限制" :value="0"> </el-option>
              <el-option label="每月1人" :value="1"> </el-option>
              <el-option label="每月2人" :value="2"> </el-option>
              <el-option label="每月3人" :value="3"> </el-option>
              <el-option label="每月4人" :value="4"> </el-option>
              <el-option label="每月5人" :value="5"> </el-option>
              <el-option label="每月6人" :value="6"> </el-option>
              <el-option label="每月7人" :value="7"> </el-option>
              <el-option label="每月8人" :value="8"> </el-option>
              <el-option label="每月9人" :value="9"> </el-option>
              <el-option label="每月10人" :value="10"> </el-option>
            </el-select>
            <div style="color: #737373;">
              车牌每月绑定人数限制，达到限制后本月该车牌不能绑定新的用户(后台绑定的车牌不受限制)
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
import { updateBindCarSetting, getBindCarSetting } from "@/api/xinghe-api";

import { mapGetters } from "vuex";

export default {
  components: {},
  data() {
    return {
      form: {
        BindCarNumber: 1,
        MonthNumberLimited: 0,
        MonthPlateNoNumberLimited:0,
        MonthPlateNoBindUserNumberLimited:0,
        ProjectId: this.mallId,
        ProjectType: 2
      }
    };
  },
  methods: {
    saveConfig() {
      this.$refs.form.validate(valid => {
        if (valid) {
          //save
          updateBindCarSetting({ ...this.form }).then(res => {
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
      getBindCarSetting({ ...this.form }).then(res => {
        if (res.d && res.d.data) {
          this.form = _.cloneDeep({ ...res.d.data });
        }
      });
    }
  },
  created() {
    if (this.$route.path.includes("group")) {
      this.form = _.cloneDeep({
        BindCarNumber: 1,
        MonthNumberLimited: 0,
        ProjectId: this.$route.query.mgroupID,
        ProjectType: 1
      });
    } else {
      this.form = _.cloneDeep({
        BindCarNumber: 1,
        MonthNumberLimited: 0,
        ProjectId: this.mallId,
        ProjectType: 2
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
