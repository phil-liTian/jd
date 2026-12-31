<template>
  <div class="portrait-analysis">
    <singlePerson
      v-if="selectionDetail.targets.length <= 1"
      ref="singlePersonRef"
      :selectionDetail="selectionDetail"
      :enableTGI="enableTGI"
      @delCard="delCard"
    />
    <comparePerson
      v-if="selectionDetail.targets.length > 1"
      ref="comparePersonRef"
      :selectionDetail="selectionDetail"
      :cardList="cardList"
      :enableTGI="enableTGI"
      @delCard="delCard"
    />
  </div>
</template>

<script>
import { mapState } from 'vuex'
import _ from 'lodash'
import singlePerson from './dashboard/singlePerson.vue'
import comparePerson from './dashboard/comparePerson.vue'
import dashbdjs from './dashboard/dashboard.js'
import chartStyleSetInitList from '@/components/chartBox/datajson/chartStyleInit.js'

export default {
  props: ['selectionDetail'],
  data() {
    return {
      cardList: [],
      enableTGI: false,
    }
  },
  components: { singlePerson, comparePerson },
  watch: {},
  computed: {
    ...mapState({}),
  },
  async created() {
    this.enableTGI = (this.selectionDetail && this.selectionDetail.enableTGI) || false
    this.init()
  },
  methods: {
    init() {},
    clearCard() {
      this.cardList = []
      this.$refs['singlePersonRef'] && this.$refs['singlePersonRef'].clearCard()
      this.$refs['comparePersonRef'] && this.$refs['comparePersonRef'].clearCard()
    },
    addCard({ item, type }) {
      if (type == 'addcard') {
        if (this.selectionDetail.targets.length <= 1) {
          this.$refs['singlePersonRef'].addCard({ item, type })
        } else {
          if (!item.id) {
            item.shortId = Date.now() + Math.floor(100000 + Math.random() * 900000)
          }
          this.$refs['comparePersonRef'].addCard({ item, type })
        }
      }
      if (type == 'template') {
      }
      this.cardList.push(item)
    },
    changeCardBookmark(item, idx) {
      this.cardList[idx] = item
    },
    changeCardSettings(item, idx) {
      if (this.cardList[idx]) {
        this.cardList[idx].definition.settings = item
      }
    },
    getCardBookmark() {
      let gridData = []
      if (this.selectionDetail.targets.length <= 1) {
        gridData = this.$refs['singlePersonRef'].gridData
      }
      const bookmarks = this.cardList.map((x, i) => {
        let pos = {}
        if (gridData.length) {
          pos = {
            x: gridData[i].x,
            y: gridData[i].y,
            row: gridData[i].w,
            col: gridData[i].h,
          }
        }
        return {
          id: x.id,
          name: x.name,
          category: x.category,
          position: pos,
          definition: JSON.stringify(x.definition),
        }
      })
      return bookmarks
    },
    delCard(idx) {
      this.cardList.splice(idx, 1)
    },

    // TGL
    changeTGL(enableTGI) {
      this.enableTGI = enableTGI
    },
  },
  mounted() {
    const _this = this
    _this.Event.$on('change-card-bookmark', ({ item, idx }) => {
      _this.changeCardBookmark(item, idx)
    })
    _this.Event.$on('change-card-settings', ({ item, idx }) => {
      _this.changeCardSettings(item, idx)
    })
  },
  destroyed() {
    this.Event.$off('change-card-bookmark')
    this.Event.$off('change-card-settings')
  },
}
</script>

<style lang="scss" scoped>
.portrait-analysis {
  width: 100%;
}
</style>
