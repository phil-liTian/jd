<template>
  <div class="page-main-scroll" :class="{ hasnes: news && news.isShow && news.detailUrl }">
    <div class="main">
      <div class="home-top dis_flex" style="width:100%">
        <h2>个人详情</h2>
      </div>

      <div class="body">
        <el-row class="detail">
          <el-col :span="6">
            <div class="module">
              <h3 class="collapse-title">
                用户信息
              </h3>
              <div class="collapse-content">
                <div class="property" v-for="(item, idx) in properties" :key="idx">
                  <div class="property-c">
                    <span class="tit">{{ item.name }}</span>
                    <span class="value" :class="{ 'mosaic-set': mosaicFields.includes(item.code) }">{{ formatDisplay(item) }}</span>
                  </div>
                </div>

                <template v-if="extendPropertyGroups.length > 0">
                  <div class="property-extend">
                    <span class="title">
                      用户项目属性
                      <!-- <el-popover
                        placement="top-end"
                        width="200"
                        trigger="hover"
                        content="用户扩展信息与单项目密切相关，即同一用户在同一集团项目中的不同项目部分用户信息不一样。"
                      >
                        <i class="wenhao iconfont iconwenhao4 wehhaoicon" slot="reference"></i>
                      </el-popover> -->
                    </span>
                    <span v-if="isGroupProject">
                      <el-select :class="{ 'mosaic-set': needMosaic }" size="small" v-model="mallId" @change="onMallSelected">
                        <el-option :class="{ 'mosaic-set': needMosaic }" v-for="mall in malls" :key="mall.id" :label="mall.name" :value="mall.id"></el-option>
                      </el-select>
                    </span>
                  </div>
                  <div class="property" v-for="item in extendProperties" :key="item.name" v-show="extendProperties.length">
                    <div class="property-c">
                      <span class="tit">{{ item.name }}</span>
                      <span class="value" :class="{ 'mosaic-set': mosaicFields.includes(item.code) }">{{ formatDisplay(item) }}</span>
                    </div>
                  </div>
                </template>
              </div>
            </div>
            <!-- <div class="module" v-if="features && features.length > 0">
              <div class="tag-group">
                <div class="title">
                  <span
                    >用户自定义属性
                    <el-popover placement="top-start" width="200" trigger="hover" content="项目可根据业务需要，基于标签能力自定义用户属性">
                      <i class="wenhao iconfont iconwenhao4 wehhaoicon" slot="reference"></i>
                    </el-popover>
                  </span>
                </div>
                <div class="feature-item" v-for="(item, index) in features" :key="index">
                  <label>{{ item.title }}</label>
                  <span>{{ item.content }}</span>
                </div>
              </div>
            </div> -->
            <div class="module">
              <h3 class="collapse-title">
                用户标签
              </h3>
              <div class="tag-group" v-for="(item, index) in tagSummary.others" :key="index" :class="setGroupTagClass(index)">
                <div class="title">
                  <span class="dot badge"></span>
                  <span>{{ item.group }}</span>
                </div>
                <div class="content">
                  <div class="tag badge" v-for="(value, validx) in item.values" :key="validx">{{ value }}</div>
                </div>
              </div>
            </div>
          </el-col>
          <el-col :span="18">
            <div class="module">
              <!-- <consume-info></consume-info> -->
              <userAssets />
            </div>
            <div class="module">
              <activity-info></activity-info>
            </div>
          </el-col>
        </el-row>
      </div>
    </div>
  </div>
</template>

<script>
import { mapState } from 'vuex'
import consumeInfo from '@/views/User/consumeInfo'
import activityInfo from '@/views/User/activityInfo'
import userAssets from '@/views/User/userAssets'

import { getCouponCount, getUserProperty, getUserPropertyExtend, getLabelSummary } from '@/api/bi'
import { getUserFeature } from '@/api/userport'
import { userFields } from './user'

export default {
  name: 'user',
  data() {
    return {
      username: '',
      properties: [],
      tagSummary: {
        actives: [],
        stages: [],
        values: [],
        others: [],
      },
      features: [],
      couponCount: 0,
      memberCardBonus: 0,

      malls: [],
      mallId: 0,
      extendProperties: [],
      extendPropertyGroups: [],
      userProperties: {},
      allproperties: [],

      needMosaic: false,
      mosaicFields: [],
    }
  },
  components: { consumeInfo, activityInfo, userAssets },
  computed: {
    ...mapState({
      isGroupProject: state => state.basicInfo.project.type == 'Group',
      news: state => state.news,
      basicInfo: state => state.basicInfo,
    }),
  },
  methods: {
    formatDisplay(property) {
      // 工作地经纬度 特殊处理
      if (property.code === '_workplace' && property.value.includes('_')) {
        const vals = property.value.split('_')
        property.value = `${vals[0] && Number(vals[0]).toFixed(4)}°N，${vals[1] && Number(vals[1]).toFixed(4)}°E`
      }
      return this.$commonJs.formatDisplay(property.value, property.displayType)
    },
    setGroupTagClass(index) {
      return 'index-' + index
    },
    onMallSelected() {
      this.extendProperties = this.extendPropertyGroups.filter(x => x.projectIDs?.includes(this.mallId))
    },
    filterFields(obj) {
      return obj
        .map(x => {
          let findItem = this.allproperties.find(m => m.code == x)
          if (findItem && userFields[findItem.code]) {
            findItem.name = userFields[findItem.code]
          }
          return findItem
        })
        .filter(x => x)
    },
    async getLabelSummary() {
      let userID = this.$route.query.userID
      if (!userID) return

      let tagSummary = await getLabelSummary({ userID: userID })
      this.tagSummary = tagSummary.data
    },
    async getUserProperty() {
      let userID = this.$route.query.userID
      if (!userID) return

      let { properties, extendProperties, memberCardBonus, projects } = (await getUserProperty({ userID: userID })).data

      this.userProperties = { properties, extendProperties }
      // this.getAllProperties()
      this.initProperties(properties)
      // this.extendPropertyGroups = extendProperties
      this.extendPropertyGroups = properties.filter(x => x.projectIDs?.length)
      this.memberCardBonus = memberCardBonus
      let username = properties.find(x => x.code == '_name')
      this.username = username ? username.value : ''
      let uid = properties.find(x => x.code == '_uid')
      // if (uid) {
      //   let couponCount = await getCouponCount({ userID: uid.value })
      //   this.couponCount = couponCount.data
      // }
      // this.malls = this.extendPropertyGroups.map((properties, index) => {
      //   let mallName = properties.find(x => x.code == '_userex_mall_name')
      //   return {
      //     index: index,
      //     name: mallName.value,
      //   }
      // })
      this.malls = projects
      this.mallId = projects[0] && projects[0].id
      if (this.extendPropertyGroups.length > 0) {
        this.onMallSelected()
      }
    },
    initProperties(properties) {
      this.properties = properties.filter(x => !x.projectIDs?.length)

      // this.properties = []
      // const idMapCodes = ['_user_mid', '_uuid', '_face_id', '_uid', '_mobile']
      // const basicInfoCodes = [
      //   '_name',
      //   '_nick_name',
      //   '_gender',
      //   '_age',
      //   '_birthday',
      //   '_constellation',
      //   '_marital',
      //   '_has_children',
      //   '_children_count',
      //   '_id_card',
      //   '_user_education',
      //   '_user_business',
      //   '_user_income',
      //   '_user_conveyance',
      //   '_province',
      //   '_city',
      //   '_area',
      //   '_address',
      //   '_workplace',
      //   '_email',
      // ]
      // const registerInfoCodes = ['_register_time', '_register_source', '_reference', '_user_status', '_membercard_bonus']
      // const idMapitem = {
      //   name: 'ID Mapping',
      //   children: this.filterFields(idMapCodes),
      // }
      // const basicInfo = {
      //   name: '基本信息',
      //   children: this.filterFields(basicInfoCodes),
      // }
      // const registerInfo = {
      //   name: '注册信息',
      //   children: this.filterFields(registerInfoCodes),
      // }

      // this.properties = [idMapitem, basicInfo, registerInfo]
    },
    getAllProperties() {
      const { properties, extendProperties } = this.userProperties
      let newlist = []
      newlist = newlist.concat(properties)
      const filterextend = (extendProperties[this.mallIndex] && extendProperties[this.mallIndex].filter(p => !['_userex_mall_name'].includes(p.code))) || []
      newlist = newlist.concat(filterextend)
      this.allproperties = newlist
    },
    async getUserFeatures() {
      let userID = this.$route.query.userID
      if (!userID) return
      const res = await getUserFeature({ userID: userID })
      this.features = res.data
    },
  },
  created() {
    this.getUserProperty()
    this.getLabelSummary()
    this.getUserFeatures()
  },
  mounted() {
    this.needMosaic = this.basicInfo.project.needMosaic
    this.mosaicFields = this.basicInfo.project.mosaicFields || []
  },
}
</script>

<style lang="scss" scoped>
.page-main-scroll {
  position: absolute;
  width: calc(100% - 38px);
  height: calc(100% - 38px);
  overflow: auto;
  &.hasnes {
    height: calc(100% - 120px);
  }
}
.main {
  .home-top {
    color: #244159;
    padding: 0 15px 0 20px;
    transition: 0.3s ease-in-out;
    border-bottom: 1px solid #e8ecf6;
  }

  .body {
    padding: 16px;

    .module {
      background: #fff;
      font-size: 14px;
      border: 1px solid #e8ecf6;
      border-radius: 10px;
    }

    .el-row.summary {
      .el-col {
        padding-right: 10px;
        &:last-child {
          padding-right: 0;
        }
        &:first-child {
          border-left: 8px solid #929daa;
          border-radius: 5px 0 0 5px;
        }

        .module {
          display: flex;
          font-size: 14px;
          min-height: 150px;
          align-items: center;

          .left {
            margin: 0 30px;
            text-align: center;

            span {
              display: block;
              margin-top: 10px;
            }
          }

          .line {
            height: 50px;
            border-left: 1px solid #e8ecf6;
          }

          .right {
            margin-left: 30px;
            div {
              display: flex;
              margin-bottom: 10px;
              &:last-child {
                margin-bottom: 0;
              }
            }
            div.tag {
              color: #fff;
              padding: 2px 10px;
              border-radius: 20px;
            }
            div.tag.stage {
              background: #77c7bc;
            }
            div.tag.value {
              background: #dbb860;
            }
            div.tag.activity {
              background: #adc777;
            }
            i {
              color: #929daa;
              font-size: 20px;
              margin-right: 10px;
            }
          }
        }
      }
    }

    .el-row.detail {
      .el-col {
        padding-right: 10px;
        &:last-child {
          padding-right: 0;
        }

        .module {
          margin-bottom: 10px;
          padding: 10px 0;
          &:last-child {
            margin-bottom: 0;
          }

          .collapse-title {
            color: #244159;
            font-size: 16px;
            margin-left: 20px;
            margin-bottom: 10px;
          }
          .collapse-content {
            padding: 0 20px;

            .property-extend {
              display: flex;
              font-size: 14px;
              border-top: 1px solid #e8ecf6;
              margin-top: 10px;
              padding-top: 10px;
              line-height: 28px;
              justify-content: space-between;

              .title {
                color: #244159;
                font-size: 16px;
                font-weight: bold;
              }
            }
            .property {
              margin-bottom: 5px;
              h3 {
                border-bottom: 1px solid #e8ecf6;
                padding-bottom: 5px;
                margin-bottom: 10px;
                color: #929daa;
              }
            }
            .property-c {
              display: flex;
              font-size: 14px;
              line-height: 28px;
              justify-content: space-between;
              .tit {
                color: #7b829d;
              }
              span {
                white-space: nowrap;
              }
              span.value {
                overflow: hidden;
                margin-left: 20px;
                text-overflow: ellipsis;
              }
            }
          }

          .tag-group {
            padding: 5px 20px;
            .badge {
              background: #86bf87;
            }
            .title {
              display: flex;
              font-weight: bold;
              align-items: center;
              margin-bottom: 10px;
              color: #244159;
              font-size: 14px;
              span.dot {
                width: 6px;
                height: 14px;
                display: inline-block;
                margin-right: 10px;
                border-radius: 5px;
                vertical-align: middle;
              }
            }
            .content {
              display: flex;
              flex-wrap: wrap;
              .tag {
                color: #fff;
                margin: 0 10px 10px 0;
                padding: 2px 10px;
                white-space: nowrap;
                border-radius: 20px;
                &:last-child {
                  margin-right: 0;
                }
              }
            }
            .feature-item {
              display: flex;
              line-height: 28px;
              label {
                flex: 1;
                white-space: nowrap;
              }
              span {
                overflow: hidden;
                margin-left: 20px;
                text-overflow: ellipsis;
                white-space: nowrap;
              }
            }
          }
          .tag-group.index-1 .badge {
            background: #b2aae7;
          }
          .tag-group.index-2 .badge {
            background: #7ba7e0;
          }
          .tag-group.index-3 .badge {
            background: #7bc5e0;
          }
          .tag-group.index-4 .badge {
            background: #f0b17e;
          }
          .tag-group.index-5 .badge {
            background: #6ec4b9;
          }
          .tag-group.index-6 .badge {
            background: #dcb959;
          }
          .tag-group.index-7 .badge {
            background: #a9c66e;
          }
          .tag-group.index-8 .badge {
            background: #77c7bc;
          }
        }
      }
    }
  }
}
::v-deep .el-collapse {
  .el-collapse-item__header {
    border-bottom: 1px solid #e8ecf6;
  }
  .el-collapse-item__content {
    margin-top: 10px;
    color: #244159;
  }
}
</style>
