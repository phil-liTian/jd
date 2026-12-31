<template>
  <el-dialog
    :title="modelTitle"
    width="1200px"
    :visible.sync="show"
    destroy-on-close
    :before-close="beforeClose"
  >
    <div class="title-form">
      <span class="text">项目范围：</span>
      <el-select
        v-if="!currentId"
        v-model="projectList"
        multiple
        placeholder="请选择"
        filterable
        style="width: 30%"
      >
        <el-option
          v-for="item in options"
          :key="item.value"
          :label="item.label"
          :value="item.value"
        />
      </el-select>
      <template v-else>
        <div>{{ projectName }}</div>
      </template>
      <span style="color: red; margin-left: 10px; letter-spacing: 1px" v-show="showError">
        仅对“单日消费金额”条件生效，该条件配置有值时，项目范围必选。
      </span>
    </div>
    <el-table :data="tableData" :header-cell-style="styles" style="width: 100%">
      <el-table-column prop="cardLevel" label="卡级Level" width="120" />
      <el-table-column prop="cardTypeTitle" label="卡级名称" width="180" />
      <el-table-column prop="consumeGrowthValue" label="消费类门槛值">
        <template slot-scope="scope">
          <template v-if="!currentId">
            <el-input
              v-model="scope.row.consumeGrowthValue"
              style="width: 120px"
              :maxlength="8"
              @input="v => filterNumber(v, scope.row, 'consumeGrowthValue')"
            />
          </template>
          <span v-else>
            {{
              scope.row.consumeGrowthValue || scope.row.consumeGrowthValue === 0
                ? scope.row.consumeGrowthValue
                : "-"
            }}
          </span>
          成长值
        </template>
      </el-table-column>
      <el-table-column prop="assetGrowthValue" label="不动产类门槛值">
        <template slot-scope="scope">
          <template v-if="!currentId">
            <el-input
              v-model="scope.row.assetGrowthValue"
              style="width: 120px"
              :maxlength="8"
              @input="v => filterNumber(v, scope.row, 'assetGrowthValue')"
            />
          </template>
          <span v-else>
            {{
              scope.row.assetGrowthValue || scope.row.assetGrowthValue === 0
                ? scope.row.assetGrowthValue
                : "-"
            }}
          </span>
          成长值
        </template>
      </el-table-column>
      <el-table-column prop="dayAmount" label="单日消费金额">
        <template slot-scope="scope">
          <template v-if="!currentId">
            <el-input
              v-model="scope.row.dayAmount"
              style="width: 120px"
              :maxlength="10"
              @input="v => filterNumber(v, scope.row, 'dayAmount')"
            />
          </template>
          <span v-else>
            {{ scope.row.dayAmount || scope.row.dayAmount === 0 ? scope.row.dayAmount : "-" }}
          </span>
          元
        </template>
      </el-table-column>
    </el-table>
    <span slot="footer" class="dialog-footer">
      <el-button @click="beforeClose">取 消</el-button>
      <el-button type="primary" @click="ok" v-if="!currentId" :loading="loading">提 交</el-button>
    </span>
  </el-dialog>
</template>
<script>
import {
  getMemberCardLevel,
  getMemberDetail,
  gvGradeRulesSave,
  gvGradeRulesDetail
} from "@/api/memberpool";
import { mapGetters } from "vuex";
const projectsMap = {};
export default {
  data() {
    return {
      loading: false,
      tableData: [],
      options: [],
      projectList: [],
      showError: false,
      projectName: ""
    };
  },
  props: {
    id: {
      type: [String, Number],
      required: true
    },
    show: {
      type: Boolean,
      default: false
    },
    currentId: {
      type: [String, Number],
      required: true
    },
    readList: {
      type: Array,
      default: () => []
    }
  },
  computed: {
    ...mapGetters(["groupId", "projectId"]),
    modelTitle() {
      return !this.currentId ? "新增成长规则" : "查看成长规则";
    },
    styles() {
      return {
        "font-weight": "bold"
      };
    }
  },
  watch: {
    show(v) {
      if (v) {
        if (this.currentId) {
          this.getInfo();
        } else {
          this.getLevelTemplate();
        }

        this.getProjectOptions();
      }
    }
  },
  methods: {
    filterNumber(v, target, key) {
      target[key] = v.replace(/[^0-9]/g, "");
    },
    async getInfo() {
      const { bizCode, data } = await gvGradeRulesDetail({
        groupId: this.groupId,
        id: this.currentId,
        memberPoolId: this.id
      });
      if (bizCode === 1) {
        this.tableData = data;
      }
    },
    async ok() {
      // dayAmount
      try {
        this.loading = true;
        const r = this.tableData.some(i => !!i.dayAmount);
        if (r && this.projectList.length === 0) {
          return (this.showError = true);
        }
        this.showError = false;
        const params = {
          groupId: this.groupId,
          memberPoolId: this.id,
          projectList: this.projectList,
          gradeRulesConditionRequestList: this.tableData
        };
        const { bizCode } = await gvGradeRulesSave(params);
        if (bizCode === 1) {
          this.$message.success("新增成功");
          this.$emit("refresh");
          this.$emit("update:show", false);
        }
      } finally {
        this.loading = false;
      }
    },
    async getLevelTemplate() {
      // 初始化新增模板
      const { bizCode, data } = await getMemberCardLevel({ businessPoolId: this.id, bizStatus: 1 });
      if (bizCode === 1) {
        this.tableData = data.map(i => {
          return {
            cardTypeTitle: i.title,
            cardLevel: i.cardLevel,
            cardTypeId: i.id,
            consumeGrowthValue: "",
            assetGrowthValue: "",
            projectList: [],
            dayAmount: "",
            groupId: this.groupId,
            memberPoolId: this.id
          };
        });
      }
    },
    projectFormat(arr) {
      if (!arr || !Array.isArray(arr)) return;
      const names = [];
      arr.forEach(i => {
        names.push(projectsMap[i]);
      });
      return names.join(",");
    },
    async getProjectOptions() {
      const { bizCode, data } = await getMemberDetail({ id: this.id });
      if (bizCode === 1) {
        this.options = data?.projects?.map(i => {
          projectsMap[i.id] = i.name;
          return {
            label: i.name,
            value: i.id
          };
        });
        this.projectName = this.projectFormat(this.readList);
        console.log(this.projectName, "~~~~~~~~~项目范围！");
      }
    },
    beforeClose() {
      this.projectList = [];
      this.projectName = "";
      this.$emit("update:show", false);
    },
    close() {
      this.$emit("update:show", false);
    }
  }
};
</script>
<style scoped>
.title-form {
  margin-bottom: 20px;
  display: flex;
  align-items: center;
  .text {
    font-weight: bold;
    margin-right: 10px;
    flex-shrink: 0;
  }
}
</style>
