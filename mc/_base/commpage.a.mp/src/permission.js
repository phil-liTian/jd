import router from "./router";
import store from "./store";

// URL 部分 mgroupID mallID shopID
router.beforeEach(async (to, from, next) => {
  const groupID = to.query.groupID;
  const mallId = to.query.mallID;
  const isSet = to.meta.isSetTitle;

  if (isSet) {
    document.title = `${to.meta.title || ""} - 后台用户管理系统`;
  }

  await store.dispatch("user/setGroupId", groupID);
  await store.dispatch("user/setMallId", mallId);
  await store.dispatch("settings/changeEnv", location.host);
  next();
});
