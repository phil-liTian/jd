<template>
  <el-dialog
    class="dialog-batchauth thmemBottomMenu"
    :title="isFileType ? '批量授权（适用于文件夹内的所有页面）' : '权限管理'"
    :visible.sync="visible"
    width="650px"
    :close-on-click-modal="false"
    :append-to-body="true"
    @close="fileClose"
  >
    <div class="dialog-body">
      <el-form>
        <el-form-item :label="'访问范围：'" :label-width="formLabelWidth">
          <el-radio v-model="dataRadio" label="Private">仅协作人可见</el-radio>
          <el-radio
            v-model="dataRadio"
            label="Public"
            :disabled="clickNode && ((isFileType && clickNode.folderRole != 'Owner') || (!isFileType && !['Owner'].includes(currentMember.role)))"
            >项目内公开</el-radio
          >
        </el-form-item>
        <el-form-item label="协作人：" :label-width="formLabelWidth">
          <div class="members" v-if="currentMember">
            <div v-for="(item, index) in form.participators" :key="index" class="memberItem dis_flex">
              <template>
                <div class="name" style="width:200px">
                  {{ item.name }} <span v-if="item.realName && item.name != item.realName">({{ item.realName }})</span>
                </div>
                <div
                  class="authInfo"
                  v-if="
                    ['Owner', 'Maintainer'].includes(currentMember.role) &&
                      item.id != currentMember.id &&
                      !item.type &&
                      !(['Maintainer'].includes(currentMember.role) && ['Owner'].includes(item.role))
                  "
                >
                  <el-select
                    v-model="item.role"
                    @change="val => changerole(val, item, form)"
                    size="small"
                    placeholder="请选择"
                    :disabled="['Guest'].includes(currentMember.role)"
                  >
                    <el-option v-if="['Owner'].includes(currentMember.role)" label="所有者" value="Owner" />
                    <el-option label="可编辑" value="Maintainer" />
                    <el-option label="仅阅读" value="Guest" />
                  </el-select>
                </div>
                <div
                  class="authInfo"
                  v-if="
                    (['Guest'].includes(currentMember.role) ||
                      item.id == currentMember.id ||
                      (['Maintainer'].includes(currentMember.role) && ['Owner'].includes(item.role))) &&
                      !item.type
                  "
                  style="width: 50px;"
                >
                  <span style="color: #606266;font-size: 13px;">{{ authoptions.find(x => x.value == item.role).label }}</span>
                </div>
                <div class="authInfo" v-if="item.type == 'Folder'" style="width: 50px;">
                  <el-button type="text" @click="dialogbatchauthfile = true">查看 ></el-button>
                </div>
                <div v-if="['Owner'].includes(item.role)" class="name-r">
                  <el-popover popper-class="wenhao-pop wenhao-pop600" placement="bottom-start" title="" trigger="click">
                    <ul>
                      <li><span>仅阅读：</span>1）仅限用户浏览查看当前页面数据（只读）；</li>
                      <li><span></span>2）只能查看当前页面的协作人，不支持增删改。</li>
                      <li><span>可编辑：</span>1）支持页面相关操作（编辑、批量修改时间）；</li>
                      <li><span></span>2）支持页面内卡片相关操作（添加、编辑、钻取、联动、创建副本、移除）；</li>
                      <li><span></span>3）支持添加协作人，可分配协作人 “可编辑、仅阅读” 权限。</li>
                      <li><span>所有者：</span>1）除上述可编辑以外，支持页面删除、页面锁定/解锁；</li>
                      <li><span></span>2）支持添加/删除协作人，分配协作人 “所有者、可编辑、仅阅读” 权限。</li>
                    </ul>
                    <i class="wenhao iconfont iconwenhao4" slot="reference"></i>
                  </el-popover>
                </div>
                <span
                  v-if="['Owner'].includes(currentMember.role) && item.id != currentMember.id && !item.type"
                  @click="delMember(index, item)"
                  class="deletename iconfont iconguanbi"
                ></span>
              </template>
            </div>
            <div class="member-foot">
              <div class="addMember dis_flex" v-if="['Owner', 'Maintainer'].includes(currentMember.role)">
                <el-autocomplete
                  v-model="newmember"
                  popper-class="addmember-popper"
                  :fetch-suggestions="querySearch"
                  size="small"
                  clearable
                  placeholder="搜索账号、手机号或姓名"
                  @select="enterInput"
                >
                  <template slot-scope="{ item }">
                    <div class="member-name" :class="{ selected: item.selected }" disabled>{{ item.value }}</div>
                  </template>
                </el-autocomplete>
                <el-button :type="newmember ? 'primary' : ''" :disabled="!newmember" size="small" @click="addMember" style="margin-left: 10px;">
                  添 加
                </el-button>
              </div>
              <div v-if="membertips" class="membertips">
                <span>{{ membertips }}</span>
              </div>
            </div>
          </div>
        </el-form-item>
      </el-form>
    </div>
    <div class="dialog-footer">
      <el-button class="cancel" size="small" @click="visible = false">取 消</el-button>
      <el-button type="primary" size="small" @click="save(isFileType)">保 存</el-button>
    </div>

    <!-- 协作人 查看 -->
    <batch-auth-file-dialog
      v-if="dialogbatchauthfile"
      :dialogfile="dialogbatchauthfile"
      :fileParticipator="fileParticipator"
      @dialogClose="dialogbatchauthfile = false"
    />
  </el-dialog>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import BI_config from '@/utils/config'
import batchAuthFileDialog from '@/components/leftNav/batchAuthFileDialog.vue'
import { getAccountQueryCdp } from '@/api/mpapi'
import { putDashboardParticipator, putFolderParticipator, getDashboard, getFolder } from '@/api/apiV2_dashboard'

export default {
  props: ['isAdd', 'isFile', 'dialogfile', 'clickNode'],
  components: { batchAuthFileDialog },
  data() {
    return {
      visible: false,
      formLabelWidth: '120px',
      isFileType: false,
      dataRadio: 'Private',

      form: {
        participators: [],
      },
      copyparticipators: [],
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
      newmember: '', //新增成员
      membertips: '', //提示词
      memberList: [], //用户列表
      allMemberList: [], //当前项目所有用户列表
      selectMember: '', //选择用户
      currentMember: '', //当前用户

      dialogbatchauthfile: false, //协作人
      fileParticipator: '',
    }
  },
  computed: {
    ...mapState({
      leftNav: state => state.leftNav,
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
    this.isFileType = this.isFile
    this.getDashboardDetail()
  },
  methods: {
    getDashboardDetail() {
      if (this.isFile) {
        getFolder(this.clickNode.id).then(v => {
          if (v.data) {
            const { participators, participatorScope } = v.data
            this.form.participators = participators || []
            this.dataRadio = participatorScope || 'Private'
            this.copyparticipators = _.cloneDeep(participators)
          }
          this.initAccount()
        })
      } else {
        getDashboard(this.clickNode.id).then(v => {
          if (v.data) {
            const { participators, participatorScope, folderID } = v.data
            this.dataRadio = participatorScope || 'Private'
            this.copyparticipators = _.cloneDeep(participators)
            this.updateParticipators(folderID, participators)
          }
        })
      }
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
          const findFileItem = this.fileParticipator && this.fileParticipator.participators.find(x => x.id == this.basicInfo.user.id)
          currentMem.role = [(findItem && findItem.role) || '', (findFileItem && findFileItem.role) || ''].includes('Owner')
            ? 'Owner'
            : [(findItem && findItem.role) || '', (findFileItem && findFileItem.role) || ''].includes('Maintainer')
            ? 'Maintainer'
            : 'Guest'
        }
        this.currentMember = currentMem
      })
    },
    async updateParticipators(folderID, dashboardParticipators) {
      if (folderID && (this.basicInfo.authInfo.isSuperAdmin || (this.clickNode && this.clickNode.folderRole))) {
        await getFolder(folderID).then(v => {
          if (v.data) {
            const { participators, participatorScope, name } = v.data

            const ownerList1 = participators.filter(x => x.role == 'Owner')
            const elseList1 = participators.filter(x => x.role !== 'Owner')
            const folderItem = {
              name: `「${name}」协作人`,
              type: 'Folder',
              folderID,
              participatorScope,
              participators: [...ownerList1, ...elseList1],
            }
            this.fileParticipator = folderItem

            const ownerList = dashboardParticipators.filter(x => x.role == 'Owner')
            const elseList = dashboardParticipators.filter(x => x.role !== 'Owner')
            this.form.participators = [...ownerList, folderItem, ...elseList]
          }
        })
      } else {
        this.form.participators = dashboardParticipators || []
      }
      this.initAccount()
    },
    fileClose() {
      this.dataRadio = 'Private'
      this.$emit('batchAuthDialogClose')
    },
    save(isFile) {
      const newParticipators = this.form.participators
        .filter(x => {
          return x.type != 'Folder'
        })
        .map(x => {
          const findCopy = this.copyparticipators.find(c => c.id == x.id)
          if (findCopy) {
          }
          return {
            op: findCopy ? 'U' : 'C',
            participator: {
              id: x.id,
              name: x.name,
              role: x.role,
            },
          }
        })
      const delParticipators = this.copyparticipators
        .filter(c => !newParticipators.find(p => p.participator.id == c.id))
        .map(c => {
          return {
            op: 'D',
            participator: {
              id: c.id,
              name: c.name,
              role: c.role,
            },
          }
        })
      let participators = [...newParticipators, ...delParticipators].filter(x => !(x.participator.id == this.basicInfo.user.id && x.op == 'U'))
      if (this.currentMember.role != 'Owner') {
        participators = participators.filter(x => !(x.role == 'Owner' && x.op == 'U'))
      }

      if (isFile) {
        const param = {
          folderID: this.clickNode.id,
          participatorScope: this.dataRadio,
          participators,
        }
        putFolderParticipator(param).then(v => {
          this.$message({
            type: 'success',
            message: '协作人更新成功!',
          })
          this.$emit('changeMenu')
        })
      } else {
        const param = {
          dashboardID: this.clickNode.id,
          participatorScope: this.dataRadio,
          participators,
        }
        putDashboardParticipator(param).then(v => {
          this.$message({
            type: 'success',
            message: '协作人更新成功!',
          })
          this.$emit('changeMenu')
        })
      }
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

    enterInput(item) {
      if (item.selected) return
      this.membertips = ''
      this.selectMember = item
    },
    async querySearch(queryString, cb) {
      if (this.newmember) {
        const res = await getAccountQueryCdp({ mallIdLists: this.projectMalls.map(x => x.id), keyWord: this.newmember })
        this.memberList = res?.d?.data || []
      } else {
        this.memberList = _.cloneDeep(this.allMemberList)
      }
      const results = this.memberList
        .map(x => {
          if (x.name && x.accountNo) {
            x.value = `${x.name}（${x.accountNo}）`
          } else {
            x.value = x.name || x.accountNo
          }
          if (this.form.participators.find(c => c.name == x.value)) {
            x.selected = true
          } else {
            x.selected = false
          }
          return x
        })
        .filter(x => x.id != this.basicInfo.user.id)
      cb(results)
    },

    addMember() {
      if (!this.newmember) {
        this.membertips = 'MP账号不能为空！'
        return
      }
      //不能重复
      const members = this.form.participators.map(x => x.name)
      if (members.includes(this.newmember)) {
        this.membertips = '不能重复添加！'
        return
      }

      const findMember = this.memberList.find(x => x.value == this.newmember)
      if (!findMember) {
        this.membertips = '请选择正确MP账号！'
      }
      const addmember = {
        id: findMember.id,
        name: findMember.accountNo,
        role: 'Guest',
      }
      this.form.participators.push(addmember)
      this.newmember = ''
    },
    changerole(val, item) {},
    delMember(idx, item) {
      this.$confirm('确定删除当前协作人?', '提示', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning',
      })
        .then(async () => {
          this.form.participators.splice(idx, 1)
          const param = {
            id: this.editinfo.id,
            participatorName: item.name,
          }
          deleteParticipator(param).then(v => {
            const item = {
              id: this.editinfo.id,
              participators: this.form.participators,
            }
            this.$emit('memberchange', item)
          })
        })
        .catch(() => {})
    },
    closeDialog() {
      this.membertips = ''
      this.newmember = ''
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
.wenhao-pop600 {
  ul {
    li {
      display: flex;
      margin-bottom: 5px;
      span {
        flex-shrink: 0;
        width: 60px;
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
          .member-foot {
            ::v-deep .addMember {
              .el-input,
              .el-autocomplete {
                width: 250px;
              }
              .addbtn {
                margin-left: 15px;
                @include high_color1($highcolor-cheng);
                cursor: pointer;
              }
            }
            .membertips {
              span {
                color: red;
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
