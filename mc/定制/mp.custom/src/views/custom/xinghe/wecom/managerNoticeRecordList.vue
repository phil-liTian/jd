<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>通知记录</h1>
      </div>
      <div class="mg-con-box">
        <div class="mg-search-box">
          <el-form ref="searchForm" :model="form" label-width="120px" size="large">
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="通知对象：" prop="notifyAccount">
                  <el-input v-model="form.notifyAccount" placeholder="请输入" clearable> </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="渠道用户ID：" prop="channelUserId">
                  <el-input v-model="form.channelUserId" placeholder="请输入" clearable> </el-input>
                </el-form-item>
              </el-col>
              <el-col :span="8">
                <el-form-item label="发送结果：" prop="sendResult">
                  <el-select
                    style="width: 100%"
                    v-model="form.sendResult"
                    clearable
                    placeholder="请选择"
                  >
                    <el-option :value="1" label="发送中"></el-option>
                    <el-option :value="2" label="发送成功"></el-option>
                    <el-option :value="-2" label="发送失败"></el-option>
                  </el-select>
                </el-form-item>
              </el-col>
            </el-row>
            <el-row :gutter="24">
              <el-col :span="8">
                <el-form-item label="通知时间：" prop="startTime">
                  <div style="width: 100%">
                    <el-date-picker
                      style="width: 100%"
                      v-model="dateTimeValue"
                      type="datetimerange"
                      range-separator="至"
                      start-placeholder="开始日期"
                      end-placeholder="结束日期"
                      value-format="yyyy-MM-dd HH:mm:ss"
                      format="yyyy-MM-dd HH:mm:ss"
                      :default-time="['00:00:00', '23:59:59']"
                    >
                    </el-date-picker>
                  </div>
                </el-form-item>
                <el-form-item prop="endTime" style="display: none;"></el-form-item>
              </el-col>
            </el-row>
            <el-form-item>
              <el-button
                size="small"
                type="primary"
                icon="el-icon-search"
                @click="getList"
                plain
                round
                >查询</el-button
              >
              <el-button size="small" type="" @click="resetForm" plain round>重置</el-button>
            </el-form-item>
          </el-form>
        </div>
        <div class="mg-result-box">
          <el-table v-loading="table.listLoading" :data="table.data" ref="multipleTable" stripe>
            <el-table-column prop="recordNo" label="发送记录订单号" width="150"></el-table-column>
            <el-table-column prop="" label="通知账号" width="150"
              ><template v-slot="scope">{{
                scope.row.recipient.managerName
              }}</template></el-table-column
            >
            <el-table-column prop="channelName" label="发送渠道" width="150"></el-table-column>
            <el-table-column prop="" label="渠道用户ID" width="300"
              ><template v-slot="scope">{{
                scope.row.recipient.weComId
              }}</template></el-table-column
            >
            <el-table-column prop="id" label="任务ID" width="100"></el-table-column>
            <el-table-column prop="" label="消息内容"
              ><template v-slot="scope">
                <div class="wecom-msg-cell" v-html="scope.row.template.content"></div> </template
            ></el-table-column>
            <el-table-column prop="sendResultName" label="发送结果" width="150"></el-table-column>
            <el-table-column prop="reason" label="发送失败原因" width="150"></el-table-column>
            <el-table-column prop="createTime" label="通知时间" width="180"></el-table-column>
          </el-table>
        </div>
        <div class="mg-pagination-box">
          <pagination
            v-show="table.total > 0"
            :total="table.total"
            :page.sync="table.pageIndex"
            :limit.sync="table.pageSize"
            layout="total, sizes, prev, pager, next, jumper"
            @pagination="paginationFunc"
          />
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import dayjs from "dayjs";
import { mapGetters } from "vuex";
import Pagination from "@/components/Pagination";
import { getNotifyRecordList } from "@/api/xinghe-api";
export default {
  components: { Pagination },
  data() {
    return {
      form: {
        notifyAccount: "",
        channelUserId: "",
        sendResult: "",
        startTime: "",
        endTime: "",
        settingId: 0
      },
      table: {
        pageIndex: 1,
        pageSize: 10,
        total: 10,
        data: [],
        listLoading: true
      }
    };
  },
  mounted() {
    this.form.settingId = this.$route.query.id || 0;
    this.getList();
  },
  computed: {
    ...mapGetters(["mallId"]),
    dateTimeValue: {
      get() {
        return this.form.startTime ? [this.form.startTime, this.form.endTime] : [];
      },
      set(value) {
        if (value?.length) {
          this.form.startTime = value[0];
          this.form.endTime = value[1];
        } else {
          this.form.startTime = "";
          this.form.endTime = "";
        }
      }
    }
  },
  methods: {
    async getList() {
      this.table.listLoading = true;
      let {
        form,
        table: { pageIndex, pageSize }
      } = this;
      let formData = { ...form, pageIndex, pageSize };
      let res = await getNotifyRecordList(formData);
      let { m, d } = res;
      if (m == 1 && d?.data) {
        this.table.total = d.data.totalCount;
        const result = d.data.data || [];
        result.map(m => {
          //收件对象
          m.createTime = dayjs(m.createTime).format("YYYY-MM-DD HH:mm:ss");
          return m;
        });
        this.table.data = result || [];
      }
      this.table.listLoading = false;
    },
    resetForm() {
      this.$refs.searchForm.resetFields();
    },
    paginationFunc(e) {
      this.table.pageIndex = e.page;
      this.table.pageSize = e.limit;
      this.getList();
    }
  }
};
</script>

<style lang="scss" scoped>
::v-deep .wecom-msg-cell {
  max-height: 200px;
  overflow-y: auto;
  div {
    &.highlight {
      display: inline-block;
      color: #ffa369;
    }
    &.gray {
      display: inline-block;
      color: #959595;
    }
    &.normal {
      display: inline-block;
      color: #000;
    }
  }
}
</style>
