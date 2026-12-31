import store from '@/store'
import { getCityWeather, getFestivals } from '@/api/bi'

async function waitWeatherAndFestivalsRequest(styleSet) {
  let waitWeatherRequest = async resolve => {
    if (store.state.weathers.loading) {
      setTimeout(async function() {
        await waitWeatherRequest(resolve)
      }, 50)
    } else {
      resolve()
    }
  }
  let waitFestivalsRequest = async resolve => {
    if (store.state.festivals.loading) {
      setTimeout(async function() {
        await waitFestivalsRequest(resolve)
      }, 50)
    } else {
      resolve()
    }
  }
  if (styleSet && styleSet.enableWeather) {
    await new Promise(async function(resolve, reject) {
      await waitWeatherRequest(resolve)
    })
  }
  if (styleSet && ['statutory', 'custom'].includes(styleSet.enableDateExtend)) {
    await new Promise(async function(resolve, reject) {
      await waitFestivalsRequest(resolve)
    })
  }
}

function getWeatherAndFestivalData() {
  if (store.state.weathers.loading) {
    getCityWeather().then(
      res => {
        let weathers = {
          loading: false,
          data: [],
        }
        let set = new Set()
        res.data.forEach(item => {
          if (!set.has(item.d)) {
            var icon = item.s && item.s.split('/')[0]
            var temperatures = item.t.split('/')
            weathers.data.push([item.d, icon, temperatures[0], temperatures[1], item.w.split('/')[0]])
            set.add(item.d)
          }
        })
        store.commit('setWeathers', weathers)
      },
      e => {
        let weathers = {
          loading: false,
          data: [],
        }
        store.commit('setWeathers', weathers)
      }
    )
  }
  if (store.state.festivals.loading) {
    getFestivals().then(
      res => {
        let festivals = {
          loading: false,
          statutory: res.data.statutoryFestivals,
          custom: res.data.customFestivals,
        }
        store.commit('setFestivals', festivals)
      },
      e => {
        let festivals = {
          loading: false,
          statutory: [],
          custom: [],
        }
        store.commit('setFestivals', festivals)
      }
    )
  }
}

export default { waitWeatherAndFestivalsRequest, getWeatherAndFestivalData }
