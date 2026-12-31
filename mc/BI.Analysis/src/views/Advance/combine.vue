<template>
  <div class="combine">
    <div v-for="(rela, relaidx) in showRelation" :key="relaidx" class="item">
      <div v-if="rela.left && relaidx == 0" class="left propname" :class="{ cardchange: rela.leftchange }">
        <span
          ><i v-if="rela.leftCard.isdeletecard">(已删除)</i> {{ rela.leftCard.name }}<b>({{ rela.leftCard.id }})</b></span
        >
        <i>
          <b v-if="rela.leftchange && !rela.leftCard.isdeletecard" @click="updatecard(relaidx, 'left')">更新</b>
          <b @click="delcard(relaidx, 'left')">删除</b>
        </i>
      </div>
      <div v-if="rela.left && rela.right" class="bridge">
        <el-popover
          v-if="rela.join != 'cross'"
          popper-class="bridge-pop"
          placement="bottom"
          title
          width="510"
          trigger="click"
          v-model="rela.visible"
          @hide="hidepop"
        >
          <div class="bridge-box" :key="bridgeImgKey">
            <ul>
              <li v-for="(img, imgidx) in bridgeImgs" :class="{ active: img.join == rela.join }" @click="checkimg(img.join, relaidx)" :key="imgidx">
                <img :src="img.url" alt />
                <span>{{ img.name }}</span>
              </li>
            </ul>
            <div class="bridge-list">
              <ul>
                <li>
                  <span class="datasource">事件源</span>
                  <span class="equal"></span>
                  <span class="relation">关联字段</span>
                  <span class="delete"></span>
                </li>
                <li v-for="(list, listidx) in rela.bridgeTable" :key="listidx">
                  <span class="datasource">
                    <el-select
                      v-model="list.leftmodel"
                      placeholder="请选择"
                      size="mini"
                      @change="model => checkdatasource(model, relaidx)"
                      @visible-change="visibleselect(relaidx, rela, listidx)"
                    >
                      <el-option
                        v-for="item in rela.leftcolumns"
                        :key="item.alias"
                        :label="item.title"
                        :value="item.alias"
                        :disabled="item.disabled"
                      ></el-option>
                    </el-select>
                  </span>
                  <span class="equal">=</span>
                  <span class="relation">
                    <el-select
                      v-model="list.rightmodel"
                      placeholder="请选择"
                      size="mini"
                      @change="checkrelation(relaidx)"
                      @visible-change="visibleselect(relaidx, rela, listidx)"
                    >
                      <el-option
                        v-for="item in rela.rightcolumns"
                        :key="item.alias"
                        :label="item.title"
                        :value="item.alias"
                        :disabled="item.disabled"
                      ></el-option>
                    </el-select>
                  </span>
                  <span class="delete">
                    <i v-if="list.leftmodel && list.rightmodel" @click="delbridgeTable(relaidx, listidx)">删除</i>
                  </span>
                </li>
              </ul>
              <div class="btns">
                <el-button class="cancel" size="small" @click="rela.visible = false">取 消</el-button>
                <el-button type="primary" size="small" @click="save(relaidx)">确 定</el-button>
              </div>
            </div>
          </div>
          <div class="bridge-img" slot="reference">
            <img :src="require('@/assets/images/icon/combine' + rela.join + '.png')" />
          </div>
        </el-popover>
        <div v-else class="bridge-img" slot="reference">
          <img :src="require('@/assets/images/icon/combinefull.png')" />
        </div>
      </div>
      <div v-if="rela.right" class="right propname" :class="{ cardchange: rela.rightchange }">
        <span
          ><i v-if="rela.rightCard.isdeletecard">(已删除)</i> {{ rela.rightCard.name }}<b>({{ rela.rightCard.id }})</b></span
        >
        <i>
          <b v-if="rela.rightchange && !rela.rightCard.isdeletecard" @click="updatecard(relaidx, 'right')">更新</b>
          <b @click="delcard(relaidx, 'right')">删除</b>
        </i>
      </div>
    </div>
  </div>
</template>

<script>
import datajs from '@/jsondatas/staticdata.js'
import { getAdvanceColumns } from '@/api/bi.js'
import combinejs from './combinejs'
export default {
  props: ['advances', 'relations', 'analyseslist'],
  data() {
    return {
      copyrelations: [],
      allBookmarks: [],
      cacheRelation: [], //缓存数组 ,如果取消 显示数组 等于 缓存数组
      showRelation: [], //显示数组

      bridgeImgKey: 0,
      bridgeImgs: datajs.bridgeImgs,
    }
  },
  computed: {},
  created() {
    this.cacheRelation = this.initRelation()
    this.showRelation = JSON.parse(JSON.stringify(this.cacheRelation))
  },
  methods: {
    //处理传进来的relations 增加每个卡片的 事件源，关联字段
    initRelation() {
      let showlist = []
      this.copyrelations = this.relations
      this.advances.forEach(x => {
        this.allBookmarks = this.allBookmarks.concat(x.bookmarks)
      })
      showlist = this.copyrelations.map(x => {
        // let left = this.allBookmarks.find(ad => {
        //   return ad.id == x.left
        // })
        let leftcard = this.analyseslist.find(ad => {
          return ad.id == x.left
        })
        // let right = this.allBookmarks.find(ad => {
        //   return ad.id == x.right
        // })
        let rightcard = this.analyseslist.find(ad => {
          return ad.id == x.right
        })
        x.visible = false
        x.leftCard = leftcard
        x.rightCard = rightcard
        if (leftcard) {
          x.leftcolumns = leftcard.columns.filter(col => {
            return col.usage == 'Group'
          })
          x.leftchange = leftcard.ischange
        } else {
          x.leftcolumns = {}
        }
        if (rightcard) {
          x.rightcolumns = rightcard.columns.filter(col => {
            return col.usage == 'Group'
          })
          x.rightchange = rightcard.ischange
        } else {
          x.rightcolumns = {}
        }
        if (x.pairs.length > 0) {
          x.bridgeTable = x.pairs.map(p => {
            let bt = {
              leftmodel: p.left,
              rightmodel: p.right,
            }
            return bt
          })
          //如果最后一列的bridgeTable不为空 增加一行
          const Len = x.bridgeTable.length
          if (Len > 0 && x.bridgeTable[Len - 1].leftmodel && x.bridgeTable[Len - 1].rightmodel) {
            const ad = {
              leftmodel: '',
              rightmodel: '',
            }
            x.bridgeTable.push(ad)
          }
        } else {
          x.bridgeTable = [
            {
              leftmodel: '',
              rightmodel: '',
            },
          ]
        }

        return x
      })

      return showlist
    },
    checkimg(join, idx) {
      this.showRelation[idx].join = join
      this.bridgeImgKey++
    },
    async updatecard(idx, left) {
      let id = this.showRelation[idx][left]
      let changeres = await getAdvanceColumns(id)
      combinejs.updateRelation(this, changeres.data, idx, left)

      this.isDisabled(idx)
      this.cacheRelation = JSON.parse(JSON.stringify(this.showRelation))
      this.$emit('updatecard', changeres.data)
    },
    delcard(idx, left) {
      let maxlen = this.showRelation.length
      let newRelation = JSON.parse(JSON.stringify(this.showRelation))
      //如果是删除左侧的 若 idx>0 删除当前索引的left和上一索引的right 若idx == 0 删除当前索引
      if (left == 'left') {
        if (maxlen == 1) {
          newRelation = this.showRelation.map(x => {
            let s = {}
            s.right = x.right
            s.join = ''
            s.pairs = []
            return s
          })
        } else {
          newRelation.splice(idx, 1)
        }
      }
      //如果是删除右侧的 若 idx不是最后 删除当前索引的right和下一索引的left 若idx是最后 删除当前索引
      if (left == 'right') {
        if (maxlen == 1) {
          newRelation = this.showRelation.map(x => {
            let s = {}
            s.right = x.left
            s.join = ''
            s.pairs = []
            return s
          })
        } else {
          if (idx == maxlen - 1) {
            newRelation.splice(idx, 1)
          } else {
            let join = ''
            if (this.showRelation[idx + 1].join == 'cross') {
              join = 'cross'
            }
            let new_s = {
              left: this.showRelation[idx].left,
              right: this.showRelation[idx + 1].right,
              join: join,
              pairs: [],
            }
            newRelation[idx] = new_s
            newRelation.splice(idx + 1, 1)
          }
        }
      }

      //得到新的 relations 传到父组件 触发重新渲染
      this.$emit('changerela', newRelation)
    },
    // 选择事件源和关联字段
    checkdatasource(model, idx) {
      this.isAddRows(idx)
      this.bridgeImgKey++
    },
    checkrelation(idx) {
      this.isAddRows(idx)
      this.bridgeImgKey++
    },
    isAddRows(idx) {
      let bridgeTable = this.showRelation[idx].bridgeTable
      this.isDisabled(idx)
      let last = bridgeTable[bridgeTable.length - 1]
      if (last.leftmodel && last.rightmodel) {
        let list = {
          leftmodel: '',
          rightmodel: '',
        }
        bridgeTable.push(list)
      }
    },
    delbridgeTable(idx, listidx) {
      this.showRelation[idx].bridgeTable.splice(listidx, 1)
      this.isDisabled(idx)
      this.bridgeImgKey++
    },
    isDisabled(idx) {
      let bridgeTable = this.showRelation[idx] && this.showRelation[idx].bridgeTable
      // 已选分组禁止再选
      let leftcolumns = this.showRelation[idx] && this.showRelation[idx].leftcolumns
      let rightcolumns = this.showRelation[idx] && this.showRelation[idx].rightcolumns
      let allLeft =
        bridgeTable &&
        bridgeTable.map(x => {
          return x.leftmodel
        })
      let allRight =
        bridgeTable &&
        bridgeTable.map(x => {
          return x.rightmodel
        })
      const curleftcol = allLeft && leftcolumns.find(x => x.alias === allLeft[idx])
      const currightcol = allRight && rightcolumns.find(x => x.alias === allRight[idx])
      leftcolumns.forEach(x => {
        x.disabled = allLeft.includes(x.alias) || (currightcol && x.dataType !== currightcol.dataType) ? true : false
      })
      rightcolumns.forEach(x => {
        x.disabled = allRight.includes(x.alias) || (curleftcol && x.dataType !== curleftcol.dataType) ? true : false
      })
    },
    visibleselect(relaidx, rela, tableidx) {
      // 只能关联同种数据类型的字段
      // 下拉框显示时 判断是否可选
      let bridgeTable = this.showRelation[relaidx] && this.showRelation[relaidx].bridgeTable
      let leftcolumns = (this.showRelation[relaidx] && this.showRelation[relaidx].leftcolumns) || []
      let rightcolumns = (this.showRelation[relaidx] && this.showRelation[relaidx].rightcolumns) || []
      let allLeft =
        bridgeTable &&
        bridgeTable.map(x => {
          return x.leftmodel
        })
      let allRight =
        bridgeTable &&
        bridgeTable.map(x => {
          return x.rightmodel
        })

      const curleftcol = allLeft && leftcolumns.find(x => x.alias === allLeft[tableidx])
      const currightcol = allRight && rightcolumns.find(x => x.alias === allRight[tableidx])
      leftcolumns.forEach((x, i) => {
        const disabled = allLeft.includes(x.alias) || (currightcol && x.dataType !== currightcol.dataType) ? true : false
        this.$set(x, 'disabled', disabled)
      })
      rightcolumns.forEach((x, i) => {
        const disabled = allRight.includes(x.alias) || (curleftcol && x.dataType !== curleftcol.dataType) ? true : false
        this.$set(x, 'disabled', disabled)
      })
      this.$set(this.showRelation[relaidx], 'leftcolumns', leftcolumns)
      this.$set(this.showRelation[relaidx], 'rightcolumns', rightcolumns)
    },
    save(idx) {
      this.showRelation[idx].visible = false
      this.cacheRelation = JSON.parse(JSON.stringify(this.showRelation))
    },
    hidepop() {
      this.showRelation = JSON.parse(JSON.stringify(this.cacheRelation))
    },
    exportParam() {
      let relation = []
      this.cacheRelation.forEach(x => {
        let pairs = []
        x.bridgeTable.forEach(b => {
          let p = {
            left: b.leftmodel,
            right: b.rightmodel,
          }
          if (p.left && p.right) {
            pairs.push(p)
          }
        })
        let list = {
          left: x.left,
          right: x.right,
          join: x.join,
          pairs: pairs,
        }

        relation.push(list)
      })
      return relation
    },
  },
  mounted() {},
}
</script>

<style lang="scss" scoped>
@import './scss/combine.scss';
</style>

<style lang="scss">
.bridge-pop {
  padding: 12px 18px;
}
</style>
