function formatSlideRequestUrl(url, useNewCode) {
  if (useNewCode) {
    return `${url}_Encrypt_Slide`
  } else {
    return url
  }
}

module.exports = {
  formatSlideRequestUrl,
}
