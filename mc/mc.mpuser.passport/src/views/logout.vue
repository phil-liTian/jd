
<template>
  <div />
</template>

<script>
export default {
  name: "Logout",
  created() {
    var baseURL = process.env.NODE_ENV === "development" ? process.env.VUE_APP_BASE_API : window.MallcooApi.api;
    var logoutUrl = baseURL + `home/logout`;
    if (this.$route.query && this.$route.query.callbackUrl) {
      var callbackUrl = this.$route.query.callbackUrl;
      var redirctToUrl = this.$route.query.redirctToUrl;
      var entityId = this.$route.query.entityId;
      if (this.$route.query.groupID && callbackUrl.indexOf("mallID") > 0) {
        callbackUrl += "&groupID=" + this.$route.query.groupID;
      }

      logoutUrl += "?callbackUrl=" + encodeURIComponent(callbackUrl);

      if ( redirctToUrl ) {
        logoutUrl += encodeURIComponent(`&redirctToUrl=${redirctToUrl}`);
      }

      if ( entityId ) {
        logoutUrl += encodeURIComponent(`&entityId=${entityId}`);
      }
    }
    console.log(logoutUrl);
    this.mallcoohref(logoutUrl);
  },
};
</script>
