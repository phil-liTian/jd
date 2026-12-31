<template>
  <div v-loading.fullscreen.lock="loading" :element-loading-text="loadingText" element-loading-background="rgba(0, 0, 0, 0.8)">
    <div class="page-title">
      <h2>埋点异常预警设置</h2>
    </div>
    <div class="page-main">
      <div class="page-search">
        <div class="addbtn" v-if="$commJs._point('BIM_F0052')">
          <el-button type="primary" class="addbtn" size="small" @click="openDialog"><i class="plusicon">+</i>新建预警</el-button>
        </div>
        <el-select size="small" clearable v-model="enable" @change="stateSelected" placeholder="预警状态">
          <el-option :value="true" label="启用"></el-option>
          <el-option :value="false" label="禁用"></el-option>
        </el-select>
      </div>
      <div class="page-table">
        <el-table :data="tableData" :key="key" size="small" stripe style="width: 100%" border>
          <el-table-column prop="id" label="预警ID" width="80"></el-table-column>
          <el-table-column prop="name" label="预警名称" width="150"></el-table-column>
          <el-table-column label="收件人">
            <template slot-scope="scope">
              <ul v-for="(item, index) in scope.row.accountGroups" :key="index">
                <li v-for="(ac, acidx) in item.accounts" :key="acidx">{{ ac }}</li>
              </ul>
            </template>
          </el-table-column>
          <el-table-column label="状态" width="90">
            <template slot-scope="scope">
              <div :class="scope.row.isEnable ? 'enable' : 'disabled'" v-text="scope.row.isEnable ? '启用' : '禁用'"></div>
            </template>
          </el-table-column>
          <el-table-column label="更新人" width="150" prop="updater" />
          <el-table-column label="更新时间" width="175" prop="updateTime" />
          <el-table-column label="操作" fixed="right" v-if="tableeditwidth > 0" :width="tableeditwidth">
            <template slot-scope="scope">
              <el-button type="text" v-if="$commJs._point('BIM_F0053')" @click="edit(scope.row)" size="medium">编辑 </el-button>
              <el-button
                type="text"
                v-if="$commJs._point('BIM_F0055')"
                size="medium"
                @click="updateTrackEarlywarnState(scope.row)"
                v-text="scope.row.isEnable ? '禁用' : '启用'"
              >
              </el-button>
              <el-button type="text" v-if="$commJs._point('BIM_F0054')" @click="deleteEarlywarn(scope.row.id)" size="medium">删除 </el-button>
            </template>
          </el-table-column>
        </el-table>
        <el-pagination
          @size-change="onSizeChanged"
          @current-change="onPageChanged"
          :total="paging.availCnt"
          :page-size="paging.size"
          :page-sizes="sizes"
          :current-page="paging.index"
          layout="total, sizes, prev, pager, next"
        ></el-pagination>
      </div>
    </div>
    <el-dialog
      custom-class="custom_earlywarn"
      :close-on-click-modal="false"
      v-if="frommodel.visible"
      :title="frommodel.title"
      :visible.sync="frommodel.visible"
      :before-close="closeDialog"
      width="35%"
      class="el-dialog-mini"
    >
      <div class="subscribePlan">
        <div class="item">
          <label><i>*</i>预警名称：</label>
          <div class="label-r">
            <el-input size="small" placeholder="不超过30个字" v-model="frommodel.name" maxlength="30"></el-input>
          </div>
        </div>
        <div class="item earlyitem">
          <label><i>*</i>预警规则：</label>
          <div class="label-r">
            <span class="mr5">页面标识包含</span><el-input size="small" placeholder="不超过30个字" v-model="frommodel.abnormalMark" maxlength="30"></el-input>
          </div>
        </div>
        <div class="item">
          <label><i>*</i>预警渠道：</label>
          <div class="label-r">
            <div class="editconfig" v-if="curConfig && curConfig.length > 0">
              <span>每日数据更新通知</span>
              <i @click="editMessage" class="el-icon-edit"></i>
            </div>
            <el-button v-else size="small" type="text" @click="addMessage"><i class="plusicon">+</i>消息渠道</el-button>
          </div>
        </div>
        <div class="item">
          <label><i>*</i>收件人：</label>
          <div class="label-r">
            <div>
              <ul v-if="frommodel.emalis.length > 0" class="plan-modes">
                <li class="plan-modes-item" v-for="(email, index) in frommodel.emalis" :key="email + index">
                  {{ email }} <span @click="delemail(index)" class="plan-modes-item-del">删除</span>
                </li>
              </ul>
              <div class="mode-input">
                <el-input size="small" v-model="emailval" @keyup.enter.native="addemail" placeholder="请输入邮箱地址"></el-input>
              </div>
            </div>
          </div>
        </div>
        <el-drawer custom-class="subscribeDrawer" title="预警渠道" :visible.sync="msgdrawer" :modal="false" :wrapperClosable="false" direction="rtl" size="70%">
          <MsgComponent
            v-if="msgdrawer"
            class="subscribeMsg"
            :ispage="false"
            :iscross="true"
            @confirmhandler="confirmhandler"
            @cancelhandler="cancelhandler"
            :mallID="frommodel.channelMallID"
            :mopts="mopts"
          />
        </el-drawer>
      </div>
      <div slot="footer" class="dialog-footer">
        <el-button size="small" @click="closeDialog">取 消</el-button>
        <el-button type="primary" size="small" @click="submit">保 存</el-button>
      </div>
    </el-dialog>
  </div>
</template>
<script>
import MsgComponent from '@mcmidend/mp-msg'
import {
  addTrackEarlywarn,
  getTrackEarlywarnList,
  enableTrackEarlywarn,
  disableTrackEarlywarn,
  updateTrackEarlywarn,
  deleteTrackEarlywarn,
  getTrackEarlywarnChannelConfig,
} from '../../api/trackApi'
export default {
  name: 'Earlywarn',
  data() {
    return {
      loadingText: '',
      key: 1,
      loading: false,
      enable: '',
      tableData: [],
      tableeditwidth: 0,
      paging: {
        size: 20,
        index: 1,
      },
      emailval: '',
      sizes: [10, 20, 30],
      frommodel: {
        title: '',
        visible: false,
        id: '',
        name: '',
        channelMallID: 10000,
        emalis: [],
        abnormalMark: '',
      },
      mopts: {},
      curDetail: '', // 当前订阅详情
      curConfig: '', // 当前订阅渠道信息
      msgdrawer: false,
    }
  },
  components: { MsgComponent },
  async created() {
    await this.getList()
    this.inittablewidth()
    this.getConfig()
  },
  methods: {
    addMessage() {
      this.msgdrawer = true
    },

    confirmhandler(res) {
      this.msgdrawer = false
    },

    cancelhandler() {
      this.msgdrawer = false
    },

    stateSelected() {
      this.getList()
    },

    onSizeChanged(size) {
      this.paging.size = size
      this.getList()
    },

    onPageChanged(page) {
      this.paging.index = page
      this.getList()
    },

    async getConfig() {
      const param = {
        mallID: this.frommodel.channelMallID,
      }
      const res = await getTrackEarlywarnChannelConfig(param)
      this.curConfig = (res && res.data && res.data.eventSendConfigList) || ''
      this.mopts = {
        moduleId: (res && res.data && res.data.moduleId) || '',
        eventId: (res && res.data && res.data.eventId) || '',
      }
    },

    async getList() {
      let param = {
        isEnable: this.enable,
        paging: {
          size: this.paging.size,
          index: this.paging.index - 1,
        },
      }

      const res = await getTrackEarlywarnList(param)
      this.tableData = res.data.list
      this.paging = res.data.paging
      this.paging.index++
      this.key++
    },

    edit(row) {
      this.frommodel.title = '编辑预警计划'
      this.frommodel.visible = true
      this.frommodel.name = row.name
      this.frommodel.id = row.id
      this.frommodel.channelMallID = row.channelMallID
      this.frommodel.abnormalMark = row.abnormalMark
      this.frommodel.emalis = row.accountGroups[0].accounts
    },

    openDialog() {
      this.frommodel.title = '新建预警计划'
      this.frommodel.visible = true
    },

    delemail(index) {
      this.frommodel.emalis.splice(index, 1)
    },

    addemail() {
      if (this.emailval && this.emailval.trim().length > 0) {
        if (!this.frommodel.emalis.includes(this.emailval)) {
          this.frommodel.emalis.push(this.emailval)
        }
        this.emailval = ''
      }
    },
    editMessage() {
      this.msgdrawer = true
    },

    closeDialog() {
      this.emailval = ''
      this.frommodel.visible = false
      this.frommodel.name = ''
      this.frommodel.id = ''
      this.frommodel.abnormalMark = ''
      this.frommodel.emalis = []
    },

    async submit() {
      if (!this.frommodel.name || this.frommodel.name.trim().length == 0) {
        this.$message.error('请输入预警名称！')
        return
      }
      if (!this.frommodel.abnormalMark || this.frommodel.abnormalMark.trim().length == 0) {
        this.$message.error('请输入预警规则！')
        return
      }
      if (!(this.curConfig && this.curConfig.length > 0)) {
        this.$message.error('请配置预警渠道！')
        return
      }
      if (this.frommodel.emalis.length == 0) {
        this.$message.error('请输入收件人邮箱！')
        return
      }
      let param = {
        name: this.frommodel.name.trim(),
        channelMallID: this.frommodel.channelMallID,
        abnormalMark: this.frommodel.abnormalMark.trim(),
        accountGroups: [
          {
            accountType: 'Email',
            accounts: this.frommodel.emalis,
          },
        ],
      }
      if (this.frommodel.id) {
        param.id = this.frommodel.id
        await updateTrackEarlywarn(param)
      } else {
        await addTrackEarlywarn(param)
      }

      this.$message.success('保存成功')
      this.getList()
      this.closeDialog()
    },

    async updateTrackEarlywarnState(row) {
      if (row.isEnable) {
        await disableTrackEarlywarn(row.id)
      } else {
        await enableTrackEarlywarn(row.id)
      }
      row.isEnable = !row.isEnable
    },

    async deleteEarlywarn(id) {
      await deleteTrackEarlywarn(id)
      this.getList()
      this.$message.success('删除成功')
    },

    inittablewidth() {
      if (this.$commJs._point('BIM_F0053')) {
        this.tableeditwidth += 80
      }
      if (this.$commJs._point('BIM_F0054')) {
        this.tableeditwidth += 80
      }
      if (this.$commJs._point('BIM_F0055')) {
        this.tableeditwidth += 80
      }
    },
  },
  mounted() {},
}
</script>
<style lang="scss" scoped>
.page-main {
  .page-search {
    width: 100%;
    display: flex;
    .addbtn {
      flex: 1;
    }
  }
  .el-table {
    .enable {
      color: #03b615;
    }
    .disabled {
      color: #d9001b;
    }
  }
}
</style>

<style lang="scss">
.custom_earlywarn {
  .el-dialog__header {
    border-bottom: 1px solid #ccc;
  }

  .subscribePlan {
    .item {
      display: flex;
      margin-bottom: 15px;
      label {
        flex-shrink: 0;
        width: 80px;
        line-height: 32px;
        text-align: right;
        i {
          color: red;
          margin-right: 3px;
        }
      }
      .label-r {
        &.display_flex {
          display: flex;
          align-items: center;
        }
        .el-input {
          width: 370px;
        }
        .el-select {
          width: 370px;
          .is-disabled {
            .el-input__inner {
              color: #e4e7ed;
            }
          }
        }
        .plan-modes {
          display: flex;
          align-items: center;
          flex-wrap: wrap;
          .plan-modes-item {
            align-items: center;
            justify-content: center;
            min-width: 90px;
            border-radius: 20px;
            background: #e9f3ff;
            border: 1px solid #cdd6e1;
            font-size: 14px;
            color: #666;
            position: relative;
            margin-right: 5px;
            margin-bottom: 5px;
            padding: 0 8px;
            overflow: hidden;
            text-overflow: ellipsis;
            white-space: nowrap;
            cursor: pointer;
            text-align: center;
            line-height: 32px;
            .plan-modes-item-del {
              display: none;
              position: absolute;
              top: 0;
              left: 0;
              width: 100%;
              height: 100%;
              border-radius: 30px;
              background: #929daa;
              border: 1px solid #929daa;
              color: #fff;
            }
            &:hover {
              span {
                display: block;
              }
            }
          }
        }
        .plan-modes {
          margin-bottom: 10px;
        }
        .mode-input {
          margin-bottom: 10px;
          .el-tooltip {
            font-size: 14px;
            margin-left: 5px;
          }
        }
        .trigger {
          display: flex;
          > .el-select {
            flex-shrink: 0;
            width: 100px;
            margin-right: 10px;
          }
        }
        .editconfig {
          line-height: 32px;
          margin-left: 8px;
          i {
            color: #1676cd;
            margin-left: 10px;
            cursor: pointer;
          }
        }
      }
      &.earlyitem {
        .label-r {
          .el-input {
            width: 280px;
          }
        }
      }
    }
  }
}
</style>
