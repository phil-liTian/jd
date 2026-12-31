<template>
  <div>
    <div class="table-title">
      <div>{{ title }}</div>
      <el-button type="primary" plain @click="handlerTableData('add')">新增</el-button>
    </div>
    <el-table :data="tableData" stripe style="width: 100%" :header-cell-style="styles">
      <el-table-column prop="id" label="ID" width="60" />
      <el-table-column prop="ruleName" label="规则名称" />
      <el-table-column prop="categoryList" label="项目业态">
        <template slot-scope="scope">
          {{ categoryFormat(scope.row.categoryList) }}
        </template>
      </el-table-column>
      <el-table-column prop="amount" label="发放比例" width="180">
        <template slot-scope="scope">
          {{ scope.row.amount || 0 }}元{{ scope.row.growthValue }}成长值
        </template>
      </el-table-column>
      <el-table-column prop="bizStatus" label="状态" width="80">
        <template slot-scope="scope">
          <span :style="{ color: scope.row.bizStatus == 1 ? 'green' : '#1a1a1a' }">{{
            scope.row.bizStatus == 1 ? "正常" : "禁用"
          }}</span>
        </template>
      </el-table-column>
      <el-table-column prop="updater" label="更新人" width="120" />
      <el-table-column prop="updateTime" label="更新时间" width="160" />
      <el-table-column label="操作" width="100">
        <template slot-scope="scope">
          <el-button
            size="mini"
            type="text"
            v-if="scope.row.bizStatus == 1"
            @click="handlerTableData('update', scope.row)"
          >
            编辑
          </el-button>
          <el-button
            v-if="scope.row.bizStatus == 1"
            size="mini"
            type="text"
            style="color: red"
            @click="handlerTableData('disabled', scope.row)"
          >
            禁用
          </el-button>
        </template>
      </el-table-column>
    </el-table>
    <div style="display: flex; flex-direction: row-reverse" v-if="pages.total > 10">
      <el-pagination
        layout="prev, pager, next"
        :total="pages.total"
        @current-change="handleCurrentChange"
      />
    </div>
    <growthForm
      :id="id"
      :show.sync="show"
      :item-data="currentData"
      :title="modelTitle"
      :disabled="isDisabled"
      :ruleType="ruleType"
      @refresh="getList"
    />
  </div>
</template>
<script>
import { mapGetters } from "vuex";
import { rulesPageList } from "@/api/memberpool";
import growthForm from "./growthForm.vue";
const row = {
  id: 0,
  categoryList: [],
  growthValue: 1,
  amount: "",
  memberPoolId: 0,
  ruleName: "",
  ruleType: 1 // 规则类型
};
export default {
  components: { growthForm },
  data() {
    return {
      pages: {
        pageIndex: 1,
        pageSize: 10,
        total: 0
      },
      show: false,
      tableData: [],
      currentData: {},
      modelTitle: "",
      isDisabled: false
    };
  },
  props: {
    title: {
      type: String,
      default: ""
    },
    categoryMap: {
      type: Object,
      default: () => {}
    },
    ruleType: {
      type: Number,
      default: 0
    },
    id: {
      type: String,
      required: true
    }
  },
  computed: {
    ...mapGetters(["groupId", "projectId"]),
    styles() {
      return {
        "font-weight": "bold"
      };
    }
  },
  methods: {
    handleCurrentChange(num) {
      this.pages.pageIndex = num;
      this.getList();
    },
    categoryFormat(arr) {
      if (!arr || !Array.isArray(arr)) return;
      const names = new Set();
      arr.forEach(id => {
        const name = this.categoryMap[id];
        name && names.add(name);
      });
      return [...names].join("，");
    },
    handlerTableData(action, data) {
      const title = action !== "disabled" ? "新增/编辑成长值发放规则" : "禁用成长值发放规则";
      if (action === "add") {
        data = { ...row, ruleType: this.ruleType, groupId: this.groupId, memberPoolId: this.id };
      }
      this.isDisabled = action === "disabled";
      this.currentData = data;
      this.modelTitle = title;
      this.show = true;
    },
    async getList() {
      const params = {
        ...this.pages,
        memberPoolId: this.id,
        projectId: this.projectId,
        groupId: this.groupId,
        ruleType: this.ruleType
      };
      try {
        const { bizCode, data } = await rulesPageList(params);
        if (bizCode === 1) {
          const { list, totalCount } = data;
          this.tableData = list;
          this.pages.total = totalCount;
        }
      } catch (e) {
        console.error(e);
      }
    }
  },
  mounted() {
    this.getList();
  }
};
</script>
<style lang="scss" scoped>
.table-title {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin: 10px 0;
  div:first-child {
    font-size: 20px;
    font-weight: bold;
  }
}
</style>
