import style from '../../behavirs/style'
import { completeTask } from '../../apis/index'
import { getPageObj,getPageUrl } from '../../../../extra/extraUtils/extraUtils'
import commonBehaviors from '../../../../extra/components/commonBehavior'
Component({
  behaviors: [style,commonBehaviors],
  data: {
    show: false,
    ...getPageUrl([
      { pre: 'custom', name: 'greenIndex', next: 'greenEnergyIndex' },
    ]),
  },
  ready () {
    const { taskId, id, time, energy, received } = getPageObj(-1)?.options || {}
    if (taskId) {
      this.getThemeConfig(1)
      this.setData({
        show: true,
        taskId,
        id,
        time, 
        energy,
        received,
      }, () => {
        if (+received !== 1) {
          this.setCountDown(time)
        }else{
          this.setData({
            isFinish: true,
          })
        }
      })
    }
  },
  lifetimes: {
    detached () {
      console.log('%c ===>', 'font-size:20px;color:#5c5c;','detached' )
      if(this.timer) {
        clearTimeout(this.timer)
      }
    },
  },
  methods: {
    finishView () {
      const {id,taskId} = this.data
      completeTask({
        id: taskId,
        pageId: id,
        taskForm: 6,
      }, {
        noShowLoading: true,
      }).then(res => {
        if (res.bizCode === 1) {
          this.setData({
            isFinish: true,
          })
        }
      }).catch(res => {
        if (res.bizCode === 1104) {
          this.setData({
            isFinish: true,
          })
        }
      })
    },
    setCountDown (count) {
      if (count >= 0) {
        this.setData({
          countDown: count,
        })
        this.timer = setTimeout(() => {
          this.setCountDown(count - 1)
        }, 1000)
      } else {
        if (this.timer) {
          clearTimeout(this.timer)
          this.finishView()
        }
      }
    },
  },
})
