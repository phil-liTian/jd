<template>
  <el-dialog v-model="visibleDialog" width="80%" title="选择商户" @close="close" :close-on-click-modal="false" :close-on-press-escape="false">
    <div class="content">
      <div class="header">
        <el-checkbox v-model="checked" @change="subitemAllChecked()">全部项目</el-checkbox>
        <el-select clearable v-model="Searchkey" @change="Searchkeychange" class="Searchkey" filterable placeholder="搜索选择商户" multiple collapse-tags>
          <el-option v-for="(item, index) in data" :key="index" :label="item.MallName" :value="item.MallID"></el-option>
        </el-select>
      </div>
      <el-divider></el-divider>
      <div class="shopContent" :if="item.GroupID" v-for="(item, index) in data2" :key="index">
        <el-checkbox v-model="item.checked" @change="subitemGroupChecked(item)">{{ item.GroupName }}</el-checkbox>
        <br />
        <el-tooltip
          class="item"
          v-for="subitem in item.GroupMallList"
          :key="subitem.MallID"
          effect="dark"
          :content="`${subitem.MallName}【${subitem.MallID}】`"
          placement="top-start"
        >
          <el-checkbox-button @change="subitemChecked(subitem)" v-model="subitem.checked" class="el-checkbox-button"
            >【{{ subitem.MallID }}】{{ subitem.MallName }}
          </el-checkbox-button>
        </el-tooltip>
      </div>
    </div>
    <template #footer>
      <span class="dialog-footer">
        <el-button @click="btnCancel">取 消</el-button>
        <el-button type="primary" @click="btnOk">确 定</el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script>
import { getAllGroupMallList } from '@/api/balanceNotice'
export default {
  name: 'select-mall',
  data() {
    return {
      Searchkey: '',
      checkedAll: false,
      data2: [],
      data: [],
      visibleDialog: false,
      checked: false,
    }
  },
  props: ['visible', 'selectMall'],
  computed: {},
  methods: {
    subitemAllChecked() {
      this.data2.forEach((item) => {
        item.checked = this.checked
        item.GroupMallList.forEach((mallItem) => {
          mallItem.checked = this.checked
          var selectMallIndex = this.Searchkey.findIndex((element) => element == mallItem.MallID)
          if (item.checked) {
            if (selectMallIndex < 0) {
              this.Searchkey.push(mallItem.MallID)
            }
          } else {
            if (selectMallIndex > -1) {
              this.Searchkey.splice(selectMallIndex, 1)
            }
          }
        })
      })
      this.refreshAllChecked()
    },
    close() {
      this.visibleDialog = false
      this.$emit('Close')
    },
    subitemGroupChecked(v1) {
      v1.GroupMallList.forEach((mallItem) => {
        mallItem.checked = v1.checked
        var selectMallIndex = this.Searchkey.findIndex((element) => element == mallItem.MallID)
        if (v1.checked) {
          if (selectMallIndex < 0) {
            this.Searchkey.push(mallItem.MallID)
          }
        } else {
          if (selectMallIndex > -1) {
            this.Searchkey.splice(selectMallIndex, 1)
          }
        }
      })
      this.refreshAllChecked()
    },
    subitemChecked(v1) {
      var selectMallIndex = this.Searchkey.findIndex((element) => element == v1.MallID)
      if (v1.checked) {
        if (selectMallIndex < 0) {
          this.Searchkey.push(v1.MallID)
        }
      } else {
        if (selectMallIndex > -1) {
          this.Searchkey.splice(selectMallIndex, 1)
        }
      }

      this.Searchkeychange(this.Searchkey)
    },
    btnCancel() {
      this.$emit('Close')
    },
    btnOk() {
      var selectMalls = []
      this.data2.forEach((item) => {
        item.GroupMallList.forEach((mallItem) => {
          if (mallItem.checked) {
            selectMalls.push({
              MallId: mallItem.MallID,
              MallName: mallItem.MallName,
            })
          }
        })
      })
      this.$emit('OK', selectMalls)
    },
    initdata() {
      getAllGroupMallList({}).then((response) => {
        this.data2 = response.d.data
        this.data2.forEach((item) => {
          item.checked = false
          this.data.push(...item.GroupMallList)
        })
        this.Searchkey = this.selectMall.map((item) => {
          console.log(item, ' item ')
          return item.MallId
        })
        this.Searchkeychange(this.Searchkey)
      })
    },
    Searchkeychange(v1) {
      this.data2.forEach((item) => {
        item.GroupMallList.forEach((mallItem) => {
          if (v1.some((f) => f == mallItem.MallID)) {
            mallItem.checked = true
          } else {
            mallItem.checked = false
          }
        })
        if (item.GroupMallList.every((f) => f.checked)) {
          item.checked = true
        } else {
          item.checked = false
        }
        this.refreshAllChecked()
      })
    },
    refreshAllChecked() {
      if (this.data2.every((f) => f.checked)) {
        this.checked = true
      } else {
        this.checked = false
      }
    },
  },
  mounted: function () {
    console.log(this.selectMall, 'this.selectMall')
    this.visibleDialog = this.visible
    this.initdata()
  },
}
</script>
<style scoped>
.content {
  height: 600px;
  overflow-y: scroll;
}

.el-checkbox-button /deep/ .el-checkbox-button__inner {
  overflow: hidden;
  white-space: nowrap;
  text-overflow: ellipsis;
  width: 200px;
  display: inline-block;
  border: 1px solid #dcdfe6;
  margin-right: 10px;
  margin-bottom: 10px;
}

.Searchkey {
  margin-left: 30%;
  width: 300px;
}

.checkedAll {
  margin-left: 2%;
}
.el-dialog__header {
  width: 100%;
}
.el-divider--horizontal {
  margin: 10px 0px 0px 0px;
}
.shopContent {
  margin-top: 10px;
}
</style>
