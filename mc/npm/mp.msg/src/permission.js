import router from "./router";
import store from "./store";

// URL 部分 mgroupID mallID shopID
router.beforeEach(async (to, from, next) => {
  const groupID = to.query.groupID;
  const mallId = to.query.mallID;

  await store.dispatch("user/setGroupId", groupID);
  await store.dispatch("user/setMallId", mallId);

  next();
});
