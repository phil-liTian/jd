import CryptoJs from 'crypto-js/index'
const key = '99GCgc789GcgCg34'
const iv = '99GCgc789GcgCg34'

function encParse (key) {
  return CryptoJs.enc.Latin1.parse(key)
}

export const enCrypto = function enCrypto (value) {
  const cryptoer = CryptoJs.AES.encrypt(value, encParse(key), {
    mode: CryptoJs.mode.CBC,
    padding: CryptoJs.pad.ZeroPadding,
    iv: encParse(iv),
  })
  return cryptoer.ciphertext.toString(CryptoJs.enc.Hex)
}
