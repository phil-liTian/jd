<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ this.$route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <el-tabs v-model="activeName">
          <el-tab-pane label="幸福值等级管理" name="levels">
            <el-row class="top20" :gutter="20">
              <el-col :span="2" :offset="6">&nbsp;</el-col>
              <el-col :span="2">幸福值</el-col>
              <el-col :span="2">&nbsp;</el-col>
              <el-col :span="2">幸福值</el-col>
              <el-col :span="2" :offset="1">参与升降级</el-col>
            </el-row>
            <el-row
              class="top20"
              v-for="(item, index) in CardLevels"
              :key="item.CardTypeID"
              :gutter="20"
            >
              <el-col :span="2" :offset="6">{{ item.CardTypeName }}</el-col>
              <el-col :span="2">
                <el-input-number
                  :step-strictly="true"
                  :step="1"
                  v-model="item.MinHappinessValue"
                  controls-position="right"
                  @change="handleChange(index, item)"
                ></el-input-number>
              </el-col>
              <el-col :span="2">至</el-col>
              <el-col :span="2">
                <el-input-number
                  :step-strictly="true"
                  :step="1"
                  v-model="item.MaxHappinessValue"
                  controls-position="right"
                  @change="handleChange(index, item)"
                ></el-input-number>
              </el-col>
              <el-col :span="2" :offset="1">
                <el-checkbox v-model="item.IsUpAndDownGrade"></el-checkbox>
              </el-col>
            </el-row>
            <el-row class="top30" :gutter="20">
              <el-col :span="2" :offset="8"
                ><el-button @click="cardLevelConfigSave" type="primary">保存</el-button></el-col
              >
            </el-row>
          </el-tab-pane>
          <el-tab-pane label="幸福值获取规范" name="GetRuleDesc">
            <el-row class="top20" :gutter="20">
              <el-col class="textleft" :span="2" :offset="6">规范详情:</el-col>
            </el-row>
            <el-row class="top20" :gutter="20">
              <el-col :span="10" :offset="6">
                <quill-editor
                  class="wd-800"
                  v-model="HappinessValueConfig.GetRuleDesc"
                ></quill-editor
              ></el-col>
            </el-row>
            <el-row class="top20" :gutter="20">
              <el-col :span="2" :offset="16">
                <el-button @click="HappinessValueConfigSave(1)" type="primary"
                  >确&nbsp;定</el-button
                >
              </el-col>
            </el-row>
          </el-tab-pane>
          <el-tab-pane label="幸福值上限设置" name="Limit">
            <el-row class="top20" :gutter="20">
              <el-col class="textleft" :span="3" :offset="6">每天可获得幸福值上限:</el-col>
              <el-col class="textleft" :span="3"
                ><el-input-number
                  :step-strictly="true"
                  :step="1"
                  v-model="HappinessValueConfig.Limit"
                  controls-position="right"
                ></el-input-number
              ></el-col>
              <el-col class="textleft" :span="3"
                ><el-button @click="HappinessValueConfigSave(2)" type="primary"
                  >确&nbsp;定</el-button
                ></el-col
              >
            </el-row>
          </el-tab-pane>
        </el-tabs>
      </div>
    </div>
  </div>
</template>

<script>
import {
  GetHappinessRatingSystemConfig,
  SaveHappinessConfig,
  GetHappinessValueConfig,
  SaveHappinessValueConfig
} from "@/api/wuyeu-api";

import QuillEditor from "@/components/QuillEditor";
import { mapGetters } from "vuex";
export default {
  components: {
    QuillEditor
  },
  computed: {
    ...mapGetters(["mallId"])
  },
  data() {
    return {
      activeName: "levels",
      CardLevels: [],
      HappinessValueConfig: {}
    };
  },
  methods: {
    handleChange(index, row) {
      console.info(row, index);
    },
    async cardLevelConfigSave() {
      await SaveHappinessConfig({ Confgs: this.CardLevels }).then(res => {
        if (res.d) {
          this.$message.success("保存成功");
        }
      });
    },
    async HappinessValueConfigSave(type) {
      this.HappinessValueConfig.type = type;
      SaveHappinessValueConfig(this.HappinessValueConfig).then(res => {
        if (res.d) {
          this.$message.success("保存成功");
        }
      });
    }
  },
  mounted() {
    GetHappinessRatingSystemConfig({}).then(res => {
      this.CardLevels = res.d;
    });
    GetHappinessValueConfig({}).then(res => {
      this.HappinessValueConfig = res.d;
    });
  }
};
</script>
<style>
.top20 {
  margin-top: 20px;
}
.top20 .el-col {
  text-align: center;
}
.top30 {
  margin-top: 40px;
}
.textleft {
  text-align: left !important;
}
</style>