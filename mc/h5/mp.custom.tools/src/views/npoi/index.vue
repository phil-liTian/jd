<template>
  <div class="app-container">
    <div class="mg-box">
      <!-- <el-calendar v-model="value">
        </el-calendar> -->
      <el-date-picker
        v-model="month"
        @change="datetimeChange"
        type="month"
        clearable
        value-format="yyyy-MM"
        placeholder="请选择月份"
      />

      <el-calendar v-model="month">
        <template slot="dateCell" slot-scope="{ data }">
          <div class="data-container un-approve">
            <p class="not-current-month">{{ data.day.split("-").slice(1).join("-") }}</p>

            <template
              v-if="tableData != null && tableData.length > 0 && calcCurrentData(data.day) != null"
            >
              <div @click="lookData(calcCurrentData(data.day))">
                <p>{{ calcCurrentData(data.day).MigrationLeader }}</p>
                <p>{{ calcCurrentData(data.day).GroupName }}</p>
                <p v-if="calcCurrentData(data.day).MigrateState == 1" class="status">已完成</p>
                <p v-else-if="calcCurrentData(data.day).MigrateState == 2" class="status">进行中</p>
                <p v-else class="status">未开始</p>
              </div>
            </template>
          </div>
        </template>
      </el-calendar>
    </div>
  </div>
</template>

<script>
import customDateTime from "@/components/customDateTime";

import { GetProjectList } from "@/api/npoi";
export default {
  components: { customDateTime },
  data() {
    return {
      searchData: {
        transferTime: null
      },
      month: new Date(),
      calendarData: [],
      tableData: [],
      listLoading: false
    };
  },
  mounted() {
    this.removeBtn();
    this.getList();
    // this.getInitData();`
  },
  methods: {
    calcCurrentData(dateDay) {
      if (this.tableData != null && this.tableData.length > 0) {
        var item = null;
        this.tableData.forEach(element => {
          let t_date = element.TransferTime.split(" ").slice(0, 1);
          if (t_date == dateDay) {
            item = element;
          }
        });
        return item;
      }
    },
    lookData(item) {
      this.$router.push("/npoi/operationSteps?id=" + item.PID);
    },
    removeBtn() {
      this.$el.querySelector("div.el-calendar__header").remove();
    },
    datetimeChange(val) {
      if (val) {
        this.getList();
      }
    },
    getList(c) {
      if (this.listLoading) {
        return;
      }
      this.searchData.transferTime = this.month;
      this.listLoading = true;
      GetProjectList(this.searchData).then(response => {
        if (response.m == 1 && response.d != null && response.d.length > 0) {
          this.tableData = response.d;
        }
        this.listLoading = false;
      });
    }
  }
};
</script>
<style scoped>
.el-calendar__header {
  display: none;
}
</style>