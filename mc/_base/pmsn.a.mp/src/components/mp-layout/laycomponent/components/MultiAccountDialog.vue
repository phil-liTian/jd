<template>
  <el-dialog
    :visible.sync="visible"
    :show-close="false"
    :close-on-click-modal="false"
    custom-class="multi-account-dialog"
    width="450px"
    center
    append-to-body
  >
    <div slot="title" class="dialog-header">
      <div class="dialog-title">请选择需要登录的账号</div>
      <div class="dialog-subtitle">您当前的手机号关联了多个账号，请选择其一继续访问</div>
    </div>

    <ul class="account-list">
      <li v-if="loading" class="account-loading">
        <i class="el-icon-loading"></i> 加载中...
      </li>
      <li
        v-else
        v-for="item in accountList"
        :key="item.userName"
        class="account-item"
        @click="$emit('select', item)"
      >
        <div class="account-avatar">
          <img v-if="item.avatar" :src="formatAvatar(item.avatar)" :alt="item.userName" />
          <span v-else class="avatar-placeholder">{{ (item.userName || '').charAt(0) }}</span>
        </div>
        <div class="account-info">
          <div class="account-top">
            <span class="account-name">{{ item.userName }}</span>
            <span v-if="item.userTypeName" class="account-type">{{ item.userTypeName }}</span>
          </div>
          <div v-if="item.orgName" class="account-org">{{ item.orgName }}</div>
        </div>
        <i class="el-icon-arrow-right account-arrow" />
      </li>
    </ul>

    <div slot="footer" class="dialog-footer">
      <span class="back-btn" @click="$emit('close')">返回上级页面</span>
    </div>
  </el-dialog>
</template>

<script>
import { formatImgUrl } from '../../utils/index.js'
export default {
  name: 'MultiAccountDialog',
  props: {
    visible: {
      type: Boolean,
      default: false,
    },
    accountList: {
      type: Array,
      default: () => [],
    },
    loading: {
      type: Boolean,
      default: false,
    },
    imgPath: {
      type: String,
      default: '',
    },
  },
  methods: {
    formatAvatar (avatar) {
      return formatImgUrl(this.imgPath, avatar, 40, 40)
    },
  },
}
</script>

<style lang="scss">
.multi-account-dialog {
  border-radius: 8px;

  .el-dialog__header {
    padding: 24px 24px 0;
  }

  .el-dialog__body {
    padding: 16px 24px;
  }

  .el-dialog__footer {
    padding: 0 24px 20px;
    text-align: center;
  }
}
</style>

<style lang="scss" scoped>
.dialog-header {
  .dialog-title {
    font-size: 16px;
    font-weight: 600;
    color: #303133;
    margin-bottom: 10px;
  }

  .dialog-subtitle {
    padding-bottom: 15px;
    font-size: 13px;
    color: #909399;
  }
}

.account-list {
  list-style: none;
  margin: 0;
  padding: 0;
}

.account-loading {
  list-style: none;
  text-align: center;
  padding: 24px 0;
  color: #909399;
  font-size: 14px;
}

.account-item {
  display: flex;
  align-items: center;
  padding: 12px 8px;
  border-bottom: 1px solid #f0f0f0;
  cursor: pointer;
  transition: background 0.2s;
  border-radius: 6px;

  &:last-child {
    border-bottom: none;
  }

  &:hover {
    background: #f5f7fa;
  }
}

.account-avatar {
  width: 40px;
  height: 40px;
  border-radius: 50%;
  overflow: hidden;
  flex-shrink: 0;
  margin-right: 15px;
  background: #e6f0fd;
  display: flex;
  align-items: center;
  justify-content: center;

  img {
    width: 100%;
    height: 100%;
    object-fit: cover;
  }

  .avatar-placeholder {
    font-size: 16px;
    font-weight: 600;
    color: #409eff;
    text-transform: uppercase;
  }
}

.account-info {
  flex: 1;
  min-width: 0;

  .account-top {
    display: flex;
    align-items: center;
    gap: 6px;
    margin-bottom: 6px;
  }

  .account-name {
    font-size: 14px;
    color: #303133;
    font-weight: 500;
  }

  .account-type {
    font-size: 12px;
    color: #409eff;
    background: #ecf5ff;
    padding: 1px 6px;
    border-radius: 4px;
    white-space: nowrap;
  }

  .account-org {
    font-size: 12px;
    color: #909399;
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
  }
}

.account-arrow {
  color: #c0c4cc;
  font-size: 14px;
  flex-shrink: 0;
  margin-left: 8px;
}

.dialog-footer {
  .back-btn {
    font-size: 14px;
    color: #606266;
    cursor: pointer;

    &:hover {
      color: #409eff;
    }
  }
}
</style>