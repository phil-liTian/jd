<template>
  <div>
    <el-dialog
      title="对比"
      width="90%"
      :visible.sync="show"
      destroy-on-close
      :before-close="beforeClose"
    >
      <div v-if="!loading">
        <div class="title">
          <div>卡级</div>
          <div>调整前</div>
          <div>调整后</div>
        </div>
        <el-table
          :data="info.rulesConditionComparisonList"
          style="width: 100%"
          :header-cell-style="styles"
        >
          <el-table-column prop="cardLevel" label="卡级Level" width="100" />
          <el-table-column prop="cardTypeTitle" label="卡级名称" width="100" />
          <el-table-column label="消费类门槛值">
            <template slot-scope="scope">
              <span>
                {{
                  scope.row.consumeGrowthValueBefore || scope.row.consumeGrowthValueBefore === 0
                    ? scope.row.consumeGrowthValueBefore
                    : "-"
                }}
              </span>
              成长值
            </template>
          </el-table-column>
          <el-table-column label="不动产类门槛值">
            <template slot-scope="scope">
              <span>
                {{
                  scope.row.assetGrowthValueBefore || scope.row.assetGrowthValueBefore === 0
                    ? scope.row.assetGrowthValueBefore
                    : "-"
                }}
              </span>
              成长值
            </template>
          </el-table-column>
          <el-table-column label="单日消费金额" width="120">
            <template slot-scope="scope">
              <span>
                {{
                  scope.row.dayAmountBefore || scope.row.dayAmountBefore === 0
                    ? scope.row.dayAmountBefore
                    : "-"
                }}
              </span>
              元
            </template>
          </el-table-column>
          <el-table-column label="项目管理" width="100px" />
          <el-table-column label="" width="100px" />
          <el-table-column label="消费类门槛值">
            <template slot-scope="scope">
              <span
                :style="{
                  color: scope.row.consumeUpdate ? 'red' : ''
                }"
              >
                {{
                  scope.row.consumeGrowthValueAfter || scope.row.consumeGrowthValueAfter === 0
                    ? scope.row.consumeGrowthValueAfter
                    : "-"
                }}
              </span>
              成长值
            </template>
          </el-table-column>
          <el-table-column label="不动产类门槛值">
            <template slot-scope="scope">
              <span
                :style="{
                  color: scope.row.assetUpdate ? 'red' : ''
                }"
              >
                {{
                  scope.row.assetGrowthValueAfter || scope.row.assetGrowthValueAfter === 0
                    ? scope.row.assetGrowthValueAfter
                    : "-"
                }}
              </span>
              成长值
            </template>
          </el-table-column>
          <el-table-column label="单日消费金额">
            <template slot-scope="scope">
              <span
                :style="{
                  color: scope.row.dayUpdate ? 'red' : ''
                }"
              >
                {{
                  scope.row.dayAmountAfter || scope.row.dayAmountAfter === 0
                    ? scope.row.dayAmountAfter
                    : "-"
                }}
              </span>
              元
            </template>
          </el-table-column>
          <el-table-column width="100px">
            <template slot="header">
              <span
                :style="{
                  cursor: 'pointer',
                  color: info.projectUpdate ? 'red' : ''
                }"
                @click="showProject"
              >
                项目管理
              </span>
            </template>
          </el-table-column>
        </el-table>
      </div>
      <span slot="footer" class="dialog-footer">
        <el-button @click="beforeClose">取 消</el-button>
      </span>
    </el-dialog>

    <el-dialog
      title="项目管理"
      width="50%"
      :visible.sync="show1"
      destroy-on-close
      :before-close="beforeClose1"
    >
      <div class="projtect-box">
        <div class="item">
          <div class="title">调整前</div>
          <div class="content">{{ projectFormat(info.projectListBefore) }}</div>
        </div>
        <div class="item">
          <div class="title">调整后</div>
          <div class="content">{{ projectFormat(info.projectListAfter) }}</div>
        </div>
      </div>
      <span slot="footer" class="dialog-footer">
        <el-button @click="beforeClose1">取 消</el-button>
      </span>
    </el-dialog>
  </div>
</template>
<script>
import { gvGradeRulesComparison, getMemberDetail } from "@/api/memberpool";
import { mapGetters } from "vuex";
const projectsMap = {};
export default {
  data() {
    return {
      info: {},
      show1: false,
      loading: false
    };
  },
  computed: {
    ...mapGetters(["groupId", "projectId"]),
    styles() {
      return {
        "font-weight": "bold"
      };
    },
    headUpdate() {
      return this.info.projectUpdate;
    }
  },
  props: {
    id: {
      // memberPoolId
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
    }
  },
  watch: {
    show(v) {
      if (v) {
        this.getComparison();
        this.getProjectOptions();
      }
    }
  },
  methods: {
    showProject() {
      if (this.info.projectUpdate) {
        this.show1 = true;
      }
    },
    async getProjectOptions() {
      const { bizCode, data } = await getMemberDetail({ id: this.id });
      if (bizCode === 1) {
        this.options = data?.projects?.forEach(i => {
          projectsMap[i.id] = i.name;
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
    async getComparison() {
      try {
        this.loading = true;
        const { bizCode, data } = await gvGradeRulesComparison({
          id: this.currentId,
          memberPoolId: this.id,
          groupId: this.groupId
        });
        if (bizCode === 1) {
          data.rulesConditionComparisonList.forEach(i => {
            i.assetUpdate = this.compare(i.assetGrowthValueBefore, i.assetGrowthValueAfter);
            i.consumeUpdate = this.compare(i.consumeGrowthValueBefore, i.consumeGrowthValueAfter);
            i.dayUpdate = this.compare(i.dayAmountBefore, i.dayAmountAfter);
          });
          data.projectUpdate = this.compare(data.projectListBefore, data.projectListAfter);
          this.info = data;
        }
      } finally {
        this.loading = false;
      }
    },
    compare(oldData, newData) {
      let isUpdate = false;
      if (Array.isArray(oldData) && Array.isArray(newData)) {
        isUpdate = oldData.length !== newData.length;
        if (!isUpdate) {
          for (let i = 0; i < oldData.length; i++) {
            const r = newData.find(item => item != oldData[i]);
            if (r) {
              isUpdate = true;
              break;
            }
          }
        }
      } else {
        isUpdate = oldData != newData;
      }
      return isUpdate;
    },
    beforeClose() {
      this.$emit("update:show", false);
    },
    beforeClose1() {
      this.show1 = false;
    }
  }
};
</script>
<style lang="scss" scoped>
.title {
  background: #f5f7fa;
  font-weight: bold;
  display: flex;
  padding: 10px;
  margin-bottom: 10px;
  color: #444444;
  div:nth-child(1) {
    width: 120px;
    flex-shrink: 0;
  }
  div:nth-child(2),
  div:nth-child(3) {
    flex: 1;
    text-align: center;
  }
}
.projtect-box {
  padding: 10px;
  margin-bottom: 10px;
  color: #444444;
  display: flex;
  .item {
    display: flex;
    flex-direction: column;
    background: #f5f7fa;
    flex: 1;
    padding: 10px;
    .title {
      font-weight: bold;
      text-align: center;
      padding: 10px 0;
      width: 100%;
    }
  }
  .item:last-child {
    margin-left: 20px;
    .content:last-child {
      color: red;
    }
  }
}
</style>
