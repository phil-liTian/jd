import router from './router'
import store from './store'

router.beforeEach(async (to, from, next) => {
  const groupId = to.query.groupID
  const mallId = to.query.mallID

  //await store.dispatch('user/setGroupId', groupId)
  await store.dispatch('service/setMallId', mallId)
  //await store.dispatch('settings/changeEnv', location.host)
  next()
})
