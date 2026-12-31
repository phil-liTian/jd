<template>
  <div class="box">
    <div class="title">
      会员自动升降级任务，成长值撤回重算任务均根据成长规则中管理的等级目标值进行评级测算，不同类型账户同时评级时，根据测算后的更高等级进行定级。
      会员等级调整后（因成长值撤回发生的调级除外）默认给予12个月满月有效期
    </div>
    <el-button
      style="margin: 10px 0"
      type="primary"
      plain
      @click="handlerTableData()"
      v-if="!isProject"
    >
      新增
    </el-button>
    <el-table :data="tableData" style="width: 100%" stripe :header-cell-style="styles">
      <el-table-column prop="id" label="规则id" />
      <el-table-column prop="bizStatus" label="规则状态">
        <template slot-scope="scope">
          <span :style="{ color: scope.row.bizStatus === 1 ? 'green' : 'red' }">
            {{ scope.row.bizStatus === 1 ? "正常" : "下线" }}
          </span>
        </template>
      </el-table-column>
      <el-table-column prop="creater" label="规则创建人" />
      <el-table-column prop="createTime" label="规则创建时间" />
      <el-table-column prop="offLineTime" label="规则下线时间" />
      <el-table-column label="操作" width="100">
        <template slot-scope="scope">
          <el-button size="mini" type="text" @click="handlerTableData(scope.row)"> 查看 </el-button>
          <el-button size="mini" type="text" @click="compareModel(scope.row)"> 对比 </el-button>
        </template>
      </el-table-column>
    </el-table>
    <div v-if="pages.total > 10" style="display: flex; flex-direction: row-reverse">
      <el-pagination
        layout="prev, pager, next"
        :total="pages.total"
        @current-change="handleCurrentChange"
      />
    </div>
    <add-or-info
      :show.sync="show"
      :currentId="currentId"
      :id="id"
      :readList="projectList"
      @refresh="getList"
    />
    <compare-data :show.sync="show1" :currentId="currentId" :id="id" />
  </div>
</template>
<script>
import { mapGetters } from "vuex";
import { gvGradeRulesPage } from "@/api/memberpool";
import addOrInfo from "./addOrInfo.vue";
import compareData from "./compareData.vue";

export default {
  name: "GrowthRules",
  components: {
    addOrInfo,
    compareData
  },
  props: {
    id: {
      type: [String, Number],
      required: true
    }
  },
  data() {
    return {
      type: "add",
      show: false,
      show1: false,
      tableData: [],
      currentId: "",
      projectList: [],
      pages: {
        pageIndex: 1,
        pageSize: 10,
        total: 0
      }
    };
  },
  computed: {
    ...mapGetters(["groupId", "projectId"]),
    styles() {
      return {
        "font-weight": "bold"
      };
    },
    isProject() {
      return !!this.projectId;
    }
  },
  methods: {
    compareModel(item) {
      this.currentId = item.id;
      this.show1 = true;
    },
    handlerTableData(item) {
      if (item) {
        this.currentId = item.id;
        this.projectList = item.projectList || [];
      } else {
        this.currentId = "";
        this.projectList = [];
      }
      this.show = true;
    },
    handleCurrentChange(num) {
      this.pages.pageIndex = num;
      this.getList();
    },
    async getList() {
      const params = {
        groupId: this.groupId,
        projectId: this.projectId,
        memberPoolId: this.id,
        ...this.pages
      };
      try {
        const {
          bizCode,
          data: { totalCount, list }
        } = await gvGradeRulesPage(params);

        if (bizCode === 1) {
          this.tableData = list;
          this.pages.total = totalCount;
        }
      } catch (e) {
        // 测试
      }
    }
  },
  created() {
    this.getList();
  }
};
</script>
<style scoped lang="scss">
.box {
  max-width: 1500px;
}
.title {
  color: #999999;
  line-height: 20px;
}
</style>
