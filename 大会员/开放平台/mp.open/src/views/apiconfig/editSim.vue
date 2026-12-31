<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <el-steps :active="stepActive" finish-status="success" simple style="margin-top: 20px">
        <el-step title="基础设置" icon="el-icon-edit"></el-step>
      </el-steps>
      <div class="mg-con-box">
        <el-form
          ref="formData"
          :model="formData"
          :rules="formRules"
          label-width="230px"
          size="large"
        >
          <div class="mg-edit-box wd-1000">
            <el-form-item prop="bizId" label="接口业务类别">
              <el-select
                v-model="formData.bizId"
                class="wd-400"
                clearable
                placeholder="请选择"
                @change="selectBizIdHadle"
                filterable
              >
                <el-option
                  v-for="item in bizList"
                  :key="item.id"
                  :label="item.name"
                  :value="item.id"
                />
              </el-select>
            </el-form-item>
            <el-form-item prop="useType" label="使用属性">
              <el-select v-model="formData.useType" class="wd-400" clearable placeholder="请选择">
                <el-option :value="1" label="标准"></el-option>
                <el-option :value="2" label="定制"></el-option>
              </el-select>
            </el-form-item>
            <el-form-item prop="apiName" label="接口名称">
              <el-input
                v-model="formData.apiName"
                class="wd-400"
                clearable
                placeholder="请输入接口名称"
                maxlength="16"
                show-word-limit
              />
            </el-form-item>
            <el-form-item prop="desc" label="接口描述">
              <el-input
                v-model="formData.desc"
                class="wd-400"
                clearable
                placeholder="请输入接口描述"
              />
            </el-form-item>
            <el-form-item prop="remark" label="注意事项">
              <el-input
                v-model="formData.remark"
                type="textarea"
                :autosize="{ minRows: 2, maxRows: 10 }"
                class="wd-400"
                clearable
                placeholder="请输入注意事项"
              />
            </el-form-item>
            <el-form-item>
              <el-button type="primary" @click="$router.go(-1)">取消</el-button>
              <el-button type="primary" @click="update()">保存</el-button>
            </el-form-item>
          </div>
        </el-form>
      </div>
    </div>
  </div>
</template>

<script>
import { getBizList } from "@/api/basic";
import { getApiConfig, updateSimApiConfig } from "@/api/apiconfig";
export default {
  name: "editSimApiConfig",
  components: {},
  data() {
    return {
      id: null,
      bizList: [],
      formData: {},
      formRules: {
        bizId: [{ required: true, message: "请选择接口业务类别", trigger: "blur" }],
        useType: [{ required: true, message: "请选择使用属性", trigger: "blur" }],
        apiName: [{ required: true, message: "请输入接口名称", trigger: "blur" }],
        desc: [{ required: true, message: "请输入接口描述", trigger: "blur" }]
      },
      stepActive: 0
    };
  },
  created() {
    this.id = this.$route.query.id;
  },
  mounted() {
    this.getBizList();
    this.getApiConfig();
  },
  methods: {
    selectBizIdHadle(bizId) {
      let bizItem = this.bizList.find(item => item.id == bizId);
      this.formData.bizName = bizItem.name;
    },
    async getBizList() {
      await getBizList().then(res => {
        let { bizCode, msg, data } = res.d || {};
        if (bizCode == 1) {
          this.bizList = data;
        } else {
          this.$message.error(msg);
        }
      });
    },
    async getApiConfig() {
      var req = { id: this.id };
      await getApiConfig(req).then(res => {
        let { bizCode, msg, data } = res.d || {};
        if (bizCode == 1) {
          this.formData = data;
        } else {
          this.$message.error(msg);
        }
      });
    },
    async update() {
      this.$refs.formData.validate(async valid => {
        if (!valid) {
          return;
        }
        await updateSimApiConfig(this.formData).then(res => {
          let { bizCode, msg } = res.d || {};
          if (bizCode == 1) {
            this.$message.success("保存成功");
            this.$router.go(-1);
          } else {
            this.$message.error(msg);
          }
        });
      });
    }
  }
};
</script>
<style lang="scss" scoped>
.select-c-title {
  font-weight: bold;
}
.select-c-context {
  padding-left: 28px;
}
.success-over {
  font-size: 18px;
  text-align: center;
  color: #67c23a;
}
</style>
