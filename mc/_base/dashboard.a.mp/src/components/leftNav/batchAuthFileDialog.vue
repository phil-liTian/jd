<template>
  <el-dialog
    class="dialog-batchauth thmemBottomMenu"
    :title="fileParticipator.name"
    :visible.sync="visible"
    width="650px"
    :close-on-click-modal="false"
    :append-to-body="true"
    @close="fileClose"
  >
    <div class="dialog-body">
      <el-form>
        <el-form-item :label="'访问范围：'" :label-width="formLabelWidth">
          <el-radio v-model="dataRadio" label="Private" disabled>仅协作人可见</el-radio>
          <el-radio v-model="dataRadio" label="Public" disabled>项目内公开</el-radio>
        </el-form-item>
        <el-form-item label="协作人：" :label-width="formLabelWidth">
          <div class="members">
            <div v-for="(item, index) in form.participators" :key="index" class="memberItem dis_flex">
              <template>
                <div class="name" style="width:200px">
                  {{ item.name }} <span v-if="item.realName && item.name != item.realName">({{ item.realName }})</span>
                </div>
                <div class="authInfo" style="width: 50px;">
                  <span style="color: #606266;font-size: 13px;">{{ authoptions.find(x => x.value == item.role).label }}</span>
                </div>
                <div v-if="['Owner'].includes(item.role)" class="name-r">
                  <el-popover popper-class="wenhao-pop wenhao-pop600" placement="bottom-start" title="" trigger="click">
                    <ul>
                      <li><span>仅阅读：</span>1）仅限用户浏览查看当前文件夹以及文件夹内的所有页面（只读）；</li>
                      <li><span></span>2）只能查看当前文件夹及文件夹内所有页面的协作人，不支持增删改。</li>
                      <li><span>可编辑：</span>1）支持当前文件夹信息编辑；</li>
                      <li><span></span>2）支持当前文件夹内的所有页面相关操作（文件夹内页面移动、页面编辑、批量修改时间）；</li>
                      <li><span></span>3）支持当前文件夹所有页面内卡片相关操作（添加、编辑、钻取、联动、创建副本、移除）；</li>
                      <li><span></span>4）支持添加协作人，可分配协作人 “可编辑、仅阅读” 权限。</li>
                      <li><span>所有者：</span>1）除上述可编辑以外，支持当前文件夹删除、文件夹内所有页面删除、页面锁定/解锁以及页面移动到其他文件夹；</li>
                      <li><span></span>2）支持添加/删除协作人，分配协作人 “所有者、可编辑、仅阅读” 权限。</li>
                    </ul>
                    <i class="wenhao iconfont iconwenhao4" slot="reference"></i>
                  </el-popover>
                </div>
              </template>
            </div>
          </div>
        </el-form-item>
      </el-form>
    </div>
  </el-dialog>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import BI_config from '@/utils/config'
import { getAccountQueryCdp } from '@/api/mpapi'
import { putDashboardParticipator, putFolderParticipator, getDashboard, getFolder } from '@/api/apiV2_dashboard'

export default {
  props: ['dialogfile', 'fileParticipator'],
  data() {
    return {
      visible: false,
      formLabelWidth: '120px',
      dataRadio: 'Private',

      form: {
        participators: [],
      },
      authoptions: [
        {
          value: 'Owner',
          label: '所有者',
        },
        {
          value: 'Maintainer',
          label: '可编辑',
        },
        {
          value: 'Guest',
          label: '仅阅读',
        },
      ],
      memberList: [], //用户列表
      allMemberList: [], //当前项目所有用户列表
      currentMember: '', //当前用户
    }
  },
  computed: {
    ...mapState({
      basicInfo: state => state.basicInfo,
      projectMalls: state => state.projectMalls,
    }),
  },
  watch: {
    dialogEditMember: function() {
      if (this.dialogEditMember) this.dialogvisible = this.dialogEditMember
    },
    dialogvisible: function() {
      if (!this.dialogvisible) this.$emit('changeAddEditMember', this.dialogvisible)
    },
  },
  created() {
    this.visible = this.dialogfile
    this.getDashboardDetail()
  },
  methods: {
    getDashboardDetail() {
      const { participators, participatorScope } = this.fileParticipator
      this.form.participators = participators || []
      this.dataRadio = participatorScope || 'Private'
    },
    initAccount() {
      getAccountQueryCdp({ mallIdLists: this.projectMalls.map(x => x.id), keyWord: '' }).then(v => {
        this.allMemberList = v?.d?.data || []
        let currentMem = {
          accountNo: this.basicInfo.user.name,
          id: this.basicInfo.user.id,
          mobile: '',
          name: this.basicInfo.user.name,
          selected: false,
          value: '',
        }
        if (this.basicInfo.authInfo.isSuperAdmin) {
          currentMem.role = 'Owner'
        } else {
          const findItem = this.form.participators.find(x => x.id == this.basicInfo.user.id)
          currentMem.role = findItem.role
        }
        this.currentMember = currentMem
      })
    },
    fileClose() {
      this.dataRadio = 'Private'
      this.$emit('dialogClose')
    },

    //获取文字宽度
    getWordsWidth: v => {
      let $span = document.createElement('span')
      document.body.appendChild($span)
      $span.innerText = v
      let w = $span.offsetWidth + 15
      document.body.removeChild($span)
      return w
    },
  },
}
</script>

<style lang="scss">
.dialog-batchauth {
  .el-dialog {
    .el-dialog__body {
      .el-form {
        margin-bottom: 30px;
        .el-form-item {
          margin-bottom: 10px;
          .members {
            .memberItem {
              .el-select {
                width: 100%;
                border: none;
                .el-input {
                  input {
                    height: 16px;
                    line-height: 16px;
                    border: none !important;
                    text-align: left;
                    padding-left: 0;
                  }
                  .el-input__inner {
                    color: #606266 !important;
                    padding-right: 20px;
                  }

                  .el-input__suffix {
                    top: -2px;
                  }
                  &.is-focus {
                    .el-input__suffix {
                      top: 0;
                    }
                  }
                }
              }
            }
          }
          .el-radio {
            @include theme_color2($theme-dark);
          }
          .urllink {
            margin-top: 10px;
            @include theme_border_color($theme-border-light);
            min-height: 60px;
            max-height: 100px;
            overflow: auto;
          }
          .errurltips {
            display: block;
            color: red;
            line-height: 24px;
            font-size: 12px;
          }
        }
        .el-input {
          width: 400px;
        }
      }
    }
  }
}
</style>

<style lang="scss" scoped>
.dialog-batchauth {
  .el-dialog {
    max-width: 715px;
    min-width: 500px;
    .el-form {
      width: 80%;
      margin: 0 auto;
      .el-form-item {
        .members {
          min-height: 150px;
          max-height: 300px;
          overflow-y: auto;
          &::-webkit-scrollbar-thumb {
            background-color: rgba(0, 0, 0, 0.2) !important;
          }
          .memberItem {
            .name {
              height: 32px;
              background: rgba(233, 243, 254, 1);
              text-align: left;
              line-height: 32px;
              padding-left: 10px;
              padding-right: 10px;
              border-radius: 32px;
              margin-right: 10px;
            }
            .name-r {
              span {
                margin-right: 5px;
              }
            }
            .authInfo {
              width: 75px;
              // margin-right: 15px;
              ::v-deep .el-select {
                .el-input {
                  width: 100%;
                }
              }
            }
            .deletename {
              cursor: pointer;
              font-size: 14px;
              &:hover {
                @include high_color1($highcolor-cheng);
              }
            }
          }
        }
      }
    }
  }
}
.addmember-popper {
  .member-name {
    &.selected {
      @include high_color1($highcolor-cheng);
    }
  }
}
</style>
