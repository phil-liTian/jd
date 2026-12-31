<template>
  <div>
    <el-form>
      <el-row class="mg-b-20">
        <el-col :span="8">
          <span class="el-coltitle">集团ID：</span>
          <span>{{ value[0].groupId }}</span>
        </el-col>
        <el-col :span="8">
          <span class="el-coltitle">项目ID：</span>
          <span>{{ value[0].projectId }}</span>
        </el-col>
        <el-col :span="8">
          <span class="el-coltitle">表名：</span>
          <span>{{ value[0].tableName }}</span>
        </el-col>
      </el-row>
      <el-row class="mg-b-20">
        <el-col :span="8">
          <span class="el-coltitle">集团名称：</span>
          <span>{{ value[0].groupName }}</span>
        </el-col>
        <el-col :span="8">
          <span class="el-coltitle">项目名称：</span>
          <span>{{ value[0].projectName }}</span>
        </el-col>
        <el-col :span="8">
          <span class="el-coltitle">表中文名：</span>
          <span>{{ value[0].tableNameCN }}</span>
        </el-col>
      </el-row>
      <el-row class="mg-b-20">
        <el-col :span="8">
          <span class="el-coltitle">业务实体ID：</span>
          <span>{{ value[0].bizRefId }}</span>
        </el-col>
        <el-col :span="8">
          <span class="el-coltitle">操作人ID：</span>
          <span>{{ value[0].operatorId }}</span>
        </el-col>
        <el-col :span="8">
          <span class="el-coltitle">操作人名称：</span>
          <span>{{ value[0].operator }}</span>
        </el-col>
      </el-row>
      <el-row class="mg-b-20">
        <el-col :span="8">
          <span class="el-coltitle">操作时间：</span>
          <span>{{ value[0].operateTime }}</span>
        </el-col>
      </el-row>
      <el-row class="mg-b-20">
        <el-col :span="24" align="right">
          <el-switch
            style="display: block"
            v-model="activeView"
            active-color="#13ce66"
            inactive-color="#ff4949"
            active-text="原文"
            inactive-text="中文"
          >
          </el-switch>
        </el-col>
      </el-row>
      <div class="split-line"></div>
      <el-row class="mg-b-20">
        <el-tabs v-model="activeTabName" class="my-tab">
          <el-tab-pane label="对比结果" name="first">
            <el-col :span="24" class="box-shadow" v-show="activeView">
              <code-diff
                v-if="value.length == 2 && value[0].jsonDoc != value[1].jsonDoc"
                :old-string="JSON.stringify(JSON.parse(value[1].jsonDoc), null, 4)"
                :new-string="JSON.stringify(JSON.parse(value[0].jsonDoc), null, 4)"
                :context="context"
                :renderNothingWhenEmpty="false"
                :isShowNoChange="false"
                :outputFormat="outputFormat"
              />
              <pre v-else>暂无数据</pre>
            </el-col>
            <el-col :span="24" class="box-shadow" v-show="!activeView">
              <code-diff
                v-if="value.length == 2 && value[0].content != value[1].content"
                :old-string="JSON.stringify(JSON.parse(value[1].content), null, 4)"
                :new-string="JSON.stringify(JSON.parse(value[0].content), null, 4)"
                :context="context"
                :renderNothingWhenEmpty="false"
                :isShowNoChange="false"
                :outputFormat="outputFormat"
              />
              <pre v-else>暂无数据</pre>
            </el-col>
          </el-tab-pane>
          <el-tab-pane
            :label="'【新】' + (value[0].operateTime ? value[0].operateTime : '暂无数据')"
            name="second"
          >
            <el-col :span="24" class="box-shadow" v-show="activeView">
              <pre>{{
                value[0].jsonDoc == null
                  ? "暂无数据"
                  : JSON.stringify(JSON.parse(value[0].jsonDoc), null, 4)
              }}</pre>
            </el-col>
            <el-col :span="24" class="box-shadow" v-show="!activeView">
              <pre>{{
                value[0].content == null
                  ? "暂无数据"
                  : JSON.stringify(JSON.parse(value[0].content), null, 4)
              }}</pre>
            </el-col>
          </el-tab-pane>
          <el-tab-pane
            :label="'【旧】' + (value.length == 2 ? value[1].operateTime : '暂无数据')"
            name="third"
          >
            <el-col :span="24" class="box-shadow" v-show="activeView">
              <pre>{{
                value.length != 2 || value[1].jsonDoc == null
                  ? "暂无数据"
                  : JSON.stringify(JSON.parse(value[1].jsonDoc), null, 4)
              }}</pre>
            </el-col>
            <el-col :span="24" class="box-shadow" v-show="!activeView">
              <pre>{{
                value.length != 2 || value[1].content == null
                  ? "暂无数据"
                  : JSON.stringify(JSON.parse(value[1].content), null, 4)
              }}</pre>
            </el-col>
          </el-tab-pane>
        </el-tabs>
      </el-row>
    </el-form>
  </div>
</template>

<script>
import CodeDiff from "vue-code-diff";
export default {
  name: "OplogDiffDetail",
  components: { CodeDiff },
  props: {
    value: {
      type: Array,
      require: true,
      default: () => []
    }
  },
  data() {
    return {
      context: 5,
      outputFormat: "line-by-line", //line-by-line side-by-side
      activeView: true,
      activeTabName: "first"
    };
  },
  activated() {},
  created() {},
  computed: {},
  mounted() {},
  methods: {}
};
</script>
<style scoped>
.el-coltitle {
  color: #666;
  font-size: 14px;
  font-weight: 700;
  text-align: left;
  line-height: 20px;
}
pre {
  white-space: pre-wrap;
  word-wrap: break-word;
  font: 13px arial, sans-serif;
  line-height: 15px;
  border-collapse: collapse;
  font-family: serif;
  /* color: #080; */
}
.box-shadow {
  box-shadow: 0 2px 4px rgba(0, 0, 0, 0.12), 0 0 6px rgba(0, 0, 0, 0.04);
  padding: 10px 0;
}
.split-line {
  margin: 0px 0px 5px 0px;
  padding-top: 20px;
  border-top: 1px solid #e4e7ed;
}
/* .my-tab >>> .el-tabs__nav-wrap::after {
  left: 20px;
} */
/* [id="tab-second"] {
  color: green;
}
[id="tab-third"] {
  color: red;
} */
</style>